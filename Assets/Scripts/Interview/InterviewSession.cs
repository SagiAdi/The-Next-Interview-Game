using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The rules of the interview: asks the questions one by one, scores every answer,
// and decides at the end. Final score = average answer score + connections bonus.
// It knows nothing about the screen: the InterviewScreen listens to the events below.
public class InterviewSession : MonoBehaviour
{
    [SerializeField, Tooltip("Optional: URL of your own server that scores answers with AI. Empty = offline evaluator.")]
    private string aiEndpoint = "";

    [SerializeField] private int minAnswerLength = 10;

    [SerializeField, Tooltip("Seconds the final decision stays on screen before the next scene loads.")]
    private float decisionSeconds = 3f;

    private readonly List<int> scores = new List<int>();
    private readonly IInterviewEvaluator offlineEvaluator = new MockEvaluator();
    private IInterviewEvaluator evaluator;
    private JobOffer job;
    private InterviewQuestion[] questions = new InterviewQuestion[0];
    private int index;
    private bool waitingForScore;

    // Question number (from 1), number of questions, the question.
    public event System.Action<int, int, InterviewQuestion> QuestionAsked;
    public event System.Action<string> AnswerRejected;
    public event System.Action<int> AnswerScored;
    public event System.Action<InterviewResult> Finished;

    // The text of the question that waits for an answer. Empty before the first question and after the last one.
    public string CurrentQuestion => index < questions.Length ? questions[index].Text : "";

    private void Start()
    {
        job = GameSession.Instance.SelectedJob;
        if (job == null)
        {
            Scenes.Load(Scenes.City);
            return;
        }

        evaluator = string.IsNullOrEmpty(aiEndpoint) ? offlineEvaluator : new AiEvaluator(aiEndpoint);
        questions = GameSession.Instance.InterviewDeck.DrawInterview();
        AskCurrentQuestion();
    }

    // Called by the screen when the player submits an answer.
    public void SubmitAnswer(string answer)
    {
        if (job == null || waitingForScore || index >= questions.Length)
        {
            return;
        }

        answer = answer.Trim();
        if (answer.Length < minAnswerLength)
        {
            AnswerRejected?.Invoke("Write a full sentence or two so we can evaluate you.");
            return;
        }

        waitingForScore = true;
        string question = CurrentQuestion;
        evaluator.Score(this, question, answer, score =>
        {
            if (score >= 0)
            {
                OnScored(score);
            }
            else
            {
                // The AI server failed: fall back to the offline evaluator.
                offlineEvaluator.Score(this, question, answer, OnScored);
            }
        });
    }

    private void AskCurrentQuestion()
    {
        QuestionAsked?.Invoke(index + 1, questions.Length, questions[index]);
    }

    private void OnScored(int score)
    {
        waitingForScore = false;
        scores.Add(score);
        AnswerScored?.Invoke(score);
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

    // In a race the shared state gives the job, and it also decides who won. A job that was not won is free again.
    private void FinishInRace(GameSession session, InterviewResult result)
    {
        session.Race.FinishInterview(job, result.Hired);
        session.SelectedJob = null;
        if (result.Hired)
        {
            session.AddSalary(job);
        }

        session.PendingMessage = (result.Hired ? "Hired as " : "Rejected by ") + job.title + ". Score " + result.Final
                                 + ", needed " + result.Required + ".";
        Scenes.Load(Scenes.City);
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

        if (session.IsRace)
        {
            FinishInRace(session, result);
            yield break;
        }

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
