using UnityEngine;
using UnityEngine.UI;

// The window of the menu where a player looks for a rival. The race starts by itself when the second player is in the room.
public class RaceLobbyPanel : MonoBehaviour
{
    private const int MaxCodeLength = 12;

    // A guest gets a random number in his name, so the two players can tell each other apart.
    private const int MinGuestNumber = 100;
    private const int MaxGuestNumber = 999;

    private const int TitleFontSize = 80;
    private const int RulesFontSize = 32;
    private const int StatusFontSize = 36;

    // The layout, in pixels of the reference screen (from the center).
    private static readonly Vector2 FullScreen = new Vector2(4000, 4000);
    private static readonly Vector2 TitlePosition = new Vector2(0, 380);
    private static readonly Vector2 TitleSize = new Vector2(1500, 120);
    private static readonly Vector2 RulesPosition = new Vector2(0, 220);
    private static readonly Vector2 RulesSize = new Vector2(1600, 180);
    private static readonly Vector2 CodePosition = new Vector2(0, 60);
    private static readonly Vector2 CodeSize = new Vector2(900, 90);
    private static readonly Vector2 FindPosition = new Vector2(0, -80);
    private static readonly Vector2 FindSize = new Vector2(480, 110);
    private static readonly Vector2 StatusPosition = new Vector2(0, -210);
    private static readonly Vector2 StatusSize = new Vector2(1600, 110);
    private static readonly Vector2 BackPosition = new Vector2(0, -360);
    private static readonly Vector2 BackSize = new Vector2(300, 90);

    private static readonly Color BackgroundColor = new Color(0.05f, 0.07f, 0.12f, 1f);

    private InputField codeField;
    private Text statusText;
    private GameObject findButton;
    private RaceMatch match;

    public static void Create(Transform canvas)
    {
        RectTransform root = UIBuilder.CreatePanel(canvas, BackgroundColor, FullScreen, Vector2.zero, "Race Lobby");
        root.gameObject.AddComponent<RaceLobbyPanel>().Build(root);
    }

    private void Build(Transform t)
    {
        UIBuilder.CreateText(t, "Race for the job", TitleFontSize, TitlePosition, TitleSize);
        UIBuilder.CreateText(
            t,
            "Two players, one city. The first one whose jobs pay the salary goal wins.\n" +
            "The puzzles and the jobs are shared: what your rival takes is gone for you.\n" +
            "The clock never stops. A talk, a distraction or a wrong answer makes you wait on the spot.",
            RulesFontSize, RulesPosition, RulesSize);
        codeField = UIBuilder.CreateLineField(t, "Room code (empty = play with anyone)", CodePosition, CodeSize, false);
        codeField.characterLimit = MaxCodeLength;
        findButton = UIBuilder.CreateButton(t, "Find a rival", FindPosition, FindSize, Find).gameObject;
        statusText = UIBuilder.CreateText(t, "", StatusFontSize, StatusPosition, StatusSize);
        UIBuilder.CreateButton(t, "Back", BackPosition, BackSize, Close);
    }

    private async void Find()
    {
        findButton.SetActive(false);
        statusText.text = "Connecting...";
        match = RaceMatch.Create();
        string problem = await match.ConnectAsync(codeField.text.Trim(), PlayerName());

        // The player may have pressed Back while the game was connecting.
        if (this == null)
        {
            return;
        }

        if (problem.Length == 0)
        {
            statusText.text = "You are in the room. Waiting for a rival...\nTo try it alone, open the game in a second window next to this one.";
            return;
        }

        statusText.text = problem;
        findButton.SetActive(true);
        match.Leave();
    }

    private static string PlayerName()
    {
        PlayerAccount account = GameSession.Instance.Account;
        return account.IsSignedIn ? account.Username : "Guest " + Random.Range(MinGuestNumber, MaxGuestNumber + 1);
    }

    private void Close()
    {
        if (match != null)
        {
            match.Leave();
        }

        Destroy(gameObject);
    }
}
