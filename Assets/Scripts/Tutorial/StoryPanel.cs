using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The back story at the start of the first level: a few short pages on a dark panel.
// The game is paused while it is open. Space, Enter or the button shows the next page.
public class StoryPanel : MonoBehaviour
{
    private GameObject root;
    private Text pageText;
    private Text buttonLabel;
    private string[] pages;
    private int index;

    // True while the story is on the screen.
    public bool IsOpen => root != null;

    private void Start()
    {
        GameSession session = GameSession.Instance;
        LevelData level = session.SelectedLevel;
        if (level == null || level.storyPages == null || level.storyPages.Length == 0 || session.StorySeen)
        {
            enabled = false;
            return;
        }

        pages = level.storyPages;
        session.StorySeen = true;

        Canvas canvas = UIBuilder.CreateCanvas("Story", 20);
        root = canvas.gameObject;
        RectTransform panel = UIBuilder.CreatePanel(
            canvas.transform, new Color(0.04f, 0.05f, 0.1f, 0.96f), new Vector2(4000, 4000), Vector2.zero, "Background");

        UIBuilder.CreateText(panel, "The Next Interview", 70, new Vector2(0, 330), new Vector2(1500, 110));
        pageText = UIBuilder.CreateText(panel, "", 46, new Vector2(0, 50), new Vector2(1400, 420));
        Button next = UIBuilder.CreateButton(panel, "Next", new Vector2(0, -310), new Vector2(360, 100), Next);
        buttonLabel = next.GetComponentInChildren<Text>();
        UIBuilder.CreateButton(panel, "Skip", new Vector2(780, -430), new Vector2(220, 80), Close);

        session.SetPaused(true);
        Show();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
        {
            Next();
        }
    }

    private void Show()
    {
        pageText.text = pages[index];
        buttonLabel.text = index == pages.Length - 1 ? "Start" : "Next";
    }

    private void Next()
    {
        index++;
        if (index >= pages.Length)
        {
            Close();
            return;
        }

        Show();
    }

    // The click handler of the Skip button.
    public void Close()
    {
        GameSession.Instance.SetPaused(false);
        Destroy(root);
        enabled = false;
    }
}
