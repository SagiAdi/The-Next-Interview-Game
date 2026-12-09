using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Rules of the round that a bot can check by playing.
public class RulesTests : PlayTestBase
{
    [UnityTest, Timeout(1200000)]
    public IEnumerator Failing_the_only_interview_ends_the_round_at_once()
    {
        // This bot knows every answer, but writes a one-sentence interview answer, so it always fails the interview
        // of the easy level (one job only). The round must end with the Game Over screen after that interview.
        // It must not wait for the clock.
        LevelData level = LoadLevel(1);
        yield return PlayAsync(level, new CarefulBot(7) { Knowledge = 1f, AnswerQuality = 0f }, 7, 400f, () => { });

        Assert.AreEqual(Outcome.TimeUp, Result.Outcome);
        Assert.AreEqual(1, Result.Interviews, "The bot should have had exactly one interview.");
        Assert.Less(Result.RoundSecondsUsed, level.roundSeconds - 20f, "The round should end when the job is lost, long before the clock runs out.");
        Assert.AreEqual("No more jobs", GameSession.Instance.ResultTitle);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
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
        // Two puzzles can give at most 6 project points, but the hard level needs 10. After the last puzzle the round
        // must end by itself with its own Game Over message, not wait for the clock.
        LevelData level = LoadLevel(3);
        yield return PlayAsync(level, new CarefulBot(9) { Knowledge = 1f }, 9, 400f, () =>
        {
            Override(() => level.puzzleSupply, v => level.puzzleSupply = v, 2);
        });

        Assert.AreEqual(Outcome.TimeUp, Result.Outcome);
        Assert.AreEqual(0, Result.Interviews, "There were too few projects for an interview.");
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
}
