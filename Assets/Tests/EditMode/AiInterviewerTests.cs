using NUnit.Framework;

// The parts of the AI interviewer that need no internet: the key file, and the messages to and from the API.
public class AiInterviewerTests
{
    private const string Key = "AbCdEf0123456789-_AbCdEf0123456789";

    private static string Reply(string text)
    {
        string escaped = text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
        return "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[{\"text\":\"" + escaped + "\"}]},\"finishReason\":\"STOP\"}]}";
    }

    [Test]
    public void The_key_is_the_first_line_that_is_not_a_remark()
    {
        AiSettings settings = AiSettings.Parse("# paste the key here\r\n\r\n" + Key + "\r\n");

        Assert.AreEqual(Key, settings.Key);
        Assert.AreEqual(AiSettings.DefaultModel, settings.Model);
        Assert.IsTrue(settings.HasKey);
    }

    [Test]
    public void Spaces_quotes_and_invisible_marks_around_the_key_are_removed()
    {
        Assert.AreEqual(Key, AiSettings.Parse("\uFEFF \u200F\"" + Key + "\" \n").Key);
    }

    [Test]
    public void The_file_can_choose_another_model()
    {
        Assert.AreEqual("other-model-1.5", AiSettings.Parse(Key + "\nmodel = x\nMODEL=other-model-1.5").Model);
    }

    [Test]
    public void A_file_without_a_key_has_no_key()
    {
        Assert.IsFalse(AiSettings.Parse("").HasKey);
        Assert.IsFalse(AiSettings.Parse("# only a remark\n").HasKey);
        Assert.IsFalse(AiSettings.Parse("כאן מדביקים את המפתח").HasKey);
    }

    [Test]
    public void The_request_has_the_question_the_answer_and_the_rules()
    {
        string json = GeminiMessages.BuildRequest("Why \"us\"?", "כי אני אוהב\nמשחקים");

        StringAssert.Contains("Why \\\"us\\\"?", json);
        StringAssert.Contains("כי אני אוהב\\nמשחקים", json);
        StringAssert.Contains("systemInstruction", json);
        StringAssert.Contains("\"responseMimeType\":\"application/json\"", json);
    }

    [Test]
    public void A_good_reply_becomes_a_review()
    {
        Assert.IsTrue(GeminiMessages.TryRead(Reply("{\"feedback\": \"דוגמה טובה.\\nכדאי להוסיף תוצאה.\", \"score\": 78}"), out AnswerReview review));

        Assert.AreEqual(78, review.Score);
        Assert.AreEqual("דוגמה טובה. כדאי להוסיף תוצאה.", review.Feedback);
        Assert.IsTrue(review.FromAi);
        Assert.IsFalse(review.IsFailed);
    }

    [Test]
    public void A_score_above_100_is_cut()
    {
        Assert.IsTrue(GeminiMessages.TryRead(Reply("{\"feedback\":\"Good.\",\"score\":250}"), out AnswerReview review));
        Assert.AreEqual(100, review.Score);
    }

    [TestCase("")]
    [TestCase("not json")]
    [TestCase("{}")]
    [TestCase("{\"candidates\":[]}")]
    [TestCase("{\"candidates\":[{\"finishReason\":\"SAFETY\"}]}")]
    [TestCase("{\"promptFeedback\":{\"blockReason\":\"SAFETY\"}}")]
    public void A_reply_without_an_answer_is_a_failure(string json)
    {
        Assert.IsFalse(GeminiMessages.TryRead(json, out AnswerReview review));
        Assert.IsTrue(review.IsFailed);
    }

    [TestCase("hello")]
    [TestCase("{\"feedback\":\"No score.\"}")]
    [TestCase("{\"score\":70}")]
    public void A_reply_with_half_a_review_is_a_failure(string text)
    {
        Assert.IsFalse(GeminiMessages.TryRead(Reply(text), out AnswerReview review));
        Assert.IsTrue(review.IsFailed);
    }
}
