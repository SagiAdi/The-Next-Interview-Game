using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A computer player. It plays through the same doors as a human: it presses the same input methods as the
// on-screen joystick and Interact button, answers puzzles and the job board through their panels' click methods,
// and types the interview answers. It never touches the game state directly.
// This base class has the walking and the screens. A subclass only decides WHAT to do (the goal) and HOW WELL.
public abstract class Bot
{
    private const float ReachDistance = 0.9f;

    // A goal that cannot be reached in this many seconds is dropped for a while (the bot is stuck, for example behind a
    // distraction or against a corner). A human player would also try something else.
    private const float StuckSeconds = 25f;
    private const float IgnoreSeconds = 40f;

    // The bot did not move for this long although it wanted to walk: it is stuck, so it does something else.
    private const float StillSeconds = 4f;

    private readonly System.Random rng;
    private string boundScene;
    private Transform player;
    private PlayerInputReader input;
    private InteractionSensor sensor;
    private PuzzlePanel puzzlePanel;
    private JobBoardPanel boardPanel;
    private StoryPanel story;
    private InterviewSession interview;
    private LevelLayout layout;
    private bool boardApplied;
    private string lastGoalName = "none";
    private Interactable trackedGoal;
    private Vector2 lastPosition;
    private float stillSeconds;
    private float wiggleUntil;
    private Vector2 wiggleDirection;
    private Interactable forcedGoal;
    private float forcedUntil;
    private float goalSince;
    private readonly Dictionary<Component, float> ignoredUntil = new Dictionary<Component, float>();

    protected Bot(int seed)
    {
        rng = new System.Random(seed);
    }

    public abstract string Name { get; }

    // The chance that the bot knows the answer of a puzzle. When it does not know, it guesses one of the four.
    public float Knowledge { get; set; } = 1f;

    // 0 = a very short interview answer, 1 = an answer that covers everything the questions ask.
    public float AnswerQuality { get; set; } = 1f;

    protected Vector2 PlayerPosition => player.position;

    // The player's solid collider is at his feet, 0.3 below the transform (see SetupWizard). Walls are met by the feet,
    // so the map square the player stands in is the one under his feet. Close to a wall above him, the transform
    // already is in the wall square although he is still in the corridor.
    protected static readonly Vector2 FeetOffset = new Vector2(0f, -0.3f);

    protected Vector2 PlayerFeet => PlayerPosition + FeetOffset;

    // Called once per frame by the test.
    public void Tick()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene != boundScene)
        {
            boundScene = scene;
            player = null;
            interview = null;
        }

        if (scene == Scenes.City)
        {
            TickCity();
        }
        else if (scene == Scenes.Interview)
        {
            TickInterview();
        }
    }

    // A short text about what the bot is doing. For messages of failed tests.
    public string Describe()
    {
        string where = player == null ? "no player" : "at " + (Vector2)player.position;
        GameSession session = GameSession.Instance;
        string near = "";
        if (player != null)
        {
            Interactable closest = Nearest(player.position, FindAll<Interactable>());
            if (closest != null)
            {
                near = ", nearest " + closest.GetType().Name + " at " + (Vector2)closest.transform.position;
            }
        }

        string touching = "";
        if (player != null)
        {
            foreach (Collider2D other in Physics2D.OverlapCircleAll(player.position, 0.75f))
            {
                if (other.transform != player)
                {
                    touching += " [" + other.name + " " + (Vector2)other.bounds.center + (other.isTrigger ? " trigger" : "") + "]";
                }
            }

            touching = " velocity " + player.GetComponent<Rigidbody2D>().linearVelocity + " touching" + touching;
        }

        return "scene " + boundScene + ", " + where + ", goal " + lastGoalName + ", projects " + session.Projects
               + ", time left " + session.TimeLeft.ToString("F0") + ", paused " + session.IsPaused + near + touching;
    }

    // What the bot wants to walk to and use now. Null = nothing to do, wait.
    protected abstract Interactable ChooseGoal();

    // A subclass can change the direction, for example to keep away from distractions.
    protected virtual Vector2 Steer(Vector2 wanted)
    {
        return wanted;
    }

    // ---------- helpers for the subclasses ----------

    protected JobOffer NextJob()
    {
        GameSession session = GameSession.Instance;
        if (session.SelectedLevel == null)
        {
            return null;
        }

        foreach (JobOffer job in session.SelectedLevel.jobs)
        {
            if (job != null && !session.HasInterviewed(job))
            {
                return job;
            }
        }

        return null;
    }

    protected bool HasEnoughProjects(JobOffer job)
    {
        GameSession session = GameSession.Instance;
        return session.Projects >= session.RequiredProjects(job);
    }

    protected static T Nearest<T>(Vector2 origin, T[] candidates) where T : Component
    {
        T best = null;
        float bestDistance = float.MaxValue;
        foreach (T candidate in candidates)
        {
            float distance = Vector2.Distance(origin, candidate.transform.position);
            if (distance < bestDistance)
            {
                best = candidate;
                bestDistance = distance;
            }
        }

        return best;
    }

    protected static T[] FindAll<T>() where T : Component
    {
        return UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);
    }

    // Like FindAll, but without the things the bot gave up on a moment ago.
    protected T[] Available<T>() where T : Component
    {
        var list = new List<T>();
        foreach (T item in FindAll<T>())
        {
            if (!ignoredUntil.TryGetValue(item, out float until) || Time.time >= until)
            {
                list.Add(item);
            }
        }

        return list.ToArray();
    }

    // ---------- the city ----------

    private void TickCity()
    {
        if (!BindCity())
        {
            return;
        }

        if (story != null && story.IsOpen)
        {
            Stop();
            story.Close();
            return;
        }

        if (puzzlePanel.IsOpen)
        {
            Stop();
            AnswerPuzzle();
            return;
        }

        if (boardPanel.IsOpen)
        {
            Stop();
            UseJobBoard();
            return;
        }

        boardApplied = false;
        if (GameSession.Instance.IsPaused)
        {
            Stop();
            return;
        }

        if (Time.time < wiggleUntil)
        {
            input.SetTouchDirection(wiggleDirection);
            return;
        }

        Interactable goal = ChooseGoal();
        if (forcedGoal != null && Time.time < forcedUntil)
        {
            goal = forcedGoal;
        }

        lastGoalName = goal == null ? "none" : goal.GetType().Name + " at " + (Vector2)goal.transform.position;
        if (goal == null)
        {
            Stop();
            return;
        }

        if (goal != trackedGoal)
        {
            trackedGoal = goal;
            goalSince = Time.time;
        }
        else if (Time.time - goalSince > StuckSeconds)
        {
            ignoredUntil[goal] = Time.time + IgnoreSeconds;
            trackedGoal = null;
        }

        UpdateStuckCheck(GoTo(goal));
    }

    // A player who does not move although he wants to walk is stuck (for example a puzzle stands in the doorway,
    // or a distraction is wedged against him). A human would use the thing in the way or step aside; the bot does the same.
    private void UpdateStuckCheck(bool walked)
    {
        Vector2 position = player.position;
        if (!walked || Vector2.Distance(position, lastPosition) > 0.01f)
        {
            stillSeconds = 0f;
        }
        else
        {
            stillSeconds += Time.deltaTime;
        }

        lastPosition = position;
        if (stillSeconds < StillSeconds)
        {
            return;
        }

        stillSeconds = 0f;
        PuzzleStation blocker = Nearest(position, FindAll<PuzzleStation>());
        if (blocker != null && Vector2.Distance(position, blocker.transform.position) < 2.5f)
        {
            forcedGoal = blocker;
            forcedUntil = Time.time + 8f;
        }
        else
        {
            wiggleDirection = new Vector2((float)rng.NextDouble() * 2f - 1f, (float)rng.NextDouble() * 2f - 1f).normalized;
            wiggleUntil = Time.time + 1f;
        }
    }

    private bool BindCity()
    {
        if (player == null)
        {
            var mover = UnityEngine.Object.FindAnyObjectByType<PlayerMover>();
            puzzlePanel = UnityEngine.Object.FindAnyObjectByType<PuzzlePanel>();
            boardPanel = UnityEngine.Object.FindAnyObjectByType<JobBoardPanel>();
            story = UnityEngine.Object.FindAnyObjectByType<StoryPanel>();
            if (mover == null || puzzlePanel == null || boardPanel == null || GameSession.Instance.SelectedLevel == null)
            {
                return false;
            }

            player = mover.transform;
            input = mover.GetComponent<PlayerInputReader>();
            sensor = mover.GetComponent<InteractionSensor>();
            layout = GameSession.Instance.SelectedLevel.Layout;
        }

        return true;
    }

    private void AnswerPuzzle()
    {
        if (puzzlePanel.IsAnswered || puzzlePanel.Current == null)
        {
            puzzlePanel.Close();
            return;
        }

        puzzlePanel.Choose(PickAnswer(puzzlePanel.Current.Value));
    }

    private int PickAnswer(PuzzleQuestion question)
    {
        if (rng.NextDouble() < Knowledge)
        {
            return question.correctIndex;
        }

        return rng.Next(question.options.Length);
    }

    private void UseJobBoard()
    {
        JobOffer job = NextJob();
        if (boardApplied || job == null)
        {
            // Applying did not start an interview (not enough projects, or no job left): leave the board.
            boardPanel.Close();
            boardApplied = false;
            return;
        }

        boardApplied = true;
        boardPanel.Apply(job);
    }

    // Returns true when the bot walked (false when it was already there and used the thing).
    private bool GoTo(Interactable goal)
    {
        Vector2 position = player.position;
        Collider2D body = goal.GetComponent<Collider2D>();
        Vector2 closest = body.ClosestPoint(position);

        if (Vector2.Distance(position, closest) <= ReachDistance)
        {
            UseGoal(goal, closest - position);
            return false;
        }

        Vector2 feet = position + FeetOffset;
        Cell start = ToCell(feet);
        List<Cell> path = GridPathfinder.FindPath(
            layout, start,
            cell => layout.At(cell) == LevelLayout.Board,
            cell => Vector2.Distance(layout.CellCenter(cell), body.ClosestPoint(layout.CellCenter(cell))) <= ReachDistance - 0.1f);

        Vector2 wanted;
        if (path == null || path.Count == 0)
        {
            wanted = closest - position;
        }
        else
        {
            Vector2 here = layout.CellCenter(start);
            Vector2 step = layout.CellCenter(path[0]) - here;
            Vector2 sideways = feet - here;
            sideways -= Vector2.Dot(sideways, step) * step;
            wanted = sideways.magnitude > 0.2f ? step * 0.3f - sideways.normalized : step;
        }

        input.SetTouchDirection(Vector2.ClampMagnitude(Steer(wanted.normalized), 1f));
        return true;
    }

    // Turn towards the thing (a slow step is enough to face it) and press Interact when the sensor sees it.
    private void UseGoal(Interactable goal, Vector2 toward)
    {
        if (sensor.Target == goal)
        {
            Stop();
            input.PressInteract();
            return;
        }

        if (toward.sqrMagnitude < 0.0001f)
        {
            toward = Vector2.down;
        }

        input.SetTouchDirection(toward.normalized * 0.5f);
    }

    private Cell ToCell(Vector2 position)
    {
        return new Cell(Mathf.FloorToInt(position.x + layout.Width / 2f), Mathf.FloorToInt(layout.Height / 2f - position.y));
    }

    private void Stop()
    {
        if (input != null)
        {
            input.SetTouchDirection(Vector2.zero);
        }
    }

    // ---------- the interview ----------

    private void TickInterview()
    {
        if (interview == null)
        {
            interview = UnityEngine.Object.FindAnyObjectByType<InterviewSession>();
        }

        if (interview != null)
        {
            // A second call while an answer is being scored, or after the last question, is ignored by the session.
            interview.SubmitAnswer(BuildAnswer());
        }
    }

    // Three sentences, each one answers one of the three questions. A better bot writes more of them and more words.
    private static readonly string[] Sentences =
    {
        "I will tell you about a project I am proud of and what I built in it.",
        "I want this job because I know what the company builds and I know about its games.",
        "To describe how I handle a difficult problem inside a team, I talk early and I ask my team for help.",
    };

    private const string Filler =
        "and I learn from every mistake, I keep improving my work each week, I test my ideas with real players, " +
        "I write clean code that my team can read and I always finish what I start";

    private string BuildAnswer()
    {
        float quality = Mathf.Clamp01(AnswerQuality);
        int sentences = Mathf.Max(1, Mathf.RoundToInt(quality * Sentences.Length));
        string answer = string.Join(" ", Sentences, 0, sentences);

        string[] filler = Filler.Split(' ');
        int fillerWords = Mathf.RoundToInt(quality * filler.Length);
        return answer + " " + string.Join(" ", filler, 0, fillerWords);
    }
}
