using UnityEngine;
using UnityEngine.UI;

// The interview screen: shows the question, takes the answer, and shows the score and the feedback.
// It listens to the InterviewSession events and sends it the answers.
public class InterviewScreen : MonoBehaviour
{
    private const int MaxAnswerLength = 700;

    private static readonly Color TipColor = new Color(0.65f, 0.7f, 0.8f);

    [SerializeField] private InterviewSession interview;

    private Text questionText;
    private Text scoreText;
    private Text noteText; // the tip while the player writes, and the feedback after it
    private InputField answerField;
    private Button submitButton;
    private Text buttonLabel;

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
        answerField.characterLimit = MaxAnswerLength;
        ColorBlock colors = answerField.colors;
        colors.disabledColor = new Color(0.82f, 0.85f, 0.9f); // still easy to read while the feedback is shown
        answerField.colors = colors;
        answerField.gameObject.AddComponent<HebrewInput>();
        submitButton = UIBuilder.CreateButton(t, "", new Vector2(0, -280), new Vector2(380, 110), OnButton);
        buttonLabel = submitButton.GetComponentInChildren<Text>();
        scoreText = UIBuilder.CreateText(t, "", 36, new Vector2(0, -375), new Vector2(1500, 60));
        noteText = UIBuilder.CreateText(t, "", 28, new Vector2(0, -465), new Vector2(1700, 110));
    }

    private void OnEnable()
    {
        interview.QuestionAsked += ShowQuestion;
        interview.AnswerRejected += ShowRejection;
        interview.AnswerReviewed += ShowReview;
        interview.Finished += ShowResult;
    }

    private void OnDisable()
    {
        interview.QuestionAsked -= ShowQuestion;
        interview.AnswerRejected -= ShowRejection;
        interview.AnswerReviewed -= ShowReview;
        interview.Finished -= ShowResult;
    }

    // The same button sends the answer, and then goes on after the feedback.
    private void OnButton()
    {
        if (interview.ShowsReview)
        {
            interview.Continue();
            return;
        }

        submitButton.interactable = false;
        answerField.interactable = false;
        scoreText.color = Color.white;
        TextReveal.Of(scoreText).Type(interview.UsesAi ? "The interviewer reads your answer..." : "Evaluating...", 20f);
        interview.SubmitAnswer(answerField.text);
    }

    private void ShowQuestion(int number, int total, InterviewQuestion question)
    {
        TextReveal.Of(questionText).Type("Question " + number + " of " + total + "\n\n" + question.Text, 140f);
        TextReveal.Of(scoreText).Show("");
        noteText.fontSize = 28;
        noteText.color = TipColor;
        noteText.text = "Tip: " + question.Tip + "\n" + (interview.UsesAi
            ? "An AI interviewer reads your answer. Write in Hebrew or in English, without personal details."
            : "Write full sentences, use the words of the question, and add details of your own.");
        answerField.text = "";
        AllowAnswer();
    }

    private void ShowRejection(string reason)
    {
        scoreText.color = new Color(1f, 0.85f, 0.35f);
        TextReveal.Of(scoreText).Show(reason);
        AllowAnswer();
    }

    private void AllowAnswer()
    {
        buttonLabel.text = "Submit answer";
        submitButton.interactable = true;
        answerField.interactable = true;
    }

    // The answer stays on the screen, so the player can compare it with the feedback.
    private void ShowReview(AnswerReview review)
    {
        int score = review.Score;
        string title = review.FromAi ? "AI interviewer: " : "Answer score: ";
        scoreText.color = score >= 70 ? new Color(0.55f, 1f, 0.6f) : score >= 50 ? new Color(1f, 0.85f, 0.35f) : new Color(1f, 0.5f, 0.5f);
        TextReveal.Of(scoreText).Count(0, score, 0.7f, value => title + value + " / 100");

        noteText.fontSize = 34;
        noteText.color = Color.white;
        noteText.text = HebrewText.Layout(review.Feedback, noteText);
        buttonLabel.text = interview.IsLastQuestion ? "See the decision" : "Next question";
        submitButton.interactable = true;
    }

    private void ShowResult(InterviewResult result)
    {
        TextReveal.Of(questionText).Show("Interview complete. Making the decision...");
        noteText.text = "";
        answerField.text = "";
        submitButton.interactable = false;
        scoreText.color = result.Final >= result.Required ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.55f, 0.5f);
        TextReveal.Of(scoreText).Count(result.Average, result.Final, 0.9f, value =>
            "Average " + result.Average + " + connections bonus " + result.Bonus + " = final score " + value + " (needed " + result.Required + ")");
    }
}
