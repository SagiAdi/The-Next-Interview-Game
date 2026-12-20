using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;

// Can every level be won? A bot that answers every puzzle right and writes the best interview answer has to win
// before the time is up, on every seed. If it cannot, the level is broken (a wall in the way, jobs that need
// more projects than there are puzzles, a salary goal that nobody can reach, a person who cannot be found).
public class SolvabilityTests : PlayTestBase
{
    private static readonly int[] Seeds = { 1, 2 };

    [UnityTest, Timeout(1200000)]
    public IEnumerator Tutorial_can_be_won() { return CanBeWon(0); }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Easy_can_be_won() { return CanBeWon(1); }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Medium_can_be_won() { return CanBeWon(2); }

    [UnityTest, Timeout(1200000)]
    public IEnumerator Hard_can_be_won() { return CanBeWon(3); }

    private IEnumerator CanBeWon(int order)
    {
        LevelData level = LoadLevel(order);
        var results = new List<GameResult>();
        yield return PlayManyAsync(level, seed => new CarefulBot(seed) { Knowledge = 1f, AnswerQuality = 1f }, Seeds, results);

        BalanceReport.Write("solvability_level" + order, results);
        foreach (GameResult result in results)
        {
            Assert.AreEqual(Outcome.Won, result.Outcome,
                level.displayName + ", seed " + result.Seed + ": the perfect bot did not win. Points earned " + result.PointsEarned
                + ", interviews " + result.Interviews + ", salary " + result.SalaryTotal + ", score " + result.FinalScore + "/" + result.RequiredScore
                + ", round seconds used " + result.RoundSecondsUsed + ". Bot: " + result.Note + "\nTrace:\n" + string.Join("\n", result.Trace));
            Assert.AreEqual(0, result.PuzzlesWrong);
        }

        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }
}
