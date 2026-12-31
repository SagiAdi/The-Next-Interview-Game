using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The rules of the interview: asks the questions one by one, reviews every answer (a score and a short feedback),
// and decides at the end. Final score = average answer score + connections bonus.
// After every review it waits for Continue, so the player has time to read the feedback.
// It knows nothing about the screen: the InterviewScreen listens to the events below.
public class InterviewSession : MonoBehaviour
{
    [SerializeField] private int minAnswerLength = 10;

    [SerializeField, Tooltip("Seconds the final decision stays on screen before the next scene loads.")]
    private float decisionSeconds = 3f;

    private readonly List<int> scores = new List<int>();
    private readonly IInterviewEvaluator offlineEvaluator = new MockEvaluator();
    private IInterviewEvaluator evaluator;
    private JobOffer job;
    private InterviewQuestion[] questions = new InterviewQuestion[0];
    private int index;
    private bool waitingForReview;

    // Question number (from 1), number of questions, the question.
    public event System.Action<int, int, InterviewQuestion> QuestionAsked;
    public event System.Action<string> AnswerRejected;
    public event System.Action<AnswerReview> AnswerReviewed;
    public event System.Action<InterviewResult> Finished;

    // The text of the question that waits for an answer. Empty before the first question and after the last one.
    public string CurrentQuestion => index < questions.Length ? questions[index].Text : "";

    // True while the player reads the feedback of an answer. Continue goes on from here.
    public bool ShowsReview { get; private set; }

    public bool IsLastQuestion => index == questions.Length - 1;

    // True when an AI model reviews the answers, false when only the offline evaluator is used.
    public bool UsesAi => evaluator is AiEvaluator;

    private void Awake()
    {
        // The screen asks UsesAi when the first question appears, so the evaluator is chosen before Start.
        AiSettings ai = AiSettings.Load();
        evaluator = ai != null && ai.HasKey ? new AiEvaluator(ai) : offlineEvaluator;
    }

    private void Start()
    {
        job = GameSession.Instance.SelectedJob;
        if (job == null)
        {
            Scenes.Load(Scenes.City);
            return;
        }

        questions = GameSession.Instance.InterviewDeck.DrawInterview();
        AskCurrentQuestion();
    }

    // Called by the screen when the player submits an answer.
    public void SubmitAnswer(string answer)
    {
        if (job == null || waitingForReview || ShowsReview || index >= questions.Length)
        {
            return;
        }

        answer = answer.Trim();
        if (answer.Length < minAnswerLength)
        {
            AnswerRejected?.Invoke("Write a full sentence or two so we can evaluate you.");
            return;
        }

        waitingForReview = true;
        string question = CurrentQuestion;
        evaluator.Review(this, question, answer, review =>
        {
            if (review.IsFailed)
            {
                // The AI did not answer: fall back to the offline evaluator, so the interview always goes on.
                offlineEvaluator.Review(this, question, answer, OnReviewed);
            }
            else
            {
                OnReviewed(review);
            }
        });
    }

    // Called by the screen when the player has read the feedback: the next question, or the decision after the last one.
    public void Continue()
    {
        if (!ShowsReview)
        {
            return;
        }

        ShowsReview = false;
        index++;
        if (index < questions.Length)
        {
            AskCurrentQuestion();
        }
        else
        {
            StartCoroutine(Decide());
        }
    }

    private void AskCurrentQuestion()
    {
        QuestionAsked?.Invoke(index + 1, questions.Length, questions[index]);
    }

    private void OnReviewed(AnswerReview review)
    {
        waitingForReview = false;
        ShowsReview = true;
        scores.Add(review.Score);
        AnswerReviewed?.Invoke(review);
    }

    private IEnumerator Decide()
    {
        GameSession session = GameSession.Instance;

        int sum = 0;
        foreach (int score in scores)
        {
            sum += score;
        }

        var result = new InterviewResult();
        result.Average = sum / scores.Count;
        result.Bonus = session.ConnectionBonus;
        result.Final = Mathf.Min(100, result.Average + result.Bonus);
        result.Required = session.RequiredScore(job);
        result.Hired = result.Final >= result.Required;
        Finished?.Invoke(result);

        yield return new WaitForSeconds(decisionSeconds);

        session.MarkInterviewed(job);
        session.SelectedJob = null;
        string report = job.title + ": score " + result.Final + ", needed " + result.Required + ".";
        if (result.Hired)
        {
            session.AddSalary(job);
        }

        if (session.GoalReached)
        {
            session.ResultText = "Hired as " + job.title + "! You reached your goal: " + session.TotalSalary + " per month from "
                                 + session.HiredJobs.Count + " job(s). " + report;
            Scenes.Load(Scenes.Win);
        }
        else if (session.GoalIsStillPossible())
        {
            string progress = result.Hired
                ? "Hired as " + job.title + "! Salary so far " + session.TotalSalary + " of " + session.SalaryGoal + "."
                : "Rejected by " + job.title + ". " + report;
            session.PendingMessage = progress + " Keep building!";
            Scenes.Load(Scenes.City);
        }
        else
        {
            // The jobs that are left cannot pay the rest of the goal, so waiting for the clock would be pointless.
            session.ResultTitle = "No more jobs";
            session.ResultText = (result.Hired ? "Hired as " + job.title + ". " : "Rejected by " + job.title + ". " + report + " ")
                                 + "Your salary is " + session.TotalSalary + " of the " + session.SalaryGoal
                                 + " you needed, and the jobs that are left cannot make up the rest.";
            Scenes.Load(Scenes.GameOver);
        }
    }
}
