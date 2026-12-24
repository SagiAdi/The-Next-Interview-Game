using UnityEngine;
using UnityEngine.UI;

// The window of the menu where a player looks for a rival. The race starts by itself when the second player is in the room.
public class RaceLobbyPanel : MonoBehaviour
{
    private const int MaxCodeLength = 12;

    private InputField codeField;
    private Text statusText;
    private GameObject findButton;
    private RaceMatch match;

    public static void Create(Transform canvas)
    {
        RectTransform root = UIBuilder.CreatePanel(canvas, new Color(0.05f, 0.07f, 0.12f, 1f), new Vector2(4000, 4000), Vector2.zero, "Race Lobby");
        root.gameObject.AddComponent<RaceLobbyPanel>().Build(root);
    }

    private void Build(Transform t)
    {
        UIBuilder.CreateText(t, "Race for the job", 80, new Vector2(0, 380), new Vector2(1500, 120));
        UIBuilder.CreateText(
            t,
            "Two players, one city. The first one whose jobs pay the salary goal wins.\n" +
            "The puzzles and the jobs are shared: what your rival takes is gone for you.\n" +
            "The clock never stops. A talk, a distraction or a wrong answer makes you wait on the spot.",
            32, new Vector2(0, 220), new Vector2(1600, 180));
        codeField = UIBuilder.CreateLineField(t, "Room code (empty = play with anyone)", new Vector2(0, 60), new Vector2(900, 90), false);
        codeField.characterLimit = MaxCodeLength;
        findButton = UIBuilder.CreateButton(t, "Find a rival", new Vector2(0, -80), new Vector2(480, 110), Find).gameObject;
        statusText = UIBuilder.CreateText(t, "", 36, new Vector2(0, -210), new Vector2(1600, 110));
        UIBuilder.CreateButton(t, "Back", new Vector2(0, -360), new Vector2(300, 90), Close);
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
        return account.IsSignedIn ? account.Username : "Guest " + Random.Range(100, 1000);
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
