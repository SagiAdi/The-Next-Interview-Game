using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Checks the real level assets in Assets/Resources/Levels (created by Tools > Next Interview > Create Everything).
public class LevelAssetsTests
{
    private LevelData[] levels;

    [SetUp]
    public void LoadLevels()
    {
        levels = Resources.LoadAll<LevelData>("Levels").OrderBy(level => level.order).ToArray();
    }

    [Test]
    public void There_is_a_tutorial_and_three_more_levels()
    {
        Assert.AreEqual(4, levels.Length);
        Assert.AreEqual(1, levels.Count(level => level.tutorial));
        Assert.IsTrue(levels[0].tutorial);
    }

    [Test]
    public void Every_map_can_be_played()
    {
        foreach (LevelData level in levels)
        {
            Assert.IsNull(level.Layout.Validate(), level.displayName);
        }
    }

    [Test]
    public void Every_level_has_a_job_on_its_board()
    {
        foreach (LevelData level in levels)
        {
            Assert.IsNotEmpty(level.jobs, level.displayName);
            Assert.IsTrue(level.jobs.All(job => job != null), level.displayName);
        }
    }

    [Test]
    public void The_levels_get_harder()
    {
        for (int i = 2; i < levels.Length; i++)
        {
            Assert.GreaterOrEqual(levels[i].jobs[0].requiredScore, levels[i - 1].jobs[0].requiredScore);
            Assert.GreaterOrEqual(levels[i].jobs[0].requiredProjects, levels[i - 1].jobs[0].requiredProjects);
            Assert.GreaterOrEqual(levels[i].distractionMax, levels[i - 1].distractionMax);
        }
    }

    [Test]
    public void Only_the_tutorial_has_a_story()
    {
        foreach (LevelData level in levels)
        {
            Assert.AreEqual(level.tutorial, level.storyPages.Length > 0, level.displayName);
        }
    }

    [Test]
    public void The_puzzle_room_is_big_enough_for_all_puzzles()
    {
        foreach (LevelData level in levels)
        {
            Assert.GreaterOrEqual(level.Layout.CellsOf(LevelLayout.Room).Count, level.puzzleMax * 4, level.displayName);
        }
    }
}
