using UnityEngine;
using UnityEngine.UI;

// Title screen with the instructions and a Start button.
// It also announces the live event that comes from the remote config.
public class MenuScreen : MonoBehaviour
{
    private const string LevelsResource = "Levels";
    private const float ButtonWidth = 340f;
    private const float ButtonSpacing = 370f;

    private Text eventText;
    private GameSession session;

    private void OnEnable()
    {
        session = GameSession.Instance;
        session.LiveEventAvailable += ShowEvent;
    }

    private void OnDisable()
    {
        if (session != null)
        {
            session.LiveEventAvailable -= ShowEvent;
        }
    }

    private void Start()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Menu", 0);
        Transform t = canvas.transform;
        UIBuilder.CreatePanel(t, new Color(0.08f, 0.1f, 0.16f), new Vector2(4000, 4000), Vector2.zero, "Background");

        UIBuilder.CreateText(t, "The Next Interview", 96, new Vector2(0, 330), new Vector2(1600, 140));
        UIBuilder.CreateText(
            t, "Every job starts with one project. The interview is where you prove it.", 40,
            new Vector2(0, 220), new Vector2(1500, 100));
        UIBuilder.CreateText(
            t,
            "Move: arrow keys / WASD or the on-screen stick. Press E (or Interact) in front of a puzzle, a person or the job board.\n" +
            "Puzzles are Python and Java questions with ONE try. A right answer gives projects.\n" +
            "The city is big. The map in the corner shows the puzzle lab and the interview center, but not the people: find them.\n" +
            "Each person costs time and gives an interview bonus, and you choose. Dodge the red distractions: a hit costs time.\n" +
            "Apply to jobs in the interview center. Reach the salary goal before the time runs out.",
            28, new Vector2(0, 40), new Vector2(1550, 300));

        eventText = UIBuilder.CreateText(t, "", 34, new Vector2(0, -150), new Vector2(1700, 110));
        eventText.color = new Color(1f, 0.85f, 0.3f);
        ShowEvent(session.PendingEvent);

        UIBuilder.CreateText(t, "Choose a level. New here? Start with the tutorial.", 36, new Vector2(0, -250), new Vector2(1500, 60));
        BuildLevelButtons(t);
    }

    // One button per level asset in Resources/Levels, in the order set on the asset.
    private void BuildLevelButtons(Transform parent)
    {
        LevelData[] levels = Resources.LoadAll<LevelData>(LevelsResource);
        System.Array.Sort(levels, (a, b) => a.order.CompareTo(b.order));

        float x = -(levels.Length - 1) * ButtonSpacing / 2f;
        foreach (LevelData level in levels)
        {
            LevelData chosen = level;
            UIBuilder.CreateButton(parent, level.displayName, new Vector2(x, -350), new Vector2(ButtonWidth, 110), () => StartLevel(chosen));
            x += ButtonSpacing;
        }
    }

    private void ShowEvent(LiveEvent liveEvent)
    {
        if (eventText == null)
        {
            return;
        }

        bool active = liveEvent.IsActive(System.DateTime.UtcNow);
        eventText.text = active ? "LIVE EVENT: " + liveEvent.title + "\n" + liveEvent.message : "";
    }

    private void StartLevel(LevelData level)
    {
        GameSession.Instance.SelectedLevel = level;
        GameSession.Instance.StartRound();
        Scenes.Load(Scenes.City);
    }
}
