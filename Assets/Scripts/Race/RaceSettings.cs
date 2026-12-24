using Fusion;
using UnityEngine;

// The numbers of the race, and its two network prefabs. The asset lives in Assets/Resources/RaceSettings.asset
// and is created by Tools > Next Interview > Create Race.
[CreateAssetMenu(menuName = "Next Interview/Race Settings")]
public class RaceSettings : ScriptableObject
{
    private const string ResourceName = "RaceSettings";

    [Tooltip("The map, the jobs and the salary goal of the race.")]
    public LevelData level;

    [Tooltip("One of these is spawned by every player.")]
    public NetworkObject playerPrefab;

    [Tooltip("The shared state of the race. It is spawned once, by the first player in the room.")]
    public NetworkObject statePrefab;

    [Tooltip("Players in one room.")]
    public int players = 2;

    [Tooltip("The clock never stops in a race, also not during puzzles and interviews, so it is longer than a normal round.")]
    public float raceSeconds = 600f;

    public float countdownSeconds = 5f;

    [Range(1, RaceState.MaxPuzzles), Tooltip("How many puzzles stand in the puzzle room at the same time.")]
    public int puzzleMax = 5;

    [Tooltip("Seconds until a new puzzle takes the place of one that was answered.")]
    public float puzzleRespawnSeconds = 4f;

    [Tooltip("After a wrong answer the player cannot move for this long, so guessing does not pay.")]
    public float wrongAnswerFreezeSeconds = 6f;

    [Tooltip("A distraction freezes the player for this long at most. In the city it can cost up to 10 seconds of the clock, but standing still for so long is no fun.")]
    public float maxDistractionSeconds = 3f;

    public static RaceSettings Load()
    {
        return Resources.Load<RaceSettings>(ResourceName);
    }
}
