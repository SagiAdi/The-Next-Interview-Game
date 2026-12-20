using System;
using System.Collections.Generic;
using UnityEngine;

// Everything the game remembers about one player. It lives in the cloud as key/value text pairs (see ToData and FromData)
// and has no connection to Unity services, so it can be tested without a network.
//
// What is saved, and when: the profile is saved after every round (win or loss). A round is the natural save point of this game,
// because nothing important happens between two rounds and saving more often would only cost network calls.
public class PlayerProfile
{
    public const string UsernameKey = "username";
    public const string RoundsKey = "rounds";
    public const string WinsKey = "wins";
    public const string SecondsKey = "seconds";
    public const string FirstSeenKey = "first";
    public const string LastSeenKey = "last";
    public const string HistoryKey = "history";
    public const string BestKeyPrefix = "best_";
    public const string WinsOfLevelKeyPrefix = "wins_";

    // The history keeps the last rounds only, so the saved text stays small.
    public const int HistoryLimit = 25;

    private readonly Dictionary<int, int> bestSalary = new Dictionary<int, int>();
    private readonly Dictionary<int, int> winsOfLevel = new Dictionary<int, int>();

    public string Username { get; set; } = "";

    public int Rounds { get; private set; }

    public int Wins { get; private set; }

    public int TotalSeconds { get; private set; }

    public string FirstSeen { get; private set; } = "";

    public string LastSeen { get; private set; } = "";

    public List<RoundSummary> History { get; } = new List<RoundSummary>();

    // True until the first round is finished.
    public bool IsNewPlayer => Rounds == 0;

    // The best total salary the player reached in a level (0 = never got a job there).
    public int BestSalary(int level)
    {
        return bestSalary.TryGetValue(level, out int value) ? value : 0;
    }

    public int WinsIn(int level)
    {
        return winsOfLevel.TryGetValue(level, out int value) ? value : 0;
    }

    // The number the next round will have.
    public int NextRoundNumber => Rounds + 1;

    public void Touch(string nowUtc)
    {
        if (string.IsNullOrEmpty(FirstSeen))
        {
            FirstSeen = nowUtc;
        }

        LastSeen = nowUtc;
    }

    // Adds a finished round to the totals and the history.
    public void Record(RoundSummary round)
    {
        round.number = NextRoundNumber;
        Rounds++;
        TotalSeconds += round.seconds;
        if (round.won)
        {
            Wins++;
            winsOfLevel[round.level] = WinsIn(round.level) + 1;
        }

        if (round.salary > BestSalary(round.level))
        {
            bestSalary[round.level] = round.salary;
        }

        History.Add(round);
        while (History.Count > HistoryLimit)
        {
            History.RemoveAt(0);
        }

        Touch(round.time);
    }

    // The pairs that are written to the cloud.
    public Dictionary<string, string> ToData()
    {
        var data = new Dictionary<string, string>
        {
            [UsernameKey] = Username,
            [RoundsKey] = Rounds.ToString(),
            [WinsKey] = Wins.ToString(),
            [SecondsKey] = TotalSeconds.ToString(),
            [FirstSeenKey] = FirstSeen,
            [LastSeenKey] = LastSeen,
            [HistoryKey] = JsonUtility.ToJson(new RoundHistory { rounds = History }),
        };

        foreach (KeyValuePair<int, int> pair in bestSalary)
        {
            data[BestKeyPrefix + pair.Key] = pair.Value.ToString();
        }

        foreach (KeyValuePair<int, int> pair in winsOfLevel)
        {
            data[WinsOfLevelKeyPrefix + pair.Key] = pair.Value.ToString();
        }

        return data;
    }

    // The keys to ask the cloud for, for the levels 0 to levelCount - 1.
    public static string[] KeysToLoad(int levelCount)
    {
        var keys = new List<string> { UsernameKey, RoundsKey, WinsKey, SecondsKey, FirstSeenKey, LastSeenKey, HistoryKey };
        for (int level = 0; level < levelCount; level++)
        {
            keys.Add(BestKeyPrefix + level);
            keys.Add(WinsOfLevelKeyPrefix + level);
        }

        return keys.ToArray();
    }

    // Builds a profile from what the cloud returned. Missing or broken values count as empty, so a new player
    // (or a player whose data was written by an older version of the game) never causes an error.
    public static PlayerProfile FromData(string username, IDictionary<string, string> data)
    {
        var profile = new PlayerProfile { Username = username };
        if (data == null)
        {
            return profile;
        }

        profile.Rounds = ReadInt(data, RoundsKey);
        profile.Wins = ReadInt(data, WinsKey);
        profile.TotalSeconds = ReadInt(data, SecondsKey);
        profile.FirstSeen = ReadText(data, FirstSeenKey);
        profile.LastSeen = ReadText(data, LastSeenKey);

        foreach (KeyValuePair<string, string> pair in data)
        {
            if (TryLevelKey(pair.Key, BestKeyPrefix, out int bestLevel) && int.TryParse(pair.Value, out int best))
            {
                profile.bestSalary[bestLevel] = best;
            }
            else if (TryLevelKey(pair.Key, WinsOfLevelKeyPrefix, out int winLevel) && int.TryParse(pair.Value, out int wins))
            {
                profile.winsOfLevel[winLevel] = wins;
            }
        }

        string history = ReadText(data, HistoryKey);
        if (!string.IsNullOrEmpty(history))
        {
            try
            {
                RoundHistory parsed = JsonUtility.FromJson<RoundHistory>(history);
                if (parsed != null && parsed.rounds != null)
                {
                    profile.History.AddRange(parsed.rounds);
                }
            }
            catch (ArgumentException)
            {
                // A history that cannot be read is dropped: the totals above are still right.
            }
        }

        return profile;
    }

    private static bool TryLevelKey(string key, string prefix, out int level)
    {
        level = 0;
        return key.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(key.Substring(prefix.Length), out level);
    }

    private static int ReadInt(IDictionary<string, string> data, string key)
    {
        return data.TryGetValue(key, out string text) && int.TryParse(text, out int value) ? value : 0;
    }

    private static string ReadText(IDictionary<string, string> data, string key)
    {
        return data.TryGetValue(key, out string text) && text != null ? text : "";
    }
}
