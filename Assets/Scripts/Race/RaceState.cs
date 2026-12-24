using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using UnityEngine;

public enum RacePhase
{
    Waiting,
    Countdown,
    Running,
    Finished,
}

// A puzzle in the shared puzzle room. Id 0 = the slot is empty.
public struct RacePuzzleSlot : INetworkStruct
{
    public int Id;
    public int X;
    public int Y;
}

// A job of the shared job board: who is interviewed for it, or got it. Player None = the job is free.
public struct RaceJobSlot : INetworkStruct
{
    public PlayerRef Player;
    public NetworkBool Hired;
}

// The state that both players share: the clock, the puzzles, the jobs and the winner.
// Only one player (the master client of the room) has the authority to change it. The others ask with an RPC, so when
// two players want the same thing at the same moment, the authority gives it to the first one and refuses the second.
public class RaceState : NetworkBehaviour
{
    public const int MaxPuzzles = 8;
    public const int MaxJobs = 8;

    [Networked] public RacePhase Phase { get; private set; }

    [Networked] public int Seed { get; private set; }

    [Networked] public PlayerRef Winner { get; private set; }

    [Networked] private TickTimer Clock { get; set; }

    [Networked] private TickTimer Respawn { get; set; }

    [Networked] private int LastPuzzleId { get; set; }

    [Networked, Capacity(MaxPuzzles)] public NetworkArray<RacePuzzleSlot> Puzzles => default;

    [Networked, Capacity(MaxJobs)] public NetworkArray<RaceJobSlot> Jobs => default;

    // The answer of the authority to a puzzle: id, was the puzzle still there, was the answer right.
    public event Action<int, bool, bool> PuzzleDecided;

    // The answer of the authority to a job request: index of the job, granted or not.
    public event Action<int, bool> JobDecided;

    private RaceMatch match;
    private List<Cell> puzzleCells;

    public float SecondsLeft => Clock.RemainingTime(Runner) ?? 0f;

    public override void Spawned()
    {
        Runner.MakeDontDestroyOnLoad(gameObject);
        match = Runner.GetComponentInParent<RaceMatch>();
        match.Register(this);
    }

    public int SalaryOf(PlayerRef player)
    {
        JobOffer[] jobs = match.Settings.level.jobs;
        int salary = 0;
        for (int i = 0; i < jobs.Length; i++)
        {
            if (Jobs[i].Hired && Jobs[i].Player == player)
            {
                salary += jobs[i].salary;
            }
        }

        return salary;
    }

    // Runs on every network tick, only on the player who has the authority.
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority)
        {
            return;
        }

        switch (Phase)
        {
            case RacePhase.Waiting:
                if (match.IsFull)
                {
                    BeginCountdown();
                }

                break;
            case RacePhase.Countdown:
                if (Clock.Expired(Runner))
                {
                    Phase = RacePhase.Running;
                    Clock = TickTimer.CreateFromSeconds(Runner, match.Settings.raceSeconds);
                }

                break;
            case RacePhase.Running:
                RefillPuzzles();
                CheckEnd();
                break;
        }
    }

    private void BeginCountdown()
    {
        Runner.SessionInfo.IsOpen = false; // nobody can join in the middle of a race
        Seed = UnityEngine.Random.Range(1, int.MaxValue);
        puzzleCells = RaceRules.PuzzleCells(match.Settings.level.Layout);
        for (int i = 0; i < match.Settings.puzzleMax; i++)
        {
            SpawnPuzzle();
        }

        Clock = TickTimer.CreateFromSeconds(Runner, match.Settings.countdownSeconds);
        Phase = RacePhase.Countdown;
    }

    private void RefillPuzzles()
    {
        if (Puzzles.Count(slot => slot.Id != 0) >= match.Settings.puzzleMax)
        {
            Respawn = TickTimer.CreateFromSeconds(Runner, match.Settings.puzzleRespawnSeconds);
        }
        else if (Respawn.ExpiredOrNotRunning(Runner))
        {
            SpawnPuzzle();
            Respawn = TickTimer.CreateFromSeconds(Runner, match.Settings.puzzleRespawnSeconds);
        }
    }

    private void SpawnPuzzle()
    {
        // The authority may have moved to this player in the middle of the race.
        puzzleCells ??= RaceRules.PuzzleCells(match.Settings.level.Layout);

        var taken = new List<Cell>();
        int empty = -1;
        for (int i = 0; i < Puzzles.Length; i++)
        {
            if (Puzzles[i].Id != 0)
            {
                taken.Add(new Cell(Puzzles[i].X, Puzzles[i].Y));
            }
            else if (empty < 0)
            {
                empty = i;
            }
        }

        List<Cell> free = puzzleCells.FindAll(cell => RaceRules.IsFarFromAll(cell, taken));
        if (empty < 0 || free.Count == 0)
        {
            return;
        }

        Cell spot = free[UnityEngine.Random.Range(0, free.Count)];
        LastPuzzleId++;
        Puzzles.Set(empty, new RacePuzzleSlot { Id = LastPuzzleId, X = spot.x, Y = spot.y });
    }

    private void CheckEnd()
    {
        RacePlayer first = match.Me;
        RacePlayer second = match.Rival;
        if (first == null || second == null)
        {
            return; // the rival left: see RaceMatch.OnPlayerLeft
        }

        RaceResult result = RaceRules.Decide(
            SalaryOf(first.Owner), SalaryOf(second.Owner), first.Projects, second.Projects,
            match.Settings.level.salaryGoal, Clock.Expired(Runner));
        if (result == RaceResult.Open)
        {
            return;
        }

        Winner = result == RaceResult.First ? first.Owner : result == RaceResult.Second ? second.Owner : PlayerRef.None;
        Phase = RacePhase.Finished;
    }

    // ---------- requests of the players ----------

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_AnswerPuzzle(PlayerRef player, int id, NetworkBool correct)
    {
        for (int i = 0; i < Puzzles.Length; i++)
        {
            if (Puzzles[i].Id == id && Phase == RacePhase.Running)
            {
                Puzzles.Set(i, default);
                RPC_PuzzleDecided(player, id, true, correct);
                return;
            }
        }

        RPC_PuzzleDecided(player, id, false, correct);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_RequestJob(PlayerRef player, int index)
    {
        bool free = Phase == RacePhase.Running && Jobs[index].Player == PlayerRef.None;
        if (free)
        {
            Jobs.Set(index, new RaceJobSlot { Player = player, Hired = false });
        }

        RPC_JobDecided(player, index, free);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_FinishInterview(PlayerRef player, int index, NetworkBool hired)
    {
        if (Phase == RacePhase.Running && Jobs[index].Player == player)
        {
            Jobs.Set(index, hired ? new RaceJobSlot { Player = player, Hired = true } : default);
        }
    }

    // ---------- answers of the authority, each one only to the player who asked ----------

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_PuzzleDecided([RpcTarget] PlayerRef player, int id, NetworkBool granted, NetworkBool correct)
    {
        PuzzleDecided?.Invoke(id, granted, correct);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_JobDecided([RpcTarget] PlayerRef player, int index, NetworkBool granted)
    {
        JobDecided?.Invoke(index, granted);
    }
}
