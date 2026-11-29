using NUnit.Framework;

public class MockEvaluatorTests
{
    private const string Question = "Tell me about a project you are proud of?";

    // A long answer that uses every key word of the question (tell, about, project, proud).
    private const string FullAnswer =
        "Let me tell you about the project I am proud of. We built a small game together, I wrote the code, " +
        "tested it with friends, fixed many bugs, and then published it online so that other people could play it too.";

    private static int Score(string answer)
    {
        int result = -1;
        new MockEvaluator().Score(null, Question, answer, score => result = score);
        return result;
    }

    [Test]
    public void A_full_answer_gets_a_high_score()
    {
        Assert.GreaterOrEqual(Score(FullAnswer), 80);
    }

    [Test]
    public void An_answer_with_no_key_words_and_no_length_gets_zero()
    {
        Assert.AreEqual(0, Score("yes ok"));
    }

    [Test]
    public void Key_words_make_the_score_higher()
    {
        Assert.Greater(Score("tell about project proud"), Score("what a lovely sunny day today"));
    }

    [Test]
    public void A_longer_answer_scores_higher_than_a_short_one()
    {
        Assert.Greater(Score(FullAnswer), Score("tell about project proud"));
    }

    [Test]
    public void The_score_is_always_between_0_and_100()
    {
        string huge = string.Join(" ", System.Linq.Enumerable.Repeat(FullAnswer, 5));

        Assert.That(Score(huge), Is.InRange(0, 100));
        Assert.That(Score(""), Is.InRange(0, 100));
    }

    [Test]
    public void Upper_case_does_not_matter()
    {
        Assert.AreEqual(Score("tell about project proud"), Score("TELL ABOUT PROJECT PROUD"));
    }
}
