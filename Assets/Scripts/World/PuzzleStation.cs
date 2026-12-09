using UnityEngine;

// A programming puzzle in the puzzle room. The player has one try: a right answer gives project points,
// a wrong answer gives nothing. In both cases the puzzle is gone afterwards.
// The question is fixed when the station is first used, so leaving the puzzle and coming back shows the same question.
public class PuzzleStation : Interactable
{
    [SerializeField] private PuzzleRequestChannel puzzleRequests;
    [SerializeField] private MessageChannel messages;

    [SerializeField, Tooltip("1 = easy, 3 = hard. Harder puzzles give more project points.")]
    private int minDifficulty = 1;

    [SerializeField] private int maxDifficulty = 3;

    private PuzzleQuestion question;
    private bool hasQuestion;
    private bool answered;

    public override string Prompt => "Solve puzzle";

    // The level decides how hard its puzzles are. It can be called until the puzzle is first used.
    public void SetDifficultyRange(int min, int max)
    {
        minDifficulty = min;
        maxDifficulty = max;
    }

    public override void Interact()
    {
        if (answered)
        {
            return;
        }

        if (!hasQuestion)
        {
            int difficulty = Random.Range(minDifficulty, maxDifficulty + 1);
            question = PuzzleDealer.Find().Draw(difficulty);
            hasQuestion = true;
        }

        puzzleRequests.Raise(new PuzzleRequest(question, OnAnswered));
    }

    private void OnAnswered(bool correct)
    {
        if (answered)
        {
            return;
        }

        answered = true;
        if (correct)
        {
            GameSession.Instance.AddProject(question.difficulty);
            messages.Raise("Correct! Project completed: +" + question.difficulty + " project point(s).");
        }
        else
        {
            messages.Raise("Wrong answer. That puzzle is gone, find another one.");
        }

        Destroy(gameObject);
    }
}
