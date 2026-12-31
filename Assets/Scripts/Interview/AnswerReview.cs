// What the interviewer thinks about one answer: a score from 0 to 100, and a short feedback for the player.
public readonly struct AnswerReview
{
    // The evaluation did not work (no internet, a wrong key...). The interview then uses the offline evaluator.
    public static readonly AnswerReview Failed = new AnswerReview(-1, "", false);

    public AnswerReview(int score, string feedback, bool fromAi)
    {
        Score = score;
        Feedback = feedback;
        FromAi = fromAi;
    }

    public int Score { get; }

    public string Feedback { get; }

    // True when a language model read the answer, false when the score comes from counting words.
    public bool FromAi { get; }

    public bool IsFailed => Score < 0;
}
