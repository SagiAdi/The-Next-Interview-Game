using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Checks the real level assets in Assets/Resources/Levels (created by Tools > Next Interview > Create Everything).
public class LevelAssetsTests
{
    private LevelData[] levels;

    private IEnumerable<LevelData> BigLevels => levels.Where(level => !level.tutorial);

    [SetUp]
    public void LoadLevels()
    {
        levels = Resources.LoadAll<LevelData>("Levels").OrderBy(level => level.order).ToArray();
    }

    // How many project points a player who answers every puzzle right earns on average.
    private static float PerfectPoints(LevelData level)
    {
        return level.puzzleSupply * (level.puzzleMinDifficulty + level.puzzleMaxDifficulty) / 2f;
    }

    // The groups of jobs of a level that together pay the salary goal.
    private static List<List<JobOffer>> GroupsThatReachTheGoal(LevelData level)
    {
        var groups = new List<List<JobOffer>>();
        for (int mask = 1; mask < 1 << level.jobs.Length; mask++)
        {
            var group = new List<JobOffer>();
            for (int i = 0; i < level.jobs.Length; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    group.Add(level.jobs[i]);
                }
            }

            if (group.Sum(job => job.salary) >= level.salaryGoal)
            {
                groups.Add(group);
            }
        }

        return groups;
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
    public void Every_level_has_jobs_on_its_board()
    {
        foreach (LevelData level in levels)
        {
            Assert.IsNotEmpty(level.jobs, level.displayName);
            Assert.IsTrue(level.jobs.All(job => job != null), level.displayName);
        }
    }

    [Test]
    public void The_tutorial_fits_on_the_screen_and_the_other_maps_are_bigger_than_the_screen()
    {
        foreach (LevelData level in levels)
        {
            float halfHeightToFit = level.Layout.Height / 2f + 0.5f;
            if (level.tutorial)
            {
                Assert.LessOrEqual(halfHeightToFit, CameraFollow.BigMapHalfHeight, level.displayName);
            }
            else
            {
                Assert.Greater(halfHeightToFit, CameraFollow.BigMapHalfHeight, level.displayName + ": the camera must have to follow the player.");
                Assert.GreaterOrEqual(level.Layout.Width, 40, level.displayName);
            }
        }
    }

    [Test]
    public void The_maps_grow_with_the_levels()
    {
        for (int i = 2; i < levels.Length; i++)
        {
            Assert.Greater(levels[i].Layout.Width * levels[i].Layout.Height, levels[i - 1].Layout.Width * levels[i - 1].Layout.Height);
        }
    }

    [Test]
    public void The_big_levels_have_an_interview_room_with_the_job_board_in_it()
    {
        foreach (LevelData level in BigLevels)
        {
            LevelLayout layout = level.Layout;
            Assert.GreaterOrEqual(layout.CellsOf(LevelLayout.InterviewRoom).Count, 30, level.displayName);

            foreach (Cell board in layout.CellsOf(LevelLayout.Board))
            {
                bool nextToTheRoom = new[] { new Cell(board.x + 1, board.y), new Cell(board.x - 1, board.y), new Cell(board.x, board.y + 1), new Cell(board.x, board.y - 1) }
                    .Any(near => layout.IsInside(near) && layout.At(near) == LevelLayout.InterviewRoom);
                Assert.IsTrue(nextToTheRoom, level.displayName + ": the job board at " + board.x + "," + board.y + " is not in the interview room.");
            }
        }
    }

    [Test]
    public void Every_level_has_a_place_for_each_of_its_people_and_the_big_levels_have_spare_places()
    {
        foreach (LevelData level in levels)
        {
            int places = level.Layout.CellsOf(LevelLayout.ContactZone).Count;
            Assert.IsNotEmpty(level.contacts, level.displayName);
            Assert.GreaterOrEqual(places, level.contacts.Length, level.displayName);
            if (!level.tutorial)
            {
                Assert.GreaterOrEqual(places, level.contacts.Length + 2, level.displayName + ": too few places, the people would always be in the same spots.");
            }
        }
    }

    [Test]
    public void The_people_of_a_level_are_different_and_complete()
    {
        foreach (LevelData level in levels)
        {
            Assert.AreEqual(level.contacts.Length, level.contacts.Select(contact => contact.personName).Distinct().Count(),
                level.displayName + ": two people have the same name.");
            foreach (ContactProfile contact in level.contacts)
            {
                Assert.IsNotEmpty(contact.personName);
                Assert.IsNotEmpty(contact.role, contact.personName);
                Assert.IsNotEmpty(contact.company, contact.personName);
                Assert.IsNotEmpty(contact.line, contact.personName);
                Assert.Greater(contact.timeCostSeconds, 0f, contact.personName);
                Assert.GreaterOrEqual(contact.interviewBonus, 1, contact.personName);
            }
        }
    }

    [Test]
    public void The_big_levels_have_good_and_bad_deals_so_the_player_has_to_choose()
    {
        foreach (LevelData level in BigLevels)
        {
            float[] pointsPerSecond = level.contacts.Select(contact => contact.interviewBonus / contact.timeCostSeconds).ToArray();
            Assert.GreaterOrEqual(pointsPerSecond.Max() / pointsPerSecond.Min(), 2f, level.displayName);
            Assert.GreaterOrEqual(level.contacts.Select(contact => contact.timeCostSeconds).Distinct().Count(), 3, level.displayName);
        }
    }

    [Test]
    public void Every_level_has_a_salary_goal_that_the_jobs_can_pay()
    {
        foreach (LevelData level in levels)
        {
            Assert.Greater(level.salaryGoal, 0, level.displayName);
            Assert.IsNotEmpty(GroupsThatReachTheGoal(level), level.displayName + ": the jobs cannot pay the goal.");
        }
    }

    [Test]
    public void On_the_big_levels_the_goal_is_reached_by_one_big_job_or_by_several_small_ones()
    {
        foreach (LevelData level in BigLevels)
        {
            List<List<JobOffer>> groups = GroupsThatReachTheGoal(level);
            Assert.IsTrue(groups.Any(group => group.Count == 1), level.displayName + ": no single job reaches the goal.");
            Assert.IsTrue(groups.Any(group => group.Count >= 2), level.displayName + ": no group of small jobs reaches the goal.");
        }
    }

    [Test]
    public void A_job_that_pays_more_uses_more_projects_and_asks_for_a_better_score()
    {
        foreach (LevelData level in levels)
        {
            JobOffer[] bySalary = level.jobs.OrderBy(job => job.salary).ToArray();
            for (int i = 1; i < bySalary.Length; i++)
            {
                Assert.Greater(bySalary[i].requiredProjects, bySalary[i - 1].requiredProjects, level.displayName + ": " + bySalary[i].title);
                Assert.Greater(bySalary[i].requiredScore, bySalary[i - 1].requiredScore, level.displayName + ": " + bySalary[i].title);
            }
        }
    }

    [Test]
    public void The_levels_get_harder()
    {
        for (int i = 1; i < levels.Length; i++)
        {
            Assert.Greater(levels[i].salaryGoal, levels[i - 1].salaryGoal);
            Assert.GreaterOrEqual(levels[i].jobs.Max(job => job.requiredScore), levels[i - 1].jobs.Max(job => job.requiredScore));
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

    [Test]
    public void Every_level_has_a_limited_supply_of_puzzles_that_can_pay_for_its_goal()
    {
        foreach (LevelData level in levels)
        {
            Assert.Greater(level.puzzleSupply, 0, level.displayName + ": the supply must be limited.");

            // Even a perfect player must be able to afford the cheapest way to the goal.
            int cheapest = GroupsThatReachTheGoal(level).Min(group => group.Sum(job => job.requiredProjects));
            Assert.GreaterOrEqual(level.puzzleSupply * level.puzzleMaxDifficulty, cheapest, level.displayName + ": even a perfect player could not earn enough projects.");
        }
    }

    [Test]
    public void The_puzzles_decide_the_round_a_player_who_guesses_cannot_win_by_luck()
    {
        // The cheapest way to the goal needs between about a third and four fifths of the points that a perfect player
        // earns. Less would be too easy, more would leave no room for a mistake. The tutorial only teaches.
        foreach (LevelData level in BigLevels)
        {
            int cheapest = GroupsThatReachTheGoal(level).Min(group => group.Sum(job => job.requiredProjects));
            float share = cheapest / PerfectPoints(level);
            Assert.GreaterOrEqual(share, 0.35f, level.displayName);
            Assert.LessOrEqual(share, 0.85f, level.displayName);
        }
    }

    [Test]
    public void The_bigger_the_level_the_more_time_the_player_gets()
    {
        foreach (LevelData level in levels)
        {
            Assert.Greater(level.roundSeconds, 0f, level.displayName);
        }

        for (int i = 2; i < levels.Length; i++)
        {
            Assert.Greater(levels[i].roundSeconds, levels[i - 1].roundSeconds);
        }
    }
}
