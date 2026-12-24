using UnityEngine;
using UnityEngine.UI;

// The interview screen: shows the question, takes the answer, and shows the scores.
// It listens to the InterviewSession events and sends it the answers.
public class InterviewScreen : MonoBehaviour
{
    [SerializeField] private InterviewSession interview;

    private Text questionText;
    private Text feedbackText;
    private Text tipText;
    private Text raceText;
    private InputField answerField;
    private Button submitButton;

    private void Awake()
    {
        if (interview == null)
        {
            interview = FindAnyObjectByType<InterviewSession>();
        }

        Canvas canvas = UIBuilder.CreateCanvas("Interview Screen", 0);
        Transform t = canvas.transform;
        UIBuilder.CreatePanel(t, new Color(0.08f, 0.1f, 0.16f), new Vector2(4000, 4000), Vector2.zero, "Background");

        JobOffer job = GameSession.Instance.SelectedJob;
        string header = job == null
            ? ""
            : "Interview for " + job.title + "   (salary " + job.salary + "/month, needs " + GameSession.Instance.RequiredScore(job) + "+)";
        UIBuilder.CreateText(t, header, 40, new Vector2(0, 440), new Vector2(1700, 80));

        questionText = UIBuilder.CreateText(t, "", 40, new Vector2(0, 240), new Vector2(1600, 200));
        answerField = UIBuilder.CreateInputField(t, new Vector2(0, -60), new Vector2(1500, 300));
        submitButton = UIBuilder.CreateButton(t, "Submit answer", new Vector2(0, -280), new Vector2(380, 110), Submit);
        feedbackText = UIBuilder.CreateText(t, "", 36, new Vector2(0, -400), new Vector2(1500, 80));
        tipText = UIBuilder.CreateText(t, "", 28, new Vector2(0, -485), new Vector2(1700, 90));
        tipText.color = new Color(0.65f, 0.7f, 0.8f);
        raceText = UIBuilder.CreateText(t, "", 30, new Vector2(0, 505), new Vector2(1700, 50));
        raceText.color = new Color(1f, 0.85f, 0.35f);
    }

    private void OnEnable()
    {
        interview.QuestionAsked += ShowQuestion;
        interview.AnswerRejected += ShowRejection;
        interview.AnswerScored += ShowScore;
        interview.Finished += ShowResult;
    }

    private void OnDisable()
    {
        interview.QuestionAsked -= ShowQuestion;
        interview.AnswerRejected -= ShowRejection;
        interview.AnswerScored -= ShowScore;
        interview.Finished -= ShowResult;
    }

    // The clock of a race also runs during an interview, so the player has to see it.
    private void Update()
    {
        if (GameSession.Instance.IsRace)
        {
            raceText.text = GameSession.Instance.Race.StatusLine;
        }
    }

    private void Submit()
    {
        submitButton.interactable = false;
        feedbackText.color = Color.white;
        TextReveal.Of(feedbackText).Type("Evaluating...", 20f);
        interview.SubmitAnswer(answerField.text);
    }

    private void ShowQuestion(int number, int total, InterviewQuestion question)
    {
        TextReveal.Of(questionText).Type("Question " + number + " of " + total + "\n\n" + question.Text, 140f);
        tipText.text = "Tip: " + question.Tip + "\nWrite full sentences, use the words of the question, and add details of your own.";
        answerField.text = "";
        submitButton.interactable = true;
    }

    private void ShowRejection(string reason)
    {
        feedbackText.color = new Color(1f, 0.85f, 0.35f);
        TextReveal.Of(feedbackText).Show(reason);
        submitButton.interactable = true;
    }

    private void ShowScore(int score)
    {
        feedbackText.color = score >= 70 ? new Color(0.55f, 1f, 0.6f) : score >= 50 ? new Color(1f, 0.85f, 0.35f) : new Color(1f, 0.5f, 0.5f);
        TextReveal.Of(feedbackText).Count(0, score, 0.7f, value => "Answer score: " + value + " / 100");
    }

    private void ShowResult(InterviewResult result)
    {
        TextReveal.Of(questionText).Show("Interview complete. Making the decision...");
        tipText.text = "";
        answerField.text = "";
        submitButton.interactable = false;
        feedbackText.color = result.Final >= result.Required ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.55f, 0.5f);
        TextReveal.Of(feedbackText).Count(result.Average, result.Final, 0.9f, value =>
            "Average " + result.Average + " + connections bonus " + result.Bonus + " = final score " + value + " (needed " + result.Required + ")");
    }
}
