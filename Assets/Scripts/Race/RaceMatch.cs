using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

// The connection of this player to a race: it enters a room, spawns the network objects, and follows the shared state.
// Every player loads the scenes alone (one can be in the city while the other is in an interview), so this object and
// the network objects survive scene changes.
public class RaceMatch : MonoBehaviour, INetworkRunnerCallbacks, IRace
{
    private const string RoomPrefix = "race-";

    private NetworkRunner runner;
    private RaceState state;
    private RacePuzzles puzzles;
    private Action<bool> jobAnswered;
    private bool stateSpawned;
    private bool started;
    private bool enteredCity;
    private bool ended;
    private bool leaving;

    public RaceSettings Settings { get; private set; }

    public RacePlayer Me { get; private set; }

    public RacePlayer Rival { get; private set; }

    public RaceState State => state;

    public string LocalName { get; private set; }

    public bool IsFull => Me != null && Rival != null;

    public bool InCity { get; private set; }

    public bool IsRunning => state != null && !ended && state.Phase == RacePhase.Running;

    public float TimeLeft => IsRunning ? state.SecondsLeft : Settings.raceSeconds;

    // The seconds until the start signal, 0 when the race is running.
    public float CountdownLeft => state != null && state.Phase == RacePhase.Countdown ? state.SecondsLeft : 0f;

    public string RivalName => Rival != null ? Rival.Nickname.ToString() : "The rival";

    public static RaceMatch Create()
    {
        var go = new GameObject("Race");
        DontDestroyOnLoad(go);
        var match = go.AddComponent<RaceMatch>();
        match.Settings = RaceSettings.Load();
        return match;
    }

    // Enters a room. Without a code: any open room, or a new one when there is none.
    // Returns an empty string, or a message for the player when it did not work.
    public async Task<string> ConnectAsync(string roomCode, string playerName)
    {
        if (string.IsNullOrEmpty(PhotonAppSettings.Global.AppSettings.AppIdFusion))
        {
            return "This build has no Photon App ID.";
        }

        LocalName = playerName;
        var go = new GameObject("Runner");
        go.transform.SetParent(transform, false);
        runner = go.AddComponent<NetworkRunner>();
        runner.ProvideInput = false; // every player moves his own character, so no input has to be sent
        runner.AddCallbacks(this);

        StartGameResult result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = string.IsNullOrEmpty(roomCode) ? null : RoomPrefix + roomCode.ToLowerInvariant(),
            PlayerCount = Settings.players,
            IsVisible = string.IsNullOrEmpty(roomCode), // a room with a code is private: the random search does not find it
            SceneManager = go.AddComponent<NetworkSceneManagerDefault>(),
        });

        if (result.Ok)
        {
            return "";
        }

        return result.ShutdownReason == ShutdownReason.GameIsFull || result.ShutdownReason == ShutdownReason.GameClosed
            ? "This room is full. Try another code."
            : "Could not connect (" + result.ShutdownReason + "). Check the internet and try again.";
    }

    public void Register(RaceState newState)
    {
        state = newState;
        state.PuzzleDecided += OnPuzzleDecided;
        state.JobDecided += OnJobDecided;
    }

    public void Register(RacePlayer player)
    {
        if (player.HasStateAuthority)
        {
            Me = player;
        }
        else
        {
            Rival = player;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InCity = scene.name == Scenes.City;
    }

    private void Update()
    {
        if (runner == null || !runner.IsRunning || leaving)
        {
            return;
        }

        if (state == null)
        {
            // The first player in the room creates the shared state.
            if (!stateSpawned && runner.IsSharedModeMasterClient)
            {
                stateSpawned = true;
                runner.Spawn(Settings.statePrefab);
            }

            return;
        }

        if (!started && state.Phase != RacePhase.Waiting)
        {
            started = true;
            puzzles = new RacePuzzles(state.Seed, Settings.level.puzzleMinDifficulty, Settings.level.puzzleMaxDifficulty);
            GameSession.Instance.StartRace(this, Settings.level);
            Scenes.Load(Scenes.City);
        }

        if (started && !ended && state.Phase == RacePhase.Finished)
        {
            Finish();
        }
    }

    // ---------- IRace ----------

    public RaceJobStatus StatusOf(JobOffer job)
    {
        RaceJobSlot slot = state.Jobs[IndexOf(job)];
        if (slot.Player == PlayerRef.None)
        {
            return RaceJobStatus.Free;
        }

        if (slot.Player == runner.LocalPlayer)
        {
            return RaceJobStatus.Mine;
        }

        return slot.Hired ? RaceJobStatus.RivalWasHired : RaceJobStatus.RivalIsInterviewed;
    }

    public void RequestJob(JobOffer job, Action<bool> answered)
    {
        jobAnswered = answered;
        state.RPC_RequestJob(runner.LocalPlayer, IndexOf(job));
    }

    public void FinishInterview(JobOffer job, bool hired)
    {
        state.RPC_FinishInterview(runner.LocalPlayer, IndexOf(job), hired);
    }

    public void EnterCity(LevelLayout layout, GameObject puzzlePrefab, MiniMap map)
    {
        // The people stand in the same places for both players. The level builder places them right after this,
        // and remembers the places when the player comes back from an interview.
        if (!enteredCity)
        {
            enteredCity = true;
            UnityEngine.Random.InitState(state.Seed);
        }

        new GameObject("Race City").AddComponent<RaceCity>().Build(this, layout, puzzlePrefab);
        Color rivalColor = Settings.playerPrefab.GetComponent<SpriteRenderer>().color;
        map.AddMarker(rivalColor, () => Rival != null && Rival.Place != RacePlace.Interview ? Rival.transform : null);
    }

    public void Leave()
    {
        if (leaving)
        {
            return;
        }

        leaving = true;
        if (runner != null)
        {
            runner.Shutdown();
        }

        Destroy(gameObject);
    }

    private int IndexOf(JobOffer job)
    {
        return Array.IndexOf(Settings.level.jobs, job);
    }

    // ---------- puzzles ----------

    // Raised with: puzzle id, was it still there, was the answer right.
    public event Action<int, bool, bool> PuzzleDecided;

    public PuzzleQuestion Question(int id)
    {
        return puzzles.Question(id);
    }

    public void AnswerPuzzle(int id, bool correct)
    {
        state.RPC_AnswerPuzzle(runner.LocalPlayer, id, correct);
    }

    private void OnPuzzleDecided(int id, bool granted, bool correct)
    {
        PuzzleDecided?.Invoke(id, granted, correct);
    }

    private void OnJobDecided(int index, bool granted)
    {
        Action<bool> answer = jobAnswered;
        jobAnswered = null;
        answer?.Invoke(granted);
    }

    // ---------- the end ----------

    private void Finish()
    {
        int mine = state.SalaryOf(runner.LocalPlayer);
        int theirs = Rival != null ? state.SalaryOf(Rival.Owner) : 0;
        string numbers = "You: " + mine + "     " + RivalName + ": " + theirs + "     (goal " + Settings.level.salaryGoal + ")";
        if (state.Winner == PlayerRef.None)
        {
            End(false, "It is a draw", "The time is up and nobody is ahead.\n" + numbers);
        }
        else if (state.Winner == runner.LocalPlayer)
        {
            End(true, "You won the race!", numbers);
        }
        else
        {
            End(false, RivalName + " won the race", numbers);
        }
    }

    private void End(bool won, string title, string text)
    {
        ended = true;
        GameSession session = GameSession.Instance;
        session.ResultTitle = title;
        session.ResultText = text;
        Scenes.Load(won ? Scenes.Win : Scenes.GameOver);
    }

    // ---------- events of Fusion ----------

    public void OnPlayerJoined(NetworkRunner networkRunner, PlayerRef player)
    {
        // In Shared mode every player spawns his own object, and so gets the authority over it.
        if (player == networkRunner.LocalPlayer)
        {
            networkRunner.Spawn(Settings.playerPrefab);
        }
    }

    public void OnPlayerLeft(NetworkRunner networkRunner, PlayerRef player)
    {
        if (!started || ended || leaving || (state != null && state.Phase == RacePhase.Finished))
        {
            return;
        }

        End(true, "You won the race!", RivalName + " left the race.");
    }

    public void OnShutdown(NetworkRunner networkRunner, ShutdownReason reason)
    {
        if (started && !ended && !leaving)
        {
            End(false, "Connection lost", "The connection to the race was lost (" + reason + ").");
        }
    }

    public void OnConnectedToServer(NetworkRunner networkRunner) { }

    public void OnDisconnectedFromServer(NetworkRunner networkRunner, NetDisconnectReason reason) { }

    public void OnConnectRequest(NetworkRunner networkRunner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }

    public void OnConnectFailed(NetworkRunner networkRunner, NetAddress remoteAddress, NetConnectFailedReason reason) { }

    public void OnInput(NetworkRunner networkRunner, NetworkInput input) { }

    public void OnInputMissing(NetworkRunner networkRunner, PlayerRef player, NetworkInput input) { }

    public void OnUserSimulationMessage(NetworkRunner networkRunner, SimulationMessagePtr message) { }

    public void OnSessionListUpdated(NetworkRunner networkRunner, List<SessionInfo> sessionList) { }

    public void OnCustomAuthenticationResponse(NetworkRunner networkRunner, Dictionary<string, object> data) { }

    public void OnHostMigration(NetworkRunner networkRunner, HostMigrationToken hostMigrationToken) { }

    public void OnSceneLoadDone(NetworkRunner networkRunner) { }

    public void OnSceneLoadStart(NetworkRunner networkRunner) { }

    public void OnObjectExitAOI(NetworkRunner networkRunner, NetworkObject obj, PlayerRef player) { }

    public void OnObjectEnterAOI(NetworkRunner networkRunner, NetworkObject obj, PlayerRef player) { }

    public void OnReliableDataReceived(NetworkRunner networkRunner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }

    public void OnReliableDataProgress(NetworkRunner networkRunner, PlayerRef player, ReliableKey key, float progress) { }
}
