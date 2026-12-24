using System.Collections.Generic;
using NUnit.Framework;

public class RaceRulesTests
{
    private const int Goal = 14000;

    [Test]
    public void The_race_goes_on_until_somebody_reaches_the_goal()
    {
        Assert.AreEqual(RaceResult.Open, RaceRules.Decide(10000, 4000, 0, 5, Goal, false));
    }

    [Test]
    public void The_first_to_reach_the_goal_wins()
    {
        Assert.AreEqual(RaceResult.First, RaceRules.Decide(Goal, 4000, 0, 9, Goal, false));
        Assert.AreEqual(RaceResult.Second, RaceRules.Decide(10000, 17000, 9, 0, Goal, false));
    }

    [Test]
    public void When_the_time_is_up_the_higher_salary_wins()
    {
        Assert.AreEqual(RaceResult.Second, RaceRules.Decide(4000, 10000, 9, 0, Goal, true));
    }

    [Test]
    public void The_same_salary_is_decided_by_projects_and_then_it_is_a_draw()
    {
        Assert.AreEqual(RaceResult.First, RaceRules.Decide(4000, 4000, 3, 2, Goal, true));
        Assert.AreEqual(RaceResult.Draw, RaceRules.Decide(0, 0, 2, 2, Goal, true));
    }

    [Test]
    public void Puzzles_never_stand_next_to_a_doorway_or_a_wall()
    {
        var layout = new LevelLayout(new[]
        {
            "##########",
            "#...#,,,,#",
            "#.P..,,,,#",
            "#...#,,,,#",
            "#JJ.#,,,,#",
            "##########",
        });

        List<Cell> cells = RaceRules.PuzzleCells(layout);

        Assert.AreEqual(4, cells.Count);
        foreach (Cell cell in cells)
        {
            Assert.That(cell.x, Is.InRange(6, 7));
            Assert.That(cell.y, Is.InRange(2, 3));
        }
    }

    [Test]
    public void Two_puzzles_keep_a_distance()
    {
        var taken = new[] { new Cell(5, 5) };

        Assert.IsFalse(RaceRules.IsFarFromAll(new Cell(6, 6), taken));
        Assert.IsTrue(RaceRules.IsFarFromAll(new Cell(7, 5), taken));
    }
}

public class RacePuzzlesTests
{
    [Test]
    public void Both_players_get_the_same_question_for_the_same_id_in_any_order()
    {
        var first = new RacePuzzles(77, 1, 2);
        var second = new RacePuzzles(77, 1, 2);
        PuzzleQuestion late = second.Question(12);

        for (int id = 1; id <= 12; id++)
        {
            Assert.AreEqual(first.Question(id).prompt, second.Question(id).prompt);
            Assert.AreEqual(first.Question(id).code, second.Question(id).code);
            Assert.AreEqual(first.Question(id).options, second.Question(id).options);
            Assert.AreEqual(first.Question(id).correctIndex, second.Question(id).correctIndex);
        }

        Assert.AreEqual(late.code, first.Question(12).code);
    }

    [Test]
    public void The_difficulty_stays_in_the_range_of_the_level()
    {
        var puzzles = new RacePuzzles(5, 1, 2);
        for (int id = 1; id <= 40; id++)
        {
            Assert.That(puzzles.Question(id).difficulty, Is.InRange(1, 2));
        }
    }
}
