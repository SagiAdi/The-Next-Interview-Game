using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class PuzzleGeneratorTests
{
    private const int Repeats = 200;

    [Test]
    public void Every_question_has_four_different_options()
    {
        for (int difficulty = 1; difficulty <= 3; difficulty++)
        {
            for (int i = 0; i < Repeats; i++)
            {
                PuzzleQuestion question = PuzzleGenerator.Generate(difficulty);

                Assert.AreEqual(4, question.options.Length);
                Assert.AreEqual(4, question.options.Distinct().Count(), question.question);
                Assert.That(question.correctIndex, Is.InRange(0, 3));
            }
        }
    }

    [Test]
    public void The_marked_answer_is_the_right_one()
    {
        for (int difficulty = 1; difficulty <= 3; difficulty++)
        {
            for (int i = 0; i < Repeats; i++)
            {
                PuzzleQuestion question = PuzzleGenerator.Generate(difficulty);

                Assert.AreEqual(Expected(question.question), question.options[question.correctIndex], question.question);
            }
        }
    }

    [TestCase(2, 4, 1, 2)]
    [TestCase(6, 3, 2, 1)]
    [TestCase(3, 7, 3, 7)]
    public void Fractions_are_kept_in_lowest_terms(int num, int den, int expectedNum, int expectedDen)
    {
        var fraction = new Fraction(num, den);

        Assert.AreEqual(expectedNum, fraction.num);
        Assert.AreEqual(expectedDen, fraction.den);
    }

    [Test]
    public void A_whole_number_is_written_without_a_denominator()
    {
        Assert.AreEqual("2", new Fraction(6, 3).ToString());
        Assert.AreEqual("1/2", new Fraction(2, 4).ToString());
    }

    // Solves the question text again, in a different way than the generator.
    private static string Expected(string text)
    {
        Match m = Regex.Match(text, @"(\d+)/(\d+) (\+|x|divided by) (\d+)/(\d+)");
        int a = int.Parse(m.Groups[1].Value);
        int b = int.Parse(m.Groups[2].Value);
        int c = int.Parse(m.Groups[4].Value);
        int d = int.Parse(m.Groups[5].Value);

        switch (m.Groups[3].Value)
        {
            case "+":
                return new Fraction(a * d + c * b, b * d).ToString();
            case "x":
                return new Fraction(a * c, b * d).ToString();
            default:
                return new Fraction(a * d, b * c).ToString();
        }
    }
}
