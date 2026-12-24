using UnityEngine;
using UnityEngine.UI;

// Top of the city screen: time left, projects, connections and the salary that the player already got.
// It only listens to the GameSession events. The game never calls it.
public class RoundHud : MonoBehaviour
{
    private Text timerText;
    private Text statsText;
    private GameSession session;
    private int shownSeconds = -1;
    private float shownSalary = -1f;
    private float statsPunch;
    private float timerPunch;

    private void Awake()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Round HUD", 0);
        // A dark band behind the numbers, so they can be read over any part of the city.
        UIBuilder.CreatePanel(canvas.transform, new Color(0.04f, 0.05f, 0.1f, 0.62f), new Vector2(1340, 125), new Vector2(-120, 470), "Band");
        timerText = UIBuilder.CreateText(canvas.transform, "", 44, new Vector2(-120, 490), new Vector2(800, 60));
        statsText = UIBuilder.CreateText(canvas.transform, "", 30, new Vector2(-120, 438), new Vector2(1320, 50));
    }

    private void OnEnable()
    {
        session = GameSession.Instance;
        session.TimeChanged += ShowTime;
        session.ProjectsChanged += OnStatsChanged;
        session.ConnectionsChanged += OnStatsChanged;
        session.SalaryChanged += OnStatsChanged;
        session.PuzzlesLeftChanged += OnStatsChanged;

        ShowTime(session.TimeLeft);
        ShowStats();
    }

    private void OnDisable()
    {
        if (session == null)
        {
            return;
        }

        session.TimeChanged -= ShowTime;
        session.ProjectsChanged -= OnStatsChanged;
        session.ConnectionsChanged -= OnStatsChanged;
        session.SalaryChanged -= OnStatsChanged;
        session.PuzzlesLeftChanged -= OnStatsChanged;
    }

    public static string FormatTime(float secondsLeft)
    {
        int seconds = Mathf.CeilToInt(secondsLeft);
        return (seconds / 60) + ":" + (seconds % 60).ToString("00");
    }

    private void ShowTime(float timeLeft)
    {
        // The event arrives every frame, but the text only changes once a second.
        int seconds = Mathf.CeilToInt(timeLeft);
        if (seconds == shownSeconds)
        {
            return;
        }

        shownSeconds = seconds;
        timerText.text = "Time  " + FormatTime(seconds);

        // The last half minute: the clock turns red and pulses once a second.
        if (seconds <= 30)
        {
            timerPunch = seconds <= 10 ? 1f : 0.6f;
        }

        timerText.color = seconds <= 10 ? new Color(1f, 0.35f, 0.35f) : seconds <= 30 ? new Color(1f, 0.75f, 0.35f) : Color.white;
    }

    private void Update()
    {
        if (timerPunch > 0f)
        {
            timerPunch = Mathf.Max(0f, timerPunch - Time.unscaledDeltaTime * 2.5f);
            timerText.transform.localScale = Vector3.one * (1f + 0.25f * timerPunch);
        }

        if (statsPunch > 0f)
        {
            statsPunch = Mathf.Max(0f, statsPunch - Time.unscaledDeltaTime * 3f);
            statsText.transform.localScale = Vector3.one * (1f + 0.1f * statsPunch);
        }

        // The salary runs up to its new value instead of jumping.
        if (shownSalary >= 0f && !Mathf.Approximately(shownSalary, session.TotalSalary))
        {
            float step = Mathf.Max(2500f, Mathf.Abs(session.TotalSalary - shownSalary) * 3f) * Time.unscaledDeltaTime;
            shownSalary = Mathf.MoveTowards(shownSalary, session.TotalSalary, step);
            ShowStats();
        }
    }

    private void OnStatsChanged(int newValue)
    {
        statsPunch = 1f;
        ShowStats();
    }

    private void ShowStats()
    {
        if (shownSalary < 0f)
        {
            shownSalary = session.TotalSalary;
        }

        int shown = Mathf.RoundToInt(shownSalary);
        string salary = session.SalaryGoal > 0 ? shown + " / " + session.SalaryGoal : shown.ToString();
        string text = "Projects " + session.Projects + "     Connections " + session.Connections
                      + " (+" + session.ConnectionBonus + ")     Salary " + salary;
        if (session.PuzzlesLeft >= 0)
        {
            text += "     Puzzles left " + session.PuzzlesLeft;
        }

        statsText.text = text;
    }
}
