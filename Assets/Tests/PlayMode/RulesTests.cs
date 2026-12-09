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
        // The naive bot writes a short answer and always fails the interview of the easy level (one job only).
        // The round must end with the Game Over screen after that interview. It must not wait for the clock.
        yield return PlayAsync(LoadLevel(1), new NaiveBot(7), 7, 400f, () => { });

        Assert.AreEqual(Outcome.TimeUp, Result.Outcome);
        Assert.AreEqual(1, Result.Interviews, "The bot should have had exactly one interview.");
        Assert.Less(Result.RoundSecondsUsed, 280f, "The round should end when the job is lost, long before the 300 seconds.");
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
        });

        Assert.GreaterOrEqual(probe.SeenPuzzles, 30, "The test saw too few puzzles to mean anything.");
        Assert.GreaterOrEqual(probe.SmallestWallDistance, 0.85f, "A puzzle appeared too close to a wall.");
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
