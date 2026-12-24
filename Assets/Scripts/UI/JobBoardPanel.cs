using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// The job board: a list of jobs with their salary and what they ask for. It opens when the job board channel is raised.
// Every interview uses up the projects that the job needs, so the player chooses: one big job or several small ones.
// The round is won when the salaries of the jobs he gets reach the goal of the level.
public class JobBoardPanel : MonoBehaviour
{
    private const float RowHeight = 100f;
    private const float RowSpacing = 114f;

    private static readonly Color AffordableColor = new Color(0.2f, 0.45f, 0.9f);
    private static readonly Color TooExpensiveColor = new Color(0.3f, 0.32f, 0.4f);

    [SerializeField] private JobBoardChannel jobBoardOpened;

    private GameObject root;
    private RectTransform list;
    private Text statusText;
    private Text feedbackText;
    private JobOffer[] shownJobs;
    private string shownStatus = "";

    // True while the job board is on the screen.
    public bool IsOpen => root != null && root.activeSelf;

    private void Awake()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Job Board Panel", 10);
        Transform panel = UIBuilder.CreatePanel(
            canvas.transform, new Color(0f, 0f, 0f, 0.98f), new Vector2(1250, 960), Vector2.zero, "JobBoard");
        root = canvas.gameObject;
        PanelPop.Add(panel.gameObject);

        UIBuilder.CreateText(panel, "JOB BOARD", 56, new Vector2(0, 415), new Vector2(900, 90));
        statusText = UIBuilder.CreateText(panel, "", 34, new Vector2(0, 335), new Vector2(1150, 80));
        statusText.color = new Color(1f, 0.85f, 0.3f);
        list = UIBuilder.CreatePanel(panel, new Color(1f, 1f, 1f, 0f), new Vector2(1150, 600), new Vector2(0, 10), "List");
        feedbackText = UIBuilder.CreateText(panel, "", 30, new Vector2(0, -322), new Vector2(1150, 100));
        UIBuilder.CreateButton(panel, "Leave", new Vector2(0, -415), new Vector2(260, 80), Close);
        root.SetActive(false);
    }

    private void OnEnable()
    {
        jobBoardOpened.Raised += Open;
    }

    private void OnDisable()
    {
        jobBoardOpened.Raised -= Open;
    }

    private void Open(JobOffer[] jobs)
    {
        ShowJobs(jobs);
        feedbackText.text = "An interview uses up the projects of the job, also if you are turned down.\n"
                            + "After an interview you start again from the starting point of the city.";
        GameSession.Instance.SetPaused(true);
        root.SetActive(true);
    }

    // In a race the rival can take a job, or be turned down, while this board is open.
    private void Update()
    {
        if (IsOpen && GameSession.Instance.IsRace && StatusOfAll(shownJobs) != shownStatus)
        {
            ShowJobs(shownJobs);
        }
    }

    private static string StatusOfAll(JobOffer[] jobs)
    {
        IRace race = GameSession.Instance.Race;
        return race == null ? "" : string.Join(",", jobs.Where(job => job != null).Select(job => race.StatusOf(job)));
    }

    private void ShowJobs(JobOffer[] jobs)
    {
        shownJobs = jobs;
        shownStatus = StatusOfAll(jobs);
        for (int i = list.childCount - 1; i >= 0; i--)
        {
            Destroy(list.GetChild(i).gameObject);
        }

        GameSession session = GameSession.Instance;
        float y = 232f;
        foreach (JobOffer job in jobs)
        {
            RaceJobStatus status = job != null && session.IsRace ? session.Race.StatusOf(job) : RaceJobStatus.Free;
            if (job == null || session.HasInterviewed(job) || status == RaceJobStatus.Mine)
            {
                continue;
            }

            JobOffer chosen = job;
            bool affordable = session.Projects >= session.RequiredProjects(job) && status == RaceJobStatus.Free;
            string label = job.title + "   |   " + job.salary + " / month   |   uses " + session.RequiredProjects(job)
                           + " projects   |   score " + session.RequiredScore(job) + "+";
            if (status != RaceJobStatus.Free)
            {
                label = job.title + "   |   " + (status == RaceJobStatus.RivalWasHired ? "taken by your rival" : "your rival is in the interview now");
            }

            Button row = UIBuilder.CreateButton(list, label, new Vector2(0, y), new Vector2(1150, RowHeight), () => Apply(chosen));
            row.GetComponent<Image>().color = affordable ? AffordableColor : TooExpensiveColor;
            row.GetComponentInChildren<Text>().fontSize = 31;
            y -= RowSpacing;
        }

        string goal = session.SalaryGoal > 0 ? "   |   Goal " + session.SalaryGoal : "";
        statusText.text = "Salary so far " + session.TotalSalary + goal + "\nProjects " + session.Projects
                          + "   |   Interview bonus +" + session.ConnectionBonus;
    }

    // The click handler of a job button.
    public void Apply(JobOffer job)
    {
        GameSession session = GameSession.Instance;
        int required = session.RequiredProjects(job);
        if (session.IsRace && session.Projects >= required)
        {
            AskForSharedJob(session, job);
            return;
        }

        if (!session.TryBeginInterview(job))
        {
            feedbackText.text = "Not yet for " + job.title + ": you have " + session.Projects + " of "
                                + required + " project points.";
            return;
        }

        Scenes.Load(Scenes.Interview);
    }

    // In a race both players want the same jobs, so the shared state has to agree before the interview starts.
    private void AskForSharedJob(GameSession session, JobOffer job)
    {
        feedbackText.text = "Asking for an interview...";
        session.Race.RequestJob(job, granted =>
        {
            if (this == null)
            {
                return;
            }

            if (granted && session.TryBeginInterview(job))
            {
                Scenes.Load(Scenes.Interview);
                return;
            }

            feedbackText.text = "Your rival was faster: " + job.title + " is not free now.";
        });
    }

    // The click handler of the Leave button.
    public void Close()
    {
        GameSession.Instance.SetPaused(false);
        root.SetActive(false);
    }
}
