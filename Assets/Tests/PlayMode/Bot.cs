using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A computer player. It plays through the same doors as a human: it presses the same input methods as the
// on-screen joystick and Interact button, answers puzzles, contacts and the job board through their panels' click methods,
// and types the interview answers. It never touches the game state directly.
// It also sees only what a person sees: a contact that is far away, outside the screen, is unknown to the bot until it walks
// close enough to look. This base class has the walking, the searching and the screens.
// A subclass only decides WHAT to do (the goal and the job) and HOW WELL.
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
    private ContactPanel contactPanel;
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
    private readonly HashSet<Cell> seenSpots = new HashSet<Cell>();
    private Cell? searchSpot;
    private float searchSince;
    private bool searching;

    protected Bot(int seed)
    {
        rng = new System.Random(seed);
    }

    public abstract string Name { get; }

    // The chance that the bot knows the answer of a puzzle. When it does not know, it guesses one of the four.
    public float Knowledge { get; set; } = 1f;

    // 0 = a very short interview answer, 1 = an answer that covers everything the question asks.
    public float AnswerQuality { get; set; } = 1f;

    protected Vector2 PlayerPosition => player.position;

    // The player's solid collider is at his feet, 0.3 below the transform (see SetupWizard). Walls are met by the feet,
    // so the map square the player stands in is the one under his feet. Close to a wall above him, the transform
    // already is in the wall square although he is still in the corridor.
    protected static readonly Vector2 FeetOffset = new Vector2(0f, -0.3f);

    protected Vector2 PlayerFeet => PlayerPosition + FeetOffset;

    // How far from the player a person can see, as on a screen of 16:9 (the camera shows a bit more than this).
    private static readonly Vector2 SightHalf = CameraFollow.ReferenceHalfView - Vector2.one;

    // A search spot that the bot cannot get to in this many seconds is given up.
    private const float SearchSpotSeconds = 40f;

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
               + ", salary " + session.TotalSalary + "/" + session.SalaryGoal + ", bonus " + session.ConnectionBonus
               + ", time left " + session.TimeLeft.ToString("F0") + ", paused " + session.IsPaused + near + touching;
    }

    // What the bot wants to walk to and use now. Null = nothing to do, wait (or search, see WantsToSearch).
    protected abstract Interactable ChooseGoal();

    // The job that the bot works for now: it walks to the job board when it has the projects for it. Null = no job.
    protected abstract JobOffer TargetJob();

    // Does the bot want to say yes to this conversation? Asked when the contact panel is open.
    protected virtual bool WantsContact(ContactProfile profile)
    {
        return false;
    }

    // True when ChooseGoal found nothing because the bot is looking for a contact: it walks to the next place that it has
    // not looked at yet. Set by the subclass in ChooseGoal.
    protected bool WantsToSearch
    {
        get => searching;
        set => searching = value;
    }

    // A subclass can change the direction, for example to keep away from distractions.
    protected virtual Vector2 Steer(Vector2 wanted)
    {
        return wanted;
    }

    // ---------- helpers for the subclasses ----------

    // The contacts that the bot can see on its screen right now (and did not turn down).
    protected ContactNPC[] VisibleContacts()
    {
        var visible = new List<ContactNPC>();
        foreach (ContactNPC person in Available<ContactNPC>())
        {
            if (IsInSight(person.transform.position))
            {
                visible.Add(person);
            }
        }

        return visible.ToArray();
    }

    // False when the bot has already looked at every place where a person can stand: there is nobody left to find.
    protected bool HasUnseenSpots()
    {
        foreach (Cell spot in layout.CellsOf(LevelLayout.ContactZone))
        {
            if (!seenSpots.Contains(spot))
            {
                return true;
            }
        }

        return false;
    }

    // The bot starts its tour of the city again.
    protected void ForgetSeenSpots()
    {
        seenSpots.Clear();
    }

    private bool IsInSight(Vector2 point)
    {
        Vector2 offset = point - PlayerPosition;
        return Mathf.Abs(offset.x) <= SightHalf.x && Mathf.Abs(offset.y) <= SightHalf.y;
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

        if (contactPanel.IsOpen)
        {
            Stop();
            AnswerContact();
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

        UpdateSeenSpots();
        searching = false;
        Interactable goal = ChooseGoal();
        if (forcedGoal != null && Time.time < forcedUntil)
        {
            goal = forcedGoal;
        }

        lastGoalName = goal == null ? "none" : goal.GetType().Name + " at " + (Vector2)goal.transform.position;
        if (goal == null)
        {
            if (searching && TrySearchStep())
            {
                return;
            }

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
            contactPanel = UnityEngine.Object.FindAnyObjectByType<ContactPanel>();
            story = UnityEngine.Object.FindAnyObjectByType<StoryPanel>();
            if (mover == null || puzzlePanel == null || boardPanel == null || contactPanel == null
                || GameSession.Instance.SelectedLevel == null)
            {
                return false;
            }

            player = mover.transform;
            input = mover.GetComponent<PlayerInputReader>();
            sensor = mover.GetComponent<InteractionSensor>();
            layout = GameSession.Instance.SelectedLevel.Layout;
            searchSpot = null; // the places that were already looked at stay known, the people do not move during a round
        }

        return true;
    }

    // The bot remembers which places for people it already looked at (they were on its screen at some moment).
    private void UpdateSeenSpots()
    {
        foreach (Cell spot in layout.CellsOf(LevelLayout.ContactZone))
        {
            if (!seenSpots.Contains(spot) && IsInSight(layout.CellCenter(spot)))
            {
                seenSpots.Add(spot);
            }
        }
    }

    // Walks to the nearest place that the bot has not looked at yet. False when there is no such place.
    private bool TrySearchStep()
    {
        if (searchSpot.HasValue && (seenSpots.Contains(searchSpot.Value) || Time.time - searchSince > SearchSpotSeconds))
        {
            seenSpots.Add(searchSpot.Value);
            searchSpot = null;
        }

        if (!searchSpot.HasValue)
        {
            float best = float.MaxValue;
            foreach (Cell spot in layout.CellsOf(LevelLayout.ContactZone))
            {
                float distance = Vector2.Distance(PlayerPosition, layout.CellCenter(spot));
                if (!seenSpots.Contains(spot) && distance < best)
                {
                    best = distance;
                    searchSpot = spot;
                }
            }

            searchSince = Time.time;
        }

        if (!searchSpot.HasValue)
        {
            return false;
        }

        lastGoalName = "search at " + layout.CellCenter(searchSpot.Value);
        bool walked = WalkToCell(searchSpot.Value);
        UpdateStuckCheck(walked);
        return true;
    }

    private void AnswerContact()
    {
        ContactNPC person = contactPanel.Current;
        if (person != null && WantsContact(person.Profile))
        {
            contactPanel.Accept();
            return;
        }

        if (person != null)
        {
            ignoredUntil[person] = float.MaxValue; // not interested: do not walk back to this person
        }

        contactPanel.Decline();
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
        JobOffer job = TargetJob();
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

        Cell start = ToCell(position + FeetOffset);
        List<Cell> path = GridPathfinder.FindPath(
            layout, start,
            cell => layout.At(cell) == LevelLayout.Board,
            cell => Vector2.Distance(layout.CellCenter(cell), body.ClosestPoint(layout.CellCenter(cell))) <= ReachDistance - 0.1f);

        Walk(path, closest - position);
        return true;
    }

    // Walks to the middle of a square of the map. False when the bot is already there.
    private bool WalkToCell(Cell target)
    {
        Vector2 position = player.position;
        Cell start = ToCell(position + FeetOffset);
        if (start.Equals(target))
        {
            return false;
        }

        List<Cell> path = GridPathfinder.FindPath(layout, start, cell => layout.At(cell) == LevelLayout.Board, cell => cell.Equals(target));
        Walk(path, layout.CellCenter(target) - position);
        return true;
    }

    // One step along a path of squares. The bot stays in the middle of the corridor: if it drifted to the side of the
    // square it is in, it first steps back, so it does not catch on a corner. Without a path it goes straight to "fallback".
    private void Walk(List<Cell> path, Vector2 fallback)
    {
        Vector2 feet = (Vector2)player.position + FeetOffset;
        Vector2 wanted;
        if (path == null || path.Count == 0)
        {
            wanted = fallback;
        }
        else
        {
            Cell start = ToCell(feet);
            Vector2 here = layout.CellCenter(start);
            Vector2 step = layout.CellCenter(path[0]) - here;
            Vector2 sideways = feet - here;
            sideways -= Vector2.Dot(sideways, step) * step;
            wanted = sideways.magnitude > 0.2f ? step * 0.3f - sideways.normalized : step;
        }

        input.SetTouchDirection(Vector2.ClampMagnitude(Steer(wanted.normalized), 1f));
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

        if (interview != null && interview.ShowsReview)
        {
            interview.Continue(); // a bot does not read the feedback
        }
        // The question is empty until the interview starts and after the last answer.
        else if (interview != null && interview.CurrentQuestion.Length > 0)
        {
            // A second call while an answer is being reviewed is ignored by the session.
            interview.SubmitAnswer(BuildAnswer(interview.CurrentQuestion));
        }
    }

    // Words of the bot's own, for the depth of the answer.
    private const string OwnWords =
        "and I learn from every mistake, I keep improving my work each week, I test my ideas with real players, " +
        "I write clean code that my team can read and I always finish what I start, because small steps help everyone " +
        "understand the goal, share progress early, avoid surprises and deliver something useful";

    private static readonly char[] WordSeparators = { ' ', ',', '.', '?', '!' };

    // The questions are different in every interview, so the answer is built from the question itself: a better bot
    // answers more of the question (its words) and adds more words of its own.
    private string BuildAnswer(string question)
    {
        float quality = Mathf.Clamp01(AnswerQuality);
        string[] asked = question.Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries);
        string[] own = OwnWords.Split(' ');
        int askedWords = Mathf.Max(Mathf.CeilToInt(asked.Length / 3f), Mathf.RoundToInt(quality * asked.Length));
        int ownWords = Mathf.RoundToInt(quality * own.Length);
        return string.Join(" ", asked, 0, askedWords) + " " + string.Join(" ", own, 0, ownWords);
    }
}
