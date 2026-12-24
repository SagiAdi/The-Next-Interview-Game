using System;
using System.Collections.Generic;
using UnityEngine;

// The state of the current round: projects, connections, salary, time left and the chosen job.
// This is the only singleton in the game. The state has to survive scene changes
// (City -> Interview -> City or Win), so it lives on a DontDestroyOnLoad object.
public class GameSession : MonoBehaviour
{
    private const string SettingsResource = "GameSettings";
    private const float LiveRefreshSeconds = 60f;

    private static GameSession instance;

    private readonly List<ContactProfile> contactsMet = new List<ContactProfile>();
    private readonly List<JobOffer> hiredJobs = new List<JobOffer>();
    private readonly Dictionary<ContactProfile, Cell> contactSpots = new Dictionary<ContactProfile, Cell>();
    private readonly HashSet<JobOffer> interviewedJobs = new HashSet<JobOffer>();
    private bool timeUpRaised;
    private LiveConfigLoader liveConfigLoader;
    private LiveEvent pendingEvent = new LiveEvent();
    private readonly LiveEvent neutralEvent = new LiveEvent();
    private LiveEvent roundEvent;
    private float lastLiveRefresh = float.NegativeInfinity;
    private InterviewDeck interviewDeck;
    private float frozenUntil;

    public event Action<int> ProjectsChanged;
    public event Action<int> ConnectionsChanged;

    // Raised when the total salary of the jobs the player got changes.
    public event Action<int> SalaryChanged;
    public event Action<float> TimeChanged;
    public event Action TimeUp;

    // Raised when the number of puzzles that are left in the round changes (-1 = the level has no limit).
    public event Action<int> PuzzlesLeftChanged;

    // Raised when a new live config arrives. It is used by the menu to announce the event.
    public event Action<LiveEvent> LiveEventAvailable;

    // Created on first use, so every scene can be played directly from the editor.
    public static GameSession Instance
    {
        get
        {
            if (instance == null)
            {
                new GameObject("GameSession").AddComponent<GameSession>();
            }

            return instance;
        }
    }

    public GameSettings Settings { get; private set; }

    // How the player did in the round that is in progress. It is saved with the round when the round ends.
    public RoundStats Stats { get; } = new RoundStats();

    // The interview questions. The deck is kept between rounds, so the questions do not repeat when the player plays again.
    public InterviewDeck InterviewDeck => interviewDeck ??= new InterviewDeck(UnityEngine.Random.Range(1, int.MaxValue));

    // Who is playing: nobody yet, a guest, or a player with an account in the cloud.
    // The cloud services start only when the player uses the login, so the tests and the guests never touch the network.
    public PlayerAccount Account { get; set; } = new PlayerAccount(new UgsBackend());

    public int Projects { get; private set; }

    public float TimeLeft { get; private set; }

    public bool IsPaused { get; private set; }

    // Not null while the player is in a race against another player. In a race the clock is shared and never stops,
    // so everything that costs time in a normal round makes the player wait on the spot instead.
    public IRace Race { get; private set; }

    public bool IsRace => Race != null;

    // The player cannot move or use things: he waits for a penalty to pass, or for the start of the race.
    public bool IsFrozen => FrozenSeconds > 0f || (IsRace && !Race.IsRunning);

    public float FrozenSeconds => Mathf.Max(0f, frozenUntil - Time.time);

    // The menu opens the race window at once (the player chose "Race again").
    public bool OpenRaceLobby { get; set; }

    public JobOffer SelectedJob { get; set; }

    // The level that was chosen in the menu. The City scene builds its map from it.
    public LevelData SelectedLevel { get; set; }

    // True after the story was shown once, so "Play again" does not repeat it.
    public bool StorySeen { get; set; }

    public string ResultText { get; set; }

    // The title of the Game Over screen when the round ended before the time was up. Empty = "Time is up".
    public string ResultTitle { get; set; }

    // Puzzles that are in the puzzle room or still to come. -1 when the level has no limit.
    public int PuzzlesLeft { get; private set; } = -1;

    // How many puzzles of the round were answered (right or wrong). They are gone for good. A puzzle that was in the puzzle room
    // but not answered is not counted: it comes back when the City scene is built again, so an interview does not eat the supply.
    public int PuzzlesUsed { get; set; }

    public string PendingMessage { get; set; }

    // How many people the player has talked to (and said yes to) in this round.
    public int Connections => contactsMet.Count;

    // The total salary per month of all the jobs the player got in this round.
    public int TotalSalary { get; private set; }

    public IReadOnlyList<JobOffer> HiredJobs => hiredJobs;

    // The salary the player has to reach to win. 0 = the level asks for one job only.
    public int SalaryGoal => SelectedLevel != null ? SelectedLevel.salaryGoal : 0;

    // True when the player got a job and the jobs together pay the goal of the level.
    public bool GoalReached => hiredJobs.Count > 0 && TotalSalary >= SalaryGoal;

    // How much more salary is needed. At least 1 until the first job is won, so a level without a goal needs one job.
    public int SalaryStillNeeded => GoalReached ? 0 : Mathf.Max(1, SalaryGoal - TotalSalary);

    // The live event that was announced most recently. It starts to count at the next round.
    public LiveEvent PendingEvent => pendingEvent;

    // The live event of the round in progress, or null when there is none.
    public LiveEvent ActiveEvent => roundEvent == neutralEvent ? null : roundEvent;

    // The numbers of the round: GameSettings first, then the live event on top.
    // A level can have its own length. Without one, GameSettings decides.
    public float RoundSeconds
    {
        get
        {
            bool levelDecides = SelectedLevel != null && SelectedLevel.roundSeconds > 0f;
            return (levelDecides ? SelectedLevel.roundSeconds : Settings.roundSeconds) * RoundEvent.roundSecondsMultiplier;
        }
    }

    public float DistractionSpeedMultiplier => RoundEvent.distractionSpeedMultiplier;

    // What a conversation costs and gives in this round (a live event can change both).
    public float ContactSeconds(ContactProfile contact)
    {
        return contact.timeCostSeconds * RoundEvent.contactTimeMultiplier;
    }

    public int ContactBonus(ContactProfile contact)
    {
        return Mathf.Max(1, Mathf.RoundToInt(contact.interviewBonus * RoundEvent.contactBonusMultiplier));
    }

    // The points that every interview gets from the people the player has talked to. They last until the round ends.
    public int ConnectionBonus
    {
        get
        {
            int sum = 0;
            foreach (ContactProfile contact in contactsMet)
            {
                sum += ContactBonus(contact);
            }

            return sum;
        }
    }

    private LiveEvent RoundEvent => roundEvent;

    public int RequiredProjects(JobOffer job)
    {
        return Mathf.Max(1, job.requiredProjects + RoundEvent.requiredProjectsDelta);
    }

    public int RequiredScore(JobOffer job)
    {
        return Mathf.Clamp(job.requiredScore + RoundEvent.requiredScoreDelta, 0, 100);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        roundEvent = neutralEvent;
        DontDestroyOnLoad(gameObject);

        Settings = Resources.Load<GameSettings>(SettingsResource);
        if (Settings == null)
        {
            Settings = ScriptableObject.CreateInstance<GameSettings>();
        }

        liveConfigLoader = gameObject.AddComponent<LiveConfigLoader>();
        liveConfigLoader.Loaded += OnLiveConfigLoaded;

        StartRound();
    }

    private void OnDestroy()
    {
        if (liveConfigLoader != null)
        {
            liveConfigLoader.Loaded -= OnLiveConfigLoaded;
        }
    }

    private void OnLiveConfigLoaded(LiveConfig config)
    {
        pendingEvent = config.liveEvent ?? new LiveEvent();
        LiveEventAvailable?.Invoke(pendingEvent);
    }

    public void StartRound()
    {
        // The event is fixed for the whole round, so a config that arrives later cannot change the rules in the middle.
        // A disabled or expired event is replaced by the neutral one, which changes nothing.
        // A race has no event, so the rules are the same for both players.
        roundEvent = !IsRace && pendingEvent.IsActive(DateTime.UtcNow) ? pendingEvent : neutralEvent;
        if (Time.realtimeSinceStartup - lastLiveRefresh > LiveRefreshSeconds)
        {
            lastLiveRefresh = Time.realtimeSinceStartup;
            liveConfigLoader.Refresh();
        }

        Projects = 0;
        TimeLeft = RoundSeconds;
        IsPaused = false;
        frozenUntil = 0f;
        SelectedJob = null;
        ResultText = "";
        ResultTitle = "";
        PendingMessage = "";
        PuzzlesUsed = 0;
        Stats.Reset();
        SetPuzzlesLeft(-1);
        timeUpRaised = false;
        interviewedJobs.Clear();
        contactsMet.Clear();
        contactSpots.Clear();
        hiredJobs.Clear();
        TotalSalary = 0;

        ProjectsChanged?.Invoke(Projects);
        ConnectionsChanged?.Invoke(Connections);
        SalaryChanged?.Invoke(TotalSalary);
        TimeChanged?.Invoke(TimeLeft);
    }

    public void StartRace(IRace race, LevelData level)
    {
        Race = race;
        SelectedLevel = level;
        StartRound();
    }

    public void LeaveRace()
    {
        IRace race = Race;
        Race = null;
        race?.Leave();
    }

    // The player has to wait on the spot. Two penalties are added up.
    public void Freeze(float seconds)
    {
        frozenUntil = Mathf.Max(Time.time, frozenUntil) + seconds;
    }

    // The clock of a race comes from the network.
    public void ShowRaceTime(float secondsLeft)
    {
        TimeLeft = secondsLeft;
        TimeChanged?.Invoke(TimeLeft);
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
    }

    // Takes time off the round clock. Used by the round timer and by time penalties.
    public void SpendTime(float seconds)
    {
        if (IsPaused)
        {
            return;
        }

        TakeTime(seconds);
    }

    // The same, but also while a panel has paused the game (a conversation is paid for inside its panel).
    private void TakeTime(float seconds)
    {
        if (IsRace)
        {
            Freeze(seconds);
            return;
        }

        if (timeUpRaised)
        {
            return;
        }

        TimeLeft = Mathf.Max(0f, TimeLeft - seconds);
        TimeChanged?.Invoke(TimeLeft);

        if (TimeLeft <= 0f)
        {
            timeUpRaised = true;
            TimeUp?.Invoke();
        }
    }

    public void SetPuzzlesLeft(int left)
    {
        if (left == PuzzlesLeft)
        {
            return;
        }

        PuzzlesLeft = left;
        PuzzlesLeftChanged?.Invoke(left);
    }

    public void AddProject(int points)
    {
        Projects += points;
        ProjectsChanged?.Invoke(Projects);
    }

    // The player said yes to a conversation: it costs its seconds, and its bonus counts in every later interview.
    // Returns false when the player already talked to this person.
    public bool AddContact(ContactProfile contact)
    {
        if (contactsMet.Contains(contact))
        {
            return false;
        }

        contactsMet.Add(contact);
        ConnectionsChanged?.Invoke(Connections);
        TakeTime(ContactSeconds(contact));
        return true;
    }

    public bool HasMet(ContactProfile contact)
    {
        return contactsMet.Contains(contact);
    }

    // Every contact keeps its square for the whole round, also when the City scene is built again after an interview.
    public bool TryGetContactSpot(ContactProfile contact, out Cell spot)
    {
        return contactSpots.TryGetValue(contact, out spot);
    }

    public void SetContactSpot(ContactProfile contact, Cell spot)
    {
        contactSpots[contact] = spot;
    }

    // Uses up the projects of a job and starts its interview. False (and nothing changes) when the projects are not enough.
    public bool TryBeginInterview(JobOffer job)
    {
        int required = RequiredProjects(job);
        if (Projects < required)
        {
            return false;
        }

        Projects -= required;
        ProjectsChanged?.Invoke(Projects);
        SelectedJob = job;
        return true;
    }

    // The player got this job: its salary counts for the goal.
    public void AddSalary(JobOffer job)
    {
        hiredJobs.Add(job);
        TotalSalary += job.salary;
        SalaryChanged?.Invoke(TotalSalary);
    }

    public bool HasInterviewed(JobOffer job)
    {
        return interviewedJobs.Contains(job);
    }

    // The jobs of the chosen level that the player did not interview for yet.
    public List<JobOffer> JobsLeft()
    {
        var left = new List<JobOffer>();
        if (SelectedLevel == null)
        {
            return left;
        }

        foreach (JobOffer job in SelectedLevel.jobs)
        {
            if (job != null && !interviewedJobs.Contains(job))
            {
                left.Add(job);
            }
        }

        return left;
    }

    // True when the job board of the chosen level still has a job that the player did not interview for.
    public bool HasJobLeft()
    {
        return JobsLeft().Count > 0;
    }

    // False when even all the jobs that are left would not pay the rest of the goal: the round cannot be won any more.
    public bool GoalIsStillPossible()
    {
        return SalaryPlan.CanEverReach(JobsLeft(), SalaryStillNeeded);
    }

    // True when the projects the player has right now are enough for jobs that reach the goal.
    // Without any more puzzles this decides if the round can still be won.
    public bool CanReachGoalWithProjects()
    {
        return SalaryPlan.CanReach(JobsLeft(), RequiredProjects, Projects, SalaryStillNeeded);
    }

    public void MarkInterviewed(JobOffer job)
    {
        interviewedJobs.Add(job);
    }
}
