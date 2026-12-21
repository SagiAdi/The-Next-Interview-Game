using System;
using UnityEngine;
using UnityEngine.UI;

// Pop-up with a multiple-choice programming question. It opens when a puzzle is requested on the channel.
// The player has one try: after the first answer the panel shows if it was right and offers only "Continue".
public class PuzzlePanel : MonoBehaviour
{
    private const int OptionCount = 4;
    private static readonly Color ButtonColor = new Color(0.2f, 0.45f, 0.9f);
    private static readonly Color RightColor = new Color(0.15f, 0.65f, 0.3f);
    private static readonly Color WrongColor = new Color(0.8f, 0.2f, 0.2f);

    [SerializeField] private PuzzleRequestChannel puzzleRequests;

    private readonly Text[] optionLabels = new Text[OptionCount];
    private readonly Button[] optionButtons = new Button[OptionCount];
    private GameObject root;
    private Text titleText;
    private Text promptText;
    private Text codeText;
    private GameObject codeBox;
    private Text feedbackText;
    private Text closeLabel;
    private PuzzleRequest current;
    private bool answered;

    // Raised once per puzzle, when the player picks an answer: the question and whether the answer was right.
    public event Action<PuzzleQuestion, bool> PuzzleAnswered;

    // True while the panel is on the screen.
    public bool IsOpen => root != null && root.activeSelf;

    // True after the player picked an answer, until the panel is closed.
    public bool IsAnswered => IsOpen && answered;

    // The question on the screen (the options are in the order they are shown), or null when the panel is closed.
    public PuzzleQuestion? Current => IsOpen && current != null ? current.Question : (PuzzleQuestion?)null;

    private void Awake()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Puzzle Panel", 10);
        Transform panel = UIBuilder.CreatePanel(
            canvas.transform, new Color(0f, 0f, 0f, 0.98f), new Vector2(1400, 860), Vector2.zero, "Puzzle");
        root = canvas.gameObject;
        PanelPop.Add(panel.gameObject);

        titleText = UIBuilder.CreateText(panel, "", 38, new Vector2(0, 375), new Vector2(1300, 60));
        promptText = UIBuilder.CreateText(panel, "", 42, new Vector2(0, 295), new Vector2(1300, 70));

        codeBox = UIBuilder.CreatePanel(panel, new Color(0.12f, 0.14f, 0.2f, 1f), new Vector2(1250, 260), new Vector2(0, 130), "Code").gameObject;
        codeText = UIBuilder.CreateText(codeBox.transform, "", 36, Vector2.zero, new Vector2(1200, 240), TextAnchor.MiddleLeft);

        for (int i = 0; i < OptionCount; i++)
        {
            int choice = i;
            var pos = new Vector2(i % 2 == 0 ? -320f : 320f, i < 2 ? -105f : -215f);
            Button button = UIBuilder.CreateButton(panel, "", pos, new Vector2(600, 95), () => Choose(choice));
            optionButtons[i] = button;
            optionLabels[i] = button.GetComponentInChildren<Text>();
            optionLabels[i].fontSize = 32;
        }

        feedbackText = UIBuilder.CreateText(panel, "", 34, new Vector2(0, -305), new Vector2(1300, 60));
        Button close = UIBuilder.CreateButton(panel, "Leave it for now", new Vector2(0, -380), new Vector2(420, 80), Close);
        closeLabel = close.GetComponentInChildren<Text>();
        root.SetActive(false);
    }

    private void OnEnable()
    {
        puzzleRequests.Raised += Open;
    }

    private void OnDisable()
    {
        puzzleRequests.Raised -= Open;
    }

    private void Open(PuzzleRequest request)
    {
        current = request;
        answered = false;
        PuzzleQuestion puzzle = request.Question;

        titleText.text = puzzle.language + " puzzle (worth " + puzzle.difficulty + " point" + (puzzle.difficulty == 1 ? "" : "s")
                         + ")   -   you get ONE try";
        promptText.text = puzzle.prompt;
        codeBox.SetActive(!string.IsNullOrEmpty(puzzle.code));
        codeText.text = puzzle.code;

        for (int i = 0; i < OptionCount; i++)
        {
            optionLabels[i].text = puzzle.options[i];
            optionButtons[i].targetGraphic.color = ButtonColor;
        }

        feedbackText.text = "Pick an answer. You can leave and come back, but a wrong answer is final.";
        closeLabel.text = "Leave it for now";

        GameSession.Instance.SetPaused(true);
        root.SetActive(true);
    }

    // The click handler of the four answer buttons. Only the first answer counts.
    public void Choose(int choice)
    {
        if (!IsOpen || answered || current == null)
        {
            return;
        }

        answered = true;
        PuzzleQuestion puzzle = current.Question;
        bool correct = choice == puzzle.correctIndex;

        // The buttons stay clickable but ignore clicks (see the guard above), so their colours stay bright.
        optionButtons[puzzle.correctIndex].targetGraphic.color = RightColor;
        if (!correct)
        {
            optionButtons[choice].targetGraphic.color = WrongColor;
        }

        feedbackText.text = correct
            ? "Correct!"
            : "Wrong. The right answer was: " + puzzle.CorrectAnswer;
        closeLabel.text = "Continue";

        GameSession.Instance.Stats.RecordAnswer(correct);
        PuzzleAnswered?.Invoke(puzzle, correct);
        current.Answered?.Invoke(correct);
    }

    // The click handler of the bottom button: "Leave it for now" before an answer, "Continue" after it.
    public void Close()
    {
        current = null;
        GameSession.Instance.SetPaused(false);
        root.SetActive(false);
    }
}
