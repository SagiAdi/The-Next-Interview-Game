using System.Collections.Generic;
using NUnit.Framework;

// The profile is the data that is saved in the cloud. It is plain C#, so it is tested without a network.
public class PlayerProfileTests
{
    private static RoundSummary Round(int level, bool won, int salary, int seconds = 60)
    {
        return new RoundSummary { level = level, levelName = "L" + level, won = won, salary = salary, goal = 10000, seconds = seconds, time = "2026-12-20 10:00:00" };
    }

    [Test]
    public void A_new_profile_is_empty_and_new()
    {
        var profile = new PlayerProfile();
        Assert.IsTrue(profile.IsNewPlayer);
        Assert.AreEqual(1, profile.NextRoundNumber);
        Assert.AreEqual(0, profile.BestSalary(1));
        Assert.AreEqual(0, profile.WinsIn(1));
    }

    [Test]
    public void Recording_a_round_updates_the_totals_and_numbers_the_round()
    {
        var profile = new PlayerProfile();
        profile.Record(Round(1, true, 14000, 50));
        profile.Record(Round(1, false, 4000, 70));

        Assert.AreEqual(2, profile.Rounds);
        Assert.AreEqual(1, profile.Wins);
        Assert.AreEqual(120, profile.TotalSeconds);
        Assert.AreEqual(14000, profile.BestSalary(1));
        Assert.AreEqual(1, profile.WinsIn(1));
        Assert.IsFalse(profile.IsNewPlayer);
        Assert.AreEqual(1, profile.History[0].number);
        Assert.AreEqual(2, profile.History[1].number);
    }

    [Test]
    public void A_worse_round_does_not_lower_the_best_salary()
    {
        var profile = new PlayerProfile();
        profile.Record(Round(2, true, 40000));
        profile.Record(Round(2, false, 10000));
        Assert.AreEqual(40000, profile.BestSalary(2));
    }

    [Test]
    public void The_history_keeps_only_the_last_rounds()
    {
        var profile = new PlayerProfile();
        for (int i = 0; i < PlayerProfile.HistoryLimit + 5; i++)
        {
            profile.Record(Round(0, false, i));
        }

        Assert.AreEqual(PlayerProfile.HistoryLimit, profile.History.Count);
        Assert.AreEqual(6, profile.History[0].number, "the oldest rounds are dropped");
        Assert.AreEqual(PlayerProfile.HistoryLimit + 5, profile.Rounds, "the totals still count every round");
    }

    [Test]
    public void The_profile_survives_a_trip_to_the_cloud_and_back()
    {
        var profile = new PlayerProfile { Username = "dana" };
        profile.Touch("2026-12-20 09:00:00");
        profile.Record(Round(1, true, 14000, 50));
        profile.Record(Round(3, false, 0, 90));

        PlayerProfile loaded = PlayerProfile.FromData("dana", profile.ToData());

        Assert.AreEqual(2, loaded.Rounds);
        Assert.AreEqual(1, loaded.Wins);
        Assert.AreEqual(140, loaded.TotalSeconds);
        Assert.AreEqual(14000, loaded.BestSalary(1));
        Assert.AreEqual(1, loaded.WinsIn(1));
        Assert.AreEqual(2, loaded.History.Count);
        Assert.AreEqual("2026-12-20 09:00:00", loaded.FirstSeen);
        Assert.AreEqual(3, loaded.History[1].level);
    }

    [Test]
    public void Missing_or_broken_data_gives_an_empty_profile_and_no_error()
    {
        var broken = new Dictionary<string, string>
        {
            [PlayerProfile.RoundsKey] = "many",
            [PlayerProfile.HistoryKey] = "{ this is not json",
            [PlayerProfile.BestKeyPrefix + "x"] = "5",
        };

        PlayerProfile profile = PlayerProfile.FromData("dana", broken);
        Assert.AreEqual(0, profile.Rounds);
        Assert.AreEqual(0, profile.History.Count);
        Assert.AreEqual(0, PlayerProfile.FromData("dana", null).Rounds);
    }

    [Test]
    public void The_keys_to_load_cover_every_level()
    {
        string[] keys = PlayerProfile.KeysToLoad(4);
        CollectionAssert.Contains(keys, PlayerProfile.HistoryKey);
        CollectionAssert.Contains(keys, PlayerProfile.BestKeyPrefix + "3");
        CollectionAssert.Contains(keys, PlayerProfile.WinsOfLevelKeyPrefix + "0");
    }

    [Test]
    public void Round_stats_count_answers_and_distractions()
    {
        var stats = new RoundStats();
        stats.RecordAnswer(true);
        stats.RecordAnswer(false);
        stats.RecordAnswer(true);
        stats.RecordDistraction(4f);
        stats.RecordDistraction(6.5f);

        Assert.AreEqual(2, stats.AnswersRight);
        Assert.AreEqual(1, stats.AnswersWrong);
        Assert.AreEqual(2, stats.DistractionHits);
        Assert.AreEqual(10.5f, stats.SecondsLost, 0.001f);

        stats.Reset();
        Assert.AreEqual(0, stats.AnswersRight + stats.AnswersWrong + stats.DistractionHits);
        Assert.AreEqual(0f, stats.SecondsLost);
    }
}
