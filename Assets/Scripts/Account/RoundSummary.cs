using System;
using System.Collections.Generic;
using UnityEngine;

// One finished round, as it is saved in the cloud. The fields are plain numbers and text, so JsonUtility can write them.
[Serializable]
public class RoundSummary
{
    public int level;
    public string levelName;
    public bool won;
    public int salary;
    public int goal;
    public int seconds;
    public int contacts;
    public int right;
    public int wrong;
    public int hits;
    public int lost;

    // Which round of this player it is (1 = the very first one). It tells a new player from a player who knows the game.
    public int number;

    // When the round ended, in UTC, as text.
    public string time;

    public static RoundSummary From(GameSession session, bool won)
    {
        LevelData level = session.SelectedLevel;
        RoundStats stats = session.Stats;
        return new RoundSummary
        {
            level = level != null ? level.order : -1,
            levelName = level != null ? level.displayName : "",
            won = won,
            salary = session.TotalSalary,
            goal = session.SalaryGoal,
            seconds = Mathf.RoundToInt(Mathf.Max(0f, session.RoundSeconds - session.TimeLeft)),
            contacts = session.Connections,
            right = stats.AnswersRight,
            wrong = stats.AnswersWrong,
            hits = stats.DistractionHits,
            lost = Mathf.RoundToInt(stats.SecondsLost),
            time = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
        };
    }
}

// The list of the last rounds. JsonUtility cannot write a list on its own, so it is wrapped.
[Serializable]
public class RoundHistory
{
    public List<RoundSummary> rounds = new List<RoundSummary>();
}
