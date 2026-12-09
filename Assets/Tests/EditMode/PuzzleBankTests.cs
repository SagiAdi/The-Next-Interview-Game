using System.Collections.Generic;
using NUnit.Framework;

public class PuzzleBankTests
{
    [Test]
    public void Every_difficulty_has_at_least_ten_questions_in_both_languages()
    {
        for (int difficulty = PuzzleBank.MinDifficulty; difficulty <= PuzzleBank.MaxDifficulty; difficulty++)
        {
            int python = 0;
            int java = 0;
            foreach (PuzzleTemplate t in PuzzleBank.Of(difficulty))
            {
                if (t.Language == "Python") python++;
                if (t.Language == "Java") java++;
            }

            Assert.GreaterOrEqual(python, 5, "Python, difficulty " + difficulty);
            Assert.GreaterOrEqual(java, 5, "Java, difficulty " + difficulty);
        }
    }

    [Test]
    public void Every_question_is_well_formed()
    {
        foreach (PuzzleTemplate t in PuzzleBank.All)
        {
            Assert.IsNotEmpty(t.Prompt);
            Assert.IsTrue(t.Language == "Python" || t.Language == "Java", t.Prompt);
            Assert.That(t.Difficulty, Is.InRange(PuzzleBank.MinDifficulty, PuzzleBank.MaxDifficulty), t.Prompt);

            var options = new HashSet<string>(t.Wrong) { t.Correct };
            Assert.AreEqual(4, options.Count, "The four options must all be different: " + t.Prompt + " " + t.Code);
        }
    }

    [Test]
    public void The_same_question_is_never_in_the_bank_twice()
    {
        var seen = new HashSet<string>();
        foreach (PuzzleTemplate t in PuzzleBank.All)
        {
            Assert.IsTrue(seen.Add(t.Prompt + "|" + t.Code), "Duplicate: " + t.Prompt + " " + t.Code);
        }
    }
}

public class PuzzleDeckTests
{
    [Test]
    public void The_correct_index_points_at_the_correct_answer()
    {
        var deck = new PuzzleDeck(1);
        for (int i = 0; i < 100; i++)
        {
            PuzzleQuestion q = deck.Draw(1 + i % 3);
            Assert.AreEqual(4, q.options.Length);
            Assert.That(q.correctIndex, Is.InRange(0, 3));
            bool found = false;
            foreach (PuzzleTemplate t in PuzzleBank.Of(q.difficulty))
            {
                if (t.Prompt == q.prompt && t.Code == q.code)
                {
                    Assert.AreEqual(t.Correct, q.CorrectAnswer);
                    found = true;
                }
            }

            Assert.IsTrue(found);
        }
    }

    [Test]
    public void A_question_comes_again_only_after_all_the_others_of_its_difficulty()
    {
        var deck = new PuzzleDeck(5);
        int count = PuzzleBank.Of(2).Count;
        var seen = new HashSet<string>();
        for (int i = 0; i < count; i++)
        {
            PuzzleQuestion q = deck.Draw(2);
            Assert.IsTrue(seen.Add(q.prompt + "|" + q.code), "A question came twice before the others");
        }
    }

    [Test]
    public void The_same_seed_gives_the_same_questions()
    {
        var a = new PuzzleDeck(42);
        var b = new PuzzleDeck(42);
        for (int i = 0; i < 20; i++)
        {
            PuzzleQuestion x = a.Draw(2);
            PuzzleQuestion y = b.Draw(2);
            Assert.AreEqual(x.prompt + x.code, y.prompt + y.code);
            Assert.AreEqual(x.correctIndex, y.correctIndex);
        }
    }

    [Test]
    public void A_difficulty_outside_the_range_is_clamped()
    {
        var deck = new PuzzleDeck(3);
        Assert.AreEqual(1, deck.Draw(-5).difficulty);
        Assert.AreEqual(3, deck.Draw(99).difficulty);
    }

    [Test]
    public void The_right_answer_is_not_always_in_the_same_place()
    {
        var deck = new PuzzleDeck(9);
        var positions = new HashSet<int>();
        for (int i = 0; i < 40; i++)
        {
            positions.Add(deck.Draw(1).correctIndex);
        }

        Assert.Greater(positions.Count, 1);
    }
}
