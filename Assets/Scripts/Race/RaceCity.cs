using System.Collections.Generic;
using UnityEngine;

// The city during a race: shows the shared puzzles as normal puzzle stations, and keeps the clock and the race bar up to date.
// It is built again every time the City scene opens. All the facts come from the shared state.
public class RaceCity : MonoBehaviour
{
    private const int PuffParticles = 10;
    private const float PuffSpeed = 3f;
    private const float FloatingTextHeight = 0.6f;
    private const float FloatingTextScale = 1.2f;

    private static readonly Color RightColor = new Color(0.4f, 1f, 0.5f);
    private static readonly Color WrongColor = new Color(1f, 0.4f, 0.4f);

    private readonly Dictionary<int, PuzzleStation> stations = new Dictionary<int, PuzzleStation>();
    private readonly HashSet<int> alive = new HashSet<int>();
    private readonly List<int> gone = new List<int>();

    private RaceMatch match;
    private LevelLayout layout;
    private GameObject puzzlePrefab;
    private PuzzlePanel puzzlePanel;
    private RaceHud hud;

    public void Build(RaceMatch raceMatch, LevelLayout levelLayout, GameObject prefab)
    {
        match = raceMatch;
        layout = levelLayout;
        puzzlePrefab = prefab;
        hud = gameObject.AddComponent<RaceHud>();
        hud.Build(match);
        match.PuzzleDecided += OnPuzzleDecided;
    }

    private void OnDestroy()
    {
        if (match != null)
        {
            match.PuzzleDecided -= OnPuzzleDecided;
        }
    }

    private void Update()
    {
        if (match == null || match.State == null)
        {
            return;
        }

        GameSession.Instance.ShowRaceTime(match.TimeLeft);
        SyncPuzzles();
    }

    // Makes the stations of this scene equal to the slots of the shared state.
    private void SyncPuzzles()
    {
        alive.Clear();
        foreach (RacePuzzleSlot slot in match.State.Puzzles)
        {
            if (slot.Id == 0)
            {
                continue;
            }

            alive.Add(slot.Id);
            if (!stations.ContainsKey(slot.Id))
            {
                stations[slot.Id] = CreateStation(slot);
            }
        }

        gone.Clear();
        foreach (int id in stations.Keys)
        {
            if (!alive.Contains(id))
            {
                gone.Add(id);
            }
        }

        foreach (int id in gone)
        {
            Remove(id);
        }
    }

    private PuzzleStation CreateStation(RacePuzzleSlot slot)
    {
        Vector2 position = layout.CellCenter(new Cell(slot.X, slot.Y));
        var station = Instantiate(puzzlePrefab, position, Quaternion.identity, transform).GetComponent<PuzzleStation>();
        int id = slot.Id;
        station.SetSharedPuzzle(match.Question(id), correct => match.AnswerPuzzle(id, correct));
        return station;
    }

    private void Remove(int id)
    {
        PuzzleStation station = stations[id];
        stations.Remove(id);

        // The rival answered the puzzle that this player is still reading.
        if (IsOnScreen(station))
        {
            puzzlePanel.Close();
            hud.Say(match.RivalName + " answered this puzzle before you.");
        }

        Destroy(station.gameObject);
    }

    private bool IsOnScreen(PuzzleStation station)
    {
        if (puzzlePanel == null)
        {
            puzzlePanel = FindAnyObjectByType<PuzzlePanel>();
        }

        return puzzlePanel != null && puzzlePanel.IsOpen && !puzzlePanel.IsAnswered
               && puzzlePanel.Current.HasValue && puzzlePanel.Current.Value.options == station.Question.options;
    }

    // The authority decided about a puzzle that this player answered.
    private void OnPuzzleDecided(int id, bool granted, bool correct)
    {
        GameSession session = GameSession.Instance;
        int points = match.Question(id).difficulty;
        Vector3 position = stations.TryGetValue(id, out PuzzleStation station) ? station.transform.position : Vector3.zero;
        if (!granted)
        {
            hud.Say(match.RivalName + " was faster with this puzzle.");
        }
        else if (correct)
        {
            session.AddProject(points);
            hud.Say("Project completed: +" + points);
            Show(station, position, RightColor, "+" + points);
        }
        else
        {
            session.Freeze(match.Settings.wrongAnswerFreezeSeconds);
            hud.Say("Wrong answer. Take a moment to think.");
            Show(station, position, WrongColor, "Wrong");
        }
    }

    private static void Show(PuzzleStation station, Vector3 position, Color color, string text)
    {
        if (station == null)
        {
            return;
        }

        Puff.Burst(position, color, PuffParticles, PuffSpeed);
        FloatingText.Spawn(position + Vector3.up * FloatingTextHeight, text, color, FloatingTextScale);
    }
}
