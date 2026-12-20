using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Smoke tests: does the game start and run at all? Quick, and they fail on any error in the Console.
public class SmokeTests : PlayTestBase
{
    private static readonly string[] AllScenes = { Scenes.Menu, Scenes.City, Scenes.Interview, Scenes.Win, Scenes.GameOver };

    [UnityTest]
    public IEnumerator Every_scene_opens_without_errors()
    {
        foreach (string scene in AllScenes)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
        }

        Assert.IsEmpty(Errors, string.Join("\n", Errors));
    }

    [UnityTest]
    public IEnumerator Tutorial_runs_for_20_seconds_without_errors() { return RunFor(0); }

    [UnityTest]
    public IEnumerator Easy_runs_for_20_seconds_without_errors() { return RunFor(1); }

    [UnityTest]
    public IEnumerator Medium_runs_for_20_seconds_without_errors() { return RunFor(2); }

    [UnityTest]
    public IEnumerator Hard_runs_for_20_seconds_without_errors() { return RunFor(3); }

    private IEnumerator RunFor(int order)
    {
        yield return PlayAsync(LoadLevel(order), new CarefulBot(1), 1, 20f);

        Assert.IsEmpty(Errors, string.Join("\n", Errors));
        Assert.AreNotEqual(Outcome.TimeUp, Result.Outcome, "The round cannot end after 20 seconds.");

        // After 20 seconds the bot may be in the middle of an interview (the player is not in the city then).
        if (Result.Outcome == Outcome.Stopped && SceneManager.GetActiveScene().name == Scenes.City)
        {
            Assert.IsNotNull(Object.FindAnyObjectByType<PlayerMover>(), "The player is missing from the city.");
        }
    }
}
