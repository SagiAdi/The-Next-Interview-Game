using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Parameter search: a binary search for the number that makes the game balanced. The same seeds are used on every
// step, so the only thing that changes between two steps is the parameter. These tests are slow (many rounds),
// so they only run when you select them by hand in the Test Runner.
public class ParameterSearchTests : PlayTestBase
{
    private static readonly int[] Seeds = { 101, 202, 303, 404 };
    private const int Steps = 5;

    [UnityTest, Explicit("Slow: about 80 rounds"), Timeout(14400000)]
    public IEnumerator How_much_must_a_player_know_to_win_half_of_the_rounds()
    {
        var lines = new List<string> { "level,minimumKnowledge" };
        for (int order = 1; order <= 3; order++)
        {
            LevelData level = LoadLevel(order);

            // The search only makes sense if the level can be won at all.
            var best = new List<GameResult>();
            yield return PlayManyAsync(level, seed => new CarefulBot(seed) { Knowledge = 1f }, Seeds, best);
            Assert.GreaterOrEqual(WinRate(best), 0.5f, level.displayName + ": even a player who knows everything cannot win it.");

            float low = 0f;
            float high = 1f;
            for (int step = 0; step < Steps; step++)
            {
                float knowledge = (low + high) / 2f;
                var results = new List<GameResult>();
                yield return PlayManyAsync(level, seed => new CarefulBot(seed) { Knowledge = knowledge }, Seeds, results);
                if (WinRate(results) >= 0.5f) high = knowledge;
                else low = knowledge;
            }

            Debug.Log(level.displayName + ": a player needs to know about " + high.ToString("P0") + " of the answers to win half of the rounds.");
            lines.Add(level.displayName + "," + high.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
        }

        BalanceReport.WriteLines("search_knowledge", lines);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Explicit("Slow: about 60 rounds"), Timeout(14400000)]
    public IEnumerator How_good_must_the_interview_answer_be_to_win_half_of_the_rounds()
    {
        var lines = new List<string> { "level,minimumAnswerQuality" };
        for (int order = 1; order <= 3; order++)
        {
            LevelData level = LoadLevel(order);
            float low = 0f;
            float high = 1f;
            for (int step = 0; step < Steps; step++)
            {
                float quality = (low + high) / 2f;
                var results = new List<GameResult>();
                yield return PlayManyAsync(level, seed => new CarefulBot(seed) { Knowledge = 1f, AnswerQuality = quality }, Seeds, results);
                if (WinRate(results) >= 0.5f) high = quality;
                else low = quality;
            }

            Debug.Log(level.displayName + ": the interview answer must be about " + high.ToString("P0") + " as good as the best one.");
            lines.Add(level.displayName + "," + high.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
        }

        BalanceReport.WriteLines("search_answer_quality", lines);
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest, Explicit("Slow: about 25 rounds"), Timeout(14400000)]
    public IEnumerator How_long_must_the_round_be_on_the_hard_level()
    {
        LevelData level = LoadLevel(3);
        GameSettings settings = LoadSettings();

        float low = 30f;
        float high = settings.roundSeconds;
        for (int step = 0; step < Steps; step++)
        {
            float seconds = (low + high) / 2f;
            var results = new List<GameResult>();
            yield return PlayManyAsync(level, seed => new CarefulBot(seed), Seeds, results,
                adjust: () => Override(() => settings.roundSeconds, v => settings.roundSeconds = v, seconds));
            if (WinRate(results) >= 0.5f) high = seconds;
            else low = seconds;
        }

        Debug.Log("Hard level: a careful player wins half of the rounds with about " + Mathf.CeilToInt(high) + " seconds.");
        BalanceReport.WriteLines("search_round_seconds", new[] { "level,minimumRoundSeconds", level.displayName + "," + Mathf.CeilToInt(high) });
        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }
}
