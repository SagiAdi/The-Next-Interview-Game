using NUnit.Framework;

public class MockEvaluatorTests
{
    private const string Question = "Tell me about a project you are proud of?";

    // A long answer that uses every key word of the question (tell, about, project, proud).
    private const string FullAnswer =
        "Let me tell you about the project I am proud of. We built a small game together, I wrote the code, " +
        "tested it with friends, fixed many bugs, and then published it online so that other people could play it too.";

    private static AnswerReview Review(string answer)
    {
        AnswerReview result = AnswerReview.Failed;
        new MockEvaluator().Review(null, Question, answer, review => result = review);
        return result;
    }

    private static int Score(string answer)
    {
        return Review(answer).Score;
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
    public void Repeating_the_key_words_of_the_question_does_not_help()
    {
        string stuffed = string.Join(" ", System.Linq.Enumerable.Repeat("tell about project proud", 40));

        Assert.LessOrEqual(Score(stuffed), 10);
        Assert.Less(Score(stuffed), Score(FullAnswer));
    }

    [Test]
    public void An_answer_with_only_the_key_words_of_the_question_gets_at_most_half()
    {
        Assert.LessOrEqual(Score("tell about project proud"), 50);
    }

    [Test]
    public void Own_words_are_needed_for_a_top_score()
    {
        // Same key words, and more and more different words of its own.
        int few = Score("tell about project proud games");
        int many = Score(FullAnswer);

        Assert.Less(few, many);
        Assert.GreaterOrEqual(many, 80);
    }

    [Test]
    public void The_same_extra_word_again_and_again_adds_nothing()
    {
        int once = Score("tell about project proud games");
        int repeated = Score("tell about project proud games games games games games games");

        Assert.LessOrEqual(repeated, once);
    }

    [Test]
    public void Upper_case_does_not_matter()
    {
        Assert.AreEqual(Score("tell about project proud"), Score("TELL ABOUT PROJECT PROUD"));
    }

    [Test]
    public void Every_answer_gets_a_feedback_and_it_is_not_from_the_ai()
    {
        foreach (string answer in new[] { "", "yes ok", FullAnswer, "כן, בטח" })
        {
            Assert.IsNotEmpty(Review(answer).Feedback, answer);
            Assert.IsFalse(Review(answer).FromAi, answer);
        }
    }

    [Test]
    public void The_feedback_is_different_for_a_weak_and_a_full_answer()
    {
        Assert.AreNotEqual(Review("tell about project proud").Feedback, Review(FullAnswer).Feedback);
    }

    [Test]
    public void A_full_hebrew_answer_gets_a_high_score_and_a_hebrew_feedback()
    {
        AnswerReview review = Review(
            "בשנה שעברה בניתי משחק מחשב בתור פרויקט גמר. תכננתי את הרמות, כתבתי את הקוד, ביקשתי מחברים לשחק, " +
            "רשמתי מה הפריע להם ותיקנתי עשר תקלות. בסוף פרסמתי אותו באתר וקיבלתי תגובות טובות ממאה שחקנים.");

        Assert.GreaterOrEqual(review.Score, 80);
        Assert.IsTrue(HebrewText.IsHebrew(review.Feedback));
    }

    [Test]
    public void A_short_hebrew_answer_gets_a_low_score()
    {
        Assert.Less(Score("אני אוהב מחשבים"), 30);
    }
}
