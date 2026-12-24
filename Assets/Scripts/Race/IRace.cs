using System;
using UnityEngine;

// What the rest of the game needs to know about a race against another player.
// The game talks only to this interface, so the single player game and the tests do not depend on the network.
public interface IRace
{
    // False before the start signal and after the end.
    bool IsRunning { get; }

    // The shared clock, in seconds.
    float TimeLeft { get; }

    // A distraction freezes the player for this long at most.
    float MaxDistractionSeconds { get; }

    // The clock and the salaries of both players in one line, for screens without the race bar.
    string StatusLine { get; }

    RaceJobStatus StatusOf(JobOffer job);

    // Asks for the interview of a job. "answered" gets false when the rival was faster.
    void RequestJob(JobOffer job, Action<bool> answered);

    // The interview is over: the job is ours, or free again.
    void FinishInterview(JobOffer job, bool hired);

    // Called by the level builder every time the City scene opens.
    void EnterCity(LevelLayout layout, GameObject puzzlePrefab, MiniMap map);

    // Leaves the room.
    void Leave();
}

// Who has a job of the shared job board.
public enum RaceJobStatus
{
    Free,
    Mine,
    RivalIsInterviewed,
    RivalWasHired,
}
