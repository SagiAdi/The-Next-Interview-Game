// The numbers of the round that is in progress: how the player answered and how often a distraction hit him.
// They are saved with the round at the end (see RoundSummary). The game fills them through two calls, so no
// other class has to count anything.
public class RoundStats
{
    public int AnswersRight { get; private set; }

    public int AnswersWrong { get; private set; }

    public int DistractionHits { get; private set; }

    public float SecondsLost { get; private set; }

    public void Reset()
    {
        AnswersRight = 0;
        AnswersWrong = 0;
        DistractionHits = 0;
        SecondsLost = 0f;
    }

    public void RecordAnswer(bool correct)
    {
        if (correct)
        {
            AnswersRight++;
        }
        else
        {
            AnswersWrong++;
        }
    }

    public void RecordDistraction(float seconds)
    {
        DistractionHits++;
        SecondsLost += seconds;
    }
}
