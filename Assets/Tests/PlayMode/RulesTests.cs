using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Rules of the round that a bot can check by playing.
public class RulesTests : PlayTestBase
{
    [UnityTest, Timeout(1200000)]
    public IEnumerator A_round_ends_at_once_when_the_jobs_that_are_left_cannot_reach_the_goal()
    {
        // This bot knows every answer and believes it is perfect, but writes a one-sentence interview answer, so every
        // interview fails. Sooner or later the jobs that are left cannot pay the salary goal of the easy level any more.
        // The round must end with the Game Over screen then. It must not wait for the clock.
        LevelData level = LoadLevel(1);
        yield return PlayAsync(level, new CarefulBot(7) { Knowledge = 1f, AnswerQuality = 0f, SelfRatedScore = 100, MeetsPeople = false }, 7, 600f, () => { });

        Assert.AreEqual(Outcome.TimeUp, Result.Outcome);
        Assert.GreaterOrEqual(Result.Interviews, 1, "The bot should have had an interview.");
        Assert.Less(Result.RoundSecondsUsed, level.roundSeconds - 20f, "The round should end when the goal is out of reach, long before the clock runs out.");
        Assert.Contains(GameSession.Instance.ResultTitle, new[] { "No more jobs", "No puzzles left" });
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator An_interview_uses_up_the_projects_of_its_job()
    {
        // A perfect bot gets every job it interviews for. The points that it earned with puzzles are what it still has,
        // plus what its interviews used up.
        LevelData level = LoadLevel(1);
        yield return PlayAsync(level, new CarefulBot(11) { Knowledge = 1f, AnswerQuality = 1f }, 11, 600f, () => { });

        Assert.AreEqual(Outcome.Won, Result.Outcome);
        int usedUp = 0;
        foreach (JobOffer job in GameSession.Instance.HiredJobs)
        {
            usedUp += job.requiredProjects;
        }

        Assert.Greater(usedUp, 0);
        Assert.AreEqual(usedUp, Result.PointsEarned - Result.ProjectPoints, "The interviews should have used up exactly the projects of their jobs.");
        Assert.GreaterOrEqual(Result.SalaryTotal, level.salaryGoal);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator The_salary_of_every_job_adds_up_to_the_goal_before_the_round_is_won()
    {
        // A level that needs two jobs must not end after the first one.
        LevelData level = LoadLevel(1);
        yield return PlayAsync(level, new CarefulBot(5) { Knowledge = 1f, AnswerQuality = 1f }, 5, 600f, () => { });

        Assert.AreEqual(Outcome.Won, Result.Outcome);
        Assert.GreaterOrEqual(GameSession.Instance.TotalSalary, level.salaryGoal);
        int salaryOfAllButTheLastJob = GameSession.Instance.TotalSalary - GameSession.Instance.HiredJobs[GameSession.Instance.HiredJobs.Count - 1].salary;
        Assert.Less(salaryOfAllButTheLastJob, level.salaryGoal, "The round should be won by the job that reaches the goal, not later.");
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Talking_to_a_contact_costs_seconds_and_gives_the_bonus_until_the_end_of_the_round()
    {
        LevelData level = LoadLevel(1);
        var visitor = new ContactVisitor(21, accept: true);
        yield return PlayAsync(level, visitor, 21, 60f, () => { });

        GameSession session = GameSession.Instance;
        Assert.AreEqual(1, session.Connections, "The bot should have said yes to exactly one person.");
        Assert.AreEqual(1, Result.Contacts);

        ContactProfile met = visitor.Met;
        Assert.IsNotNull(met);
        Assert.AreEqual(session.ContactBonus(met), session.ConnectionBonus);
        Assert.IsTrue(session.HasMet(met));

        // The conversation took its seconds from the round clock (the rest of the time is walking, and the bot does not stop).
        Assert.GreaterOrEqual(Result.RoundSecondsUsed, session.ContactSeconds(met), "The conversation was not paid for.");
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Saying_no_costs_nothing_and_the_person_stays_where_he_is()
    {
        LevelData level = LoadLevel(1);
        var visitor = new ContactVisitor(22, accept: false);
        yield return PlayAsync(level, visitor, 22, 60f, () => { });

        GameSession session = GameSession.Instance;
        Assert.AreEqual(0, session.Connections);
        Assert.AreEqual(0, session.ConnectionBonus);
        Assert.Greater(visitor.Talks, 0, "The bot should have talked to somebody to say no.");

        // Nobody was removed from the city: every contact of the level is still there.
        Assert.AreEqual(level.contacts.Length, UnityEngine.Object.FindObjectsByType<ContactNPC>(FindObjectsSortMode.None).Length);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator A_big_level_is_followed_by_the_camera_and_the_whole_camera_view_stays_inside_the_map()
    {
        LevelData level = LoadLevel(2);
        yield return PlayAsync(level, new CarefulBot(3), 3, 25f, () => { });

        var follow = Camera.main.GetComponent<CameraFollow>();
        Assert.IsNotNull(follow, "The city camera should follow the player.");
        Assert.AreEqual(CameraFollow.BigMapHalfHeight, Camera.main.orthographicSize, 0.001f);

        Rect view = follow.VisibleArea;
        float halfWidth = level.Layout.Width / 2f;
        float halfHeight = level.Layout.Height / 2f;
        Assert.GreaterOrEqual(view.xMin, -halfWidth - 0.01f);
        Assert.LessOrEqual(view.xMax, halfWidth + 0.01f);
        Assert.GreaterOrEqual(view.yMin, -halfHeight - 0.01f);
        Assert.LessOrEqual(view.yMax, halfHeight + 0.01f);

        // The player is on the screen.
        Vector2 player = UnityEngine.Object.FindAnyObjectByType<PlayerMover>().transform.position;
        Assert.IsTrue(view.Contains(player), "The player left the screen.");
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator The_people_of_a_level_stand_in_different_places_in_different_rounds_but_keep_them_inside_a_round()
    {
        // The positions are drawn once per round. Two rounds with different seeds must not put everybody in the same places.
        LevelData level = LoadLevel(3);
        var first = new System.Collections.Generic.List<Vector2>();
        var second = new System.Collections.Generic.List<Vector2>();

        yield return PlayAsync(level, new Waiter(1), 1, 2f, () => { });
        foreach (ContactNPC person in UnityEngine.Object.FindObjectsByType<ContactNPC>(FindObjectsSortMode.None)) first.Add(person.transform.position);
        Assert.AreEqual(level.contacts.Length, first.Count);

        yield return PlayAsync(level, new Waiter(2), 2, 2f, () => { });
        foreach (ContactNPC person in UnityEngine.Object.FindObjectsByType<ContactNPC>(FindObjectsSortMode.None)) second.Add(person.transform.position);

        int same = 0;
        foreach (Vector2 spot in first)
        {
            if (second.Contains(spot)) same++;
        }

        Assert.Less(same, first.Count, "Everybody stood in the same place in both rounds.");
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Puzzles_never_appear_so_close_to_a_wall_that_they_can_block_a_doorway()
    {
        // The hard level has a doorway of one square. A puzzle in it would lock the player in the puzzle room.
        // A probe watches every puzzle that appears in 100 seconds and measures the distance to the nearest wall.
        // The probe never answers a puzzle, so we let many puzzles pile up (a big maximum and a short interval).
        LevelData level = LoadLevel(3);
        var probe = new WallDistanceProbe(3);
        yield return PlayAsync(level, probe, 3, 100f, () =>
        {
            Override(() => level.puzzleMax, v => level.puzzleMax = v, 60);
            Override(() => level.puzzleInterval, v => level.puzzleInterval = v, 1f);
            Override(() => level.puzzleSupply, v => level.puzzleSupply = v, 0);
        });

        Assert.GreaterOrEqual(probe.SeenPuzzles, 30, "The test saw too few puzzles to mean anything.");
        Assert.GreaterOrEqual(probe.SmallestWallDistance, 0.85f, "A puzzle appeared too close to a wall.");
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator A_level_never_creates_more_puzzles_than_its_supply()
    {
        LevelData level = LoadLevel(3);
        var probe = new WallDistanceProbe(5);
        yield return PlayAsync(level, probe, 5, 60f, () =>
        {
            Override(() => level.puzzleSupply, v => level.puzzleSupply = v, 4);
            Override(() => level.puzzleMax, v => level.puzzleMax = v, 20);
            Override(() => level.puzzleInterval, v => level.puzzleInterval = v, 1f);
        });

        Assert.AreEqual(4, probe.SeenPuzzles, "The level should create exactly the puzzles of its supply, not more.");
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator The_round_ends_at_once_when_no_puzzle_is_left_and_the_projects_are_not_enough()
    {
        // Two puzzles can give at most 6 project points, but the cheapest way to the goal of the hard level needs 14.
        // After the last puzzle the round must end by itself with its own Game Over message, not wait for the clock.
        LevelData level = LoadLevel(3);
        yield return PlayAsync(level, new CarefulBot(9) { Knowledge = 1f }, 9, 400f, () =>
        {
            Override(() => level.puzzleSupply, v => level.puzzleSupply = v, 2);
        });

        Assert.AreEqual(Outcome.TimeUp, Result.Outcome);
        Assert.AreEqual(0, Result.Interviews, "There were too few projects for the job that the bot works for.");
        Assert.Less(Result.RoundSecondsUsed, level.roundSeconds - 20f, "The round should end when the puzzles are gone.");
        Assert.AreEqual("No puzzles left", GameSession.Instance.ResultTitle);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Timeout(1200000)]
    public IEnumerator A_hard_knock_never_pushes_the_player_into_a_wall()
    {
        // A distraction can hit a player who does not dodge it, while the bot plays at 20 frames per second.
        // The watcher counts every frame in which the player's feet are inside a wall square.
        LevelData level = LoadLevel(3);
        var watcher = new WallWatcher(101);
        yield return PlayAsync(level, watcher, 101, 120f, () => { });

        Assert.AreEqual(0, watcher.FramesInsideAWall, "The player was inside a wall.");
    }

    // The naive bot does not dodge distractions, so it gets hit often. It also reports when it is inside a wall.
    private class WallWatcher : NaiveBot
    {
        public WallWatcher(int seed) : base(seed)
        {
        }

        public int FramesInsideAWall { get; private set; }

        protected override Interactable ChooseGoal()
        {
            LevelLayout layout = GameSession.Instance.SelectedLevel.Layout;
            Vector2 position = PlayerFeet; // walls are met by the feet
            var cell = new Cell(Mathf.FloorToInt(position.x + layout.Width / 2f), layout.Height - 1 - Mathf.FloorToInt(position.y + layout.Height / 2f));
            if (layout.IsInside(cell) && layout.At(cell) == LevelLayout.Wall)
            {
                FramesInsideAWall++;
            }

            return base.ChooseGoal();
        }
    }

    // A bot that does nothing, but looks at every puzzle that appears.
    private class WallDistanceProbe : Bot
    {
        private readonly System.Collections.Generic.HashSet<PuzzleStation> seen = new System.Collections.Generic.HashSet<PuzzleStation>();

        public WallDistanceProbe(int seed) : base(seed)
        {
        }

        public override string Name => "probe";

        protected override JobOffer TargetJob()
        {
            return null;
        }

        public int SeenPuzzles => seen.Count;

        public float SmallestWallDistance { get; private set; } = float.MaxValue;

        protected override Interactable ChooseGoal()
        {
            LevelLayout layout = GameSession.Instance.SelectedLevel.Layout;
            foreach (PuzzleStation station in FindAll<PuzzleStation>())
            {
                if (seen.Add(station))
                {
                    SmallestWallDistance = Mathf.Min(SmallestWallDistance, DistanceToWall(layout, station.transform.position));
                }
            }

            return null;
        }

        private static float DistanceToWall(LevelLayout layout, Vector2 point)
        {
            float best = float.MaxValue;
            for (int y = 0; y < layout.Height; y++)
            {
                for (int x = 0; x < layout.Width; x++)
                {
                    var cell = new Cell(x, y);
                    if (layout.At(cell) != LevelLayout.Wall)
                    {
                        continue;
                    }

                    Vector2 center = layout.CellCenter(cell);
                    float dx = Mathf.Max(Mathf.Abs(point.x - center.x) - 0.5f, 0f);
                    float dy = Mathf.Max(Mathf.Abs(point.y - center.y) - 0.5f, 0f);
                    best = Mathf.Min(best, Mathf.Sqrt(dx * dx + dy * dy));
                }
            }

            return best;
        }
    }

    // A bot that does nothing at all.
    private class Waiter : Bot
    {
        public Waiter(int seed) : base(seed)
        {
        }

        public override string Name => "waiter";

        protected override Interactable ChooseGoal()
        {
            return null;
        }

        protected override JobOffer TargetJob()
        {
            return null;
        }
    }

    // A bot that walks to the nearest person (it knows where everybody is) and says yes or no to the conversation.
    private class ContactVisitor : Bot
    {
        private readonly bool accept;

        public ContactVisitor(int seed, bool accept) : base(seed)
        {
            this.accept = accept;
        }

        public override string Name => accept ? "visitor-yes" : "visitor-no";

        public int Talks { get; private set; }

        public ContactProfile Met { get; private set; }

        protected override Interactable ChooseGoal()
        {
            return Nearest(PlayerPosition, Available<ContactNPC>());
        }

        protected override JobOffer TargetJob()
        {
            return null;
        }

        protected override bool WantsContact(ContactProfile profile)
        {
            Talks++;
            if (accept && Met == null)
            {
                Met = profile;
                return true;
            }

            return false;
        }
    }
}
