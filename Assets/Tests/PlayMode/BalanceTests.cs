using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Automatic balance tests. Two bots play every level on the same seeds. The numbers go to BalanceReports/*.csv
// and to the Console, and every test can fail: it checks that the level is not too easy and not too hard
// for the kind of player the bot stands for.
public class BalanceTests : PlayTestBase
{
    private static readonly int[] Seeds = { 101, 202, 303, 404 };

    // What we expect from the design (see docs/playtest-questions.md): a careful player usually wins,
    // and a player who only guesses and ignores the interview rarely does.
    private static readonly float[] CarefulMinWinRate = { 0.75f, 0.75f, 0.75f, 0.5f };
    private static readonly float[] NaiveMaxWinRate = { 0.25f, 0.25f, 0.25f, 0.25f };

    [UnityTest, Timeout(3600000)]
    public IEnumerator Tutorial_balance() { return Measure(0); }

    [UnityTest, Timeout(3600000)]
    public IEnumerator Easy_balance() { return Measure(1); }

    [UnityTest, Timeout(3600000)]
    public IEnumerator Medium_balance() { return Measure(2); }

    [UnityTest, Timeout(3600000)]
    public IEnumerator Hard_balance() { return Measure(3); }

    [UnityTest, Timeout(7200000)]
    public IEnumerator Harder_levels_take_longer_and_cost_more_time_to_distractions()
    {
        // The careful bot dodges the distractions, so it may lose no time at all. The naive bot does not dodge:
        // it shows what the distractions of a level cost a player who walks straight through them.
        var seconds = new float[4];
        var lost = new float[4];
        var all = new List<GameResult>();
        for (int order = 0; order < 4; order++)
        {
            var results = new List<GameResult>();
            yield return PlayManyAsync(LoadLevel(order), seed => new CarefulBot(seed), Seeds, results);
            seconds[order] = Average(results, r => r.RoundSecondsUsed);
            all.AddRange(results);
        }

        // The naive bot with a limited supply ends the round early when the puzzles are gone, and may never meet a
        // distraction. To compare the levels fairly it gets the same 60 seconds on both, with unlimited puzzles.
        foreach (int order in new[] { 1, 3 })
        {
            LevelData level = LoadLevel(order);
            var results = new List<GameResult>();
            yield return PlayManyAsync(level, seed => new NaiveBot(seed), Seeds, results, 120f, () =>
            {
                Override(() => level.puzzleSupply, v => level.puzzleSupply = v, 0);
                Override(() => level.roundSeconds, v => level.roundSeconds = v, 60f);
            });
            lost[order] = Average(results, r => r.SecondsLostToDistractions);
            all.AddRange(results);
        }

        BalanceReport.Write("difficulty_curve", all);
        Debug.Log("Round seconds used by the careful bot per level: " + string.Join(", ", seconds)
                  + " | seconds the naive bot lost to distractions in 60 seconds on Easy and Hard: " + lost[1] + ", " + lost[3]);

        Assert.Greater(seconds[3], seconds[1], "Hard should take longer than Easy.");
        Assert.Greater(lost[3], lost[1], "Hard has more distractions, so a player who does not dodge them should lose more time.");
    }

    [UnityTest, Timeout(3600000)]
    public IEnumerator Contacts_decide_the_medium_level_for_a_player_with_a_so_so_interview()
    {
        // A player who writes a decent but not perfect interview answer (about 79 points) needs the connection bonus
        // (5 points for every contact) to reach the 80 points of the Senior Game Developer job.
        LevelData level = LoadLevel(2);
        var without = new List<GameResult>();
        var with = new List<GameResult>();
        yield return PlayManyAsync(level, seed => new CarefulBot(seed) { AnswerQuality = 0.55f, WantedContacts = 0 }, Seeds, without);
        yield return PlayManyAsync(level, seed => new CarefulBot(seed) { AnswerQuality = 0.55f, WantedContacts = 3 }, Seeds, with);

        var all = new List<GameResult>(without);
        all.AddRange(with);
        BalanceReport.Write("contacts_medium_level", all);
        Debug.Log("Medium level, so-so interview answer: wins without contacts " + WinRate(without).ToString("P0")
                  + ", with contacts " + WinRate(with).ToString("P0")
                  + " | average final score " + Average(without, r => r.FinalScore).ToString("F0")
                  + " vs " + Average(with, r => r.FinalScore).ToString("F0"));

        Assert.IsEmpty(Errors, string.Join("\n", Errors));
        Assert.Greater(WinRate(with), WinRate(without), "Meeting contacts should make a difference on the medium level.");
    }

    private IEnumerator Measure(int order)
    {
        LevelData level = LoadLevel(order);
        var careful = new List<GameResult>();
        var naive = new List<GameResult>();
        yield return PlayManyAsync(level, seed => new CarefulBot(seed), Seeds, careful);
        yield return PlayManyAsync(level, seed => new NaiveBot(seed), Seeds, naive);

        var all = new List<GameResult>(careful);
        all.AddRange(naive);
        string path = BalanceReport.Write("balance_level" + order, all);

        Debug.Log(level.displayName + " | careful: wins " + WinRate(careful).ToString("P0")
                  + ", avg seconds " + Average(careful, r => r.RoundSecondsUsed).ToString("F0")
                  + ", avg hits " + Average(careful, r => r.DistractionHits).ToString("F1")
                  + " | naive: wins " + WinRate(naive).ToString("P0")
                  + ", avg projects " + Average(naive, r => r.ProjectPoints).ToString("F1")
                  + " | report: " + path);

        // A round that ran until the clock was up with no interview is suspicious: the player may have been stuck.
        // The trace shows where it was and what it wanted every 15 seconds.
        foreach (GameResult result in all)
        {
            if (result.Outcome == Outcome.TimeUp && result.Interviews == 0 && result.RoundSecondsUsed >= level.roundSeconds - 1f)
            {
                Debug.Log("The clock ran out without an interview: " + level.displayName + ", " + result.BotName
                          + ", seed " + result.Seed + ", projects " + result.ProjectPoints + "\n" + string.Join("\n", result.Trace));
            }
        }

        Assert.IsEmpty(Errors, string.Join("\n", Errors));
        Assert.GreaterOrEqual(WinRate(careful), CarefulMinWinRate[order], level.displayName + ": a careful player should usually win.");
        Assert.LessOrEqual(WinRate(naive), NaiveMaxWinRate[order], level.displayName + ": a player who guesses should rarely win.");
    }
}
