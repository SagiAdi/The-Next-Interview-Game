using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

// The shared part of every play test (a bot plays the real scenes):
//  - one game frame = FrameSeconds of game time (Time.captureDeltaTime), so a test is much faster than a real round
//    and the same on every computer;
//  - every run starts with a fresh GameSession and a fixed random seed;
//  - parameters that a test changes (GameSettings, LevelData) are restored after the test, even when it fails;
//  - errors in the Console are counted, so a test can fail because of them.
public abstract class PlayTestBase
{
    protected const float FrameSeconds = 1f / 20f;
    protected const float MaxGameSeconds = 900f;

    private readonly List<Action> restoreActions = new List<Action>();
    private readonly List<string> errors = new List<string>();

    // The result of the last PlayAsync.
    protected GameResult Result { get; private set; }

    // The errors that the Console showed during the test (the offline live-config warning is not an error).
    protected IReadOnlyList<string> Errors => errors;

    [SetUp]
    public void BasePlaySetUp()
    {
        errors.Clear();
        AiSettings.IgnoreFile = true;
        Time.captureDeltaTime = FrameSeconds;
        // The Test Runner would fail a test at the first logged error. We count them ourselves and the test decides.
        LogAssert.ignoreFailingMessages = true;
        Application.logMessageReceived += OnLog;
    }

    [TearDown]
    public void BasePlayTearDown()
    {
        Application.logMessageReceived -= OnLog;
        AiSettings.IgnoreFile = false;
        LogAssert.ignoreFailingMessages = false;
        Time.captureDeltaTime = 0f;

        for (int i = restoreActions.Count - 1; i >= 0; i--)
        {
            restoreActions[i]();
        }

        restoreActions.Clear();
        DestroySession();
    }

    private void OnLog(string message, string stackTrace, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            errors.Add(message);
        }
    }

    // ---------- parameters ----------

    protected static LevelData LoadLevel(int order)
    {
        foreach (LevelData level in Resources.LoadAll<LevelData>("Levels"))
        {
            if (level.order == order)
            {
                return level;
            }
        }

        throw new InvalidOperationException("There is no level with order " + order + " in Resources/Levels.");
    }

    protected static GameSettings LoadSettings()
    {
        return Resources.Load<GameSettings>("GameSettings");
    }

    // Changes a parameter for this test only. The old value comes back in TearDown.
    protected void Override<T>(Func<T> get, Action<T> set, T value)
    {
        T old = get();
        restoreActions.Add(() => set(old));
        set(value);
    }

    // ---------- playing ----------

    // Plays one round of the given level with the given bot and puts the outcome in Result.
    // "adjust" runs before the game starts: it is the place to Override parameters.
    protected IEnumerator PlayAsync(LevelData level, Bot bot, int seed, float maxGameSeconds = MaxGameSeconds, Action adjust = null)
    {
        DestroySession();
        yield return null;

        adjust?.Invoke();
        UnityEngine.Random.InitState(seed);

        GameSession session = GameSession.Instance;
        session.SelectedLevel = level;
        session.StartRound(); // the level decides how long the round is, so the clock starts after it is chosen

        Result = new GameResult { Level = level.displayName, BotName = bot.Name, Seed = seed };
        using (new RunRecorder(Result))
        {
            SceneManager.LoadScene(Scenes.City);

            float elapsed = 0f;
            float nextTrace = 0f;
            while (true)
            {
                yield return null;
                elapsed += Time.deltaTime;

                string scene = SceneManager.GetActiveScene().name;
                if (scene == Scenes.Win)
                {
                    Result.Outcome = Outcome.Won;
                    break;
                }

                if (scene == Scenes.GameOver)
                {
                    Result.Outcome = Outcome.TimeUp;
                    break;
                }

                if (elapsed >= maxGameSeconds)
                {
                    Result.Outcome = Outcome.Stopped;
                    break;
                }

                bot.Tick();
                if (elapsed >= nextTrace)
                {
                    nextTrace += 15f;
                    Result.Trace.Add(elapsed.ToString("F0") + "s: " + bot.Describe());
                }
            }

            Result.Note = bot.Describe();
        }
    }

    // Runs the same bot on several seeds and returns every result. A bot is made for each seed by the factory.
    protected IEnumerator PlayManyAsync(LevelData level, Func<int, Bot> makeBot, int[] seeds, List<GameResult> into,
                                        float maxGameSeconds = MaxGameSeconds, Action adjust = null)
    {
        foreach (int seed in seeds)
        {
            yield return PlayAsync(level, makeBot(seed), seed, maxGameSeconds, adjust);
            into.Add(Result);
        }
    }

    protected static float WinRate(List<GameResult> results)
    {
        int wins = 0;
        foreach (GameResult result in results)
        {
            if (result.Won) wins++;
        }

        return results.Count == 0 ? 0f : (float)wins / results.Count;
    }

    protected static float Average(List<GameResult> results, Func<GameResult, float> value)
    {
        float sum = 0f;
        foreach (GameResult result in results)
        {
            sum += value(result);
        }

        return results.Count == 0 ? 0f : sum / results.Count;
    }

    private static void DestroySession()
    {
        var old = Object.FindAnyObjectByType<GameSession>();
        if (old != null)
        {
            Object.DestroyImmediate(old.gameObject);
        }
    }
}
