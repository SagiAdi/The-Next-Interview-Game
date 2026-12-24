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
    private System.Action<bool> sharedAnswer;

    public override string Prompt => "Solve puzzle";

    public PuzzleQuestion Question => question;

    private void Start()
    {
        Glow.Attach(gameObject, new Color(1f, 0.85f, 0.25f), 0.7f);
    }

    // The level decides how hard its puzzles are. It can be called until the puzzle is first used.
    public void SetDifficultyRange(int min, int max)
    {
        minDifficulty = min;
        maxDifficulty = max;
    }

    // In a race the question is the same for both players, and the shared state decides who gets the points
    // and removes the puzzle (see RaceCity).
    public void SetSharedPuzzle(PuzzleQuestion sharedQuestion, System.Action<bool> onAnswered)
    {
        question = sharedQuestion;
        hasQuestion = true;
        sharedAnswer = onAnswered;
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
        if (sharedAnswer != null)
        {
            sharedAnswer(correct);
            return;
        }

        GameSession.Instance.PuzzlesUsed++;
        if (correct)
        {
            GameSession.Instance.AddProject(question.difficulty);
            messages.Raise("Correct! Project completed: +" + question.difficulty + " project point(s).");
            Puff.Burst(transform.position, new Color(0.4f, 1f, 0.5f), 12, 3.4f);
            FloatingText.Spawn(transform.position + Vector3.up * 0.6f, "+" + question.difficulty + (question.difficulty == 1 ? " project" : " projects"),
                               new Color(0.5f, 1f, 0.55f), 1.2f);
        }
        else
        {
            messages.Raise("Wrong answer. That puzzle is gone, find another one.");
            Puff.Burst(transform.position, new Color(1f, 0.4f, 0.4f), 8, 2.4f);
            FloatingText.Spawn(transform.position + Vector3.up * 0.6f, "Wrong", new Color(1f, 0.45f, 0.45f));
        }

        Destroy(gameObject);
    }
}
