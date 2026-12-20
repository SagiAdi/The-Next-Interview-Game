using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Listens to the game and fills a GameResult. It only subscribes to events of the game: the game never knows it is here.
public class RunRecorder : IDisposable
{
    private readonly GameResult result;
    private readonly GameSession session;
    private int lastConnections;
    private int lastProjects;
    private PlayerFocus focus;
    private PuzzlePanel puzzles;
    private InterviewSession interview;

    public RunRecorder(GameResult result)
    {
        this.result = result;
        session = GameSession.Instance;
        session.ProjectsChanged += OnProjectsChanged;
        session.ConnectionsChanged += OnConnectionsChanged;
        session.SalaryChanged += OnSalaryChanged;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void Dispose()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Unhook();
        if (session != null)
        {
            session.ProjectsChanged -= OnProjectsChanged;
            session.ConnectionsChanged -= OnConnectionsChanged;
            session.SalaryChanged -= OnSalaryChanged;
            result.RoundSecondsUsed = session.RoundSeconds - session.TimeLeft;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Unhook();
        focus = UnityEngine.Object.FindAnyObjectByType<PlayerFocus>();
        puzzles = UnityEngine.Object.FindAnyObjectByType<PuzzlePanel>();
        interview = UnityEngine.Object.FindAnyObjectByType<InterviewSession>();

        if (focus != null) focus.Distracted += OnDistracted;
        if (puzzles != null) puzzles.PuzzleAnswered += OnPuzzleAnswered;
        if (interview != null) interview.Finished += OnInterviewFinished;
    }

    private void Unhook()
    {
        if (focus != null) focus.Distracted -= OnDistracted;
        if (puzzles != null) puzzles.PuzzleAnswered -= OnPuzzleAnswered;
        if (interview != null) interview.Finished -= OnInterviewFinished;
        focus = null;
        puzzles = null;
        interview = null;
    }

    private void OnProjectsChanged(int projects)
    {
        // Points that were added by a puzzle count as earned. A drop is an interview that used them up.
        if (projects > lastProjects)
        {
            result.PointsEarned += projects - lastProjects;
        }

        lastProjects = projects;
        result.ProjectPoints = projects;
    }

    private void OnSalaryChanged(int salary)
    {
        result.SalaryTotal = salary;
        result.JobsGot = session.HiredJobs.Count;
    }

    private void OnConnectionsChanged(int connections)
    {
        if (connections > lastConnections)
        {
            result.Contacts += connections - lastConnections;
        }

        lastConnections = connections;
    }

    private void OnDistracted(float seconds)
    {
        result.DistractionHits++;
        result.SecondsLostToDistractions += seconds;
    }

    private void OnPuzzleAnswered(PuzzleQuestion question, bool correct)
    {
        if (correct) result.PuzzlesRight++;
        else result.PuzzlesWrong++;
    }

    private void OnInterviewFinished(InterviewResult interviewResult)
    {
        result.Interviews++;
        result.FinalScore = interviewResult.Final;
        result.RequiredScore = interviewResult.Required;
    }
}
