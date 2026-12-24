using UnityEngine;
using UnityEngine.UI;

// The Win and Game Over screens. The "won" checkbox decides which one this is.
public class EndScreen : MonoBehaviour
{
    [SerializeField, Tooltip("On in the Win scene, off in the GameOver scene.")]
    private bool won;

    private Text saveText;
    private PlayerAccount account;

    private void Start()
    {
        Canvas canvas = UIBuilder.CreateCanvas("End Screen", 0);
        Transform t = canvas.transform;
        UIBuilder.CreatePanel(t, new Color(0.08f, 0.1f, 0.16f), new Vector2(4000, 4000), Vector2.zero, "Background");

        // A lost round has its own title and text when it ended before the time was up
        // (no jobs left, or no puzzles left). See InterviewSession and PuzzleSupply.
        GameSession session = GameSession.Instance;
        bool race = session.IsRace;
        bool endedEarly = race || (!won && !string.IsNullOrEmpty(session.ResultTitle));
        string title = endedEarly ? session.ResultTitle : won ? "Goal reached!" : "Time is up";
        string body = won || endedEarly
            ? session.ResultText
            : "Salary " + session.TotalSalary + " of the " + session.SalaryGoal + " you needed. Solve more puzzles, meet the right people, then try again.";

        UIBuilder.CreateText(t, title, 90, new Vector2(0, 250), new Vector2(1600, 140));
        UIBuilder.CreateText(t, body, 40, new Vector2(0, 0), new Vector2(1500, 300));
        saveText = UIBuilder.CreateText(t, "", 30, new Vector2(0, -190), new Vector2(1500, 60));
        saveText.color = new Color(0.85f, 0.9f, 1f);
        if (race)
        {
            // The race is not saved: the best results of the profile are of the single player levels.
            UIBuilder.CreateButton(t, "Race again", new Vector2(0, -330), new Vector2(360, 110), () => BackToMenu(true));
            UIBuilder.CreateButton(t, "Main menu", new Vector2(0, -460), new Vector2(360, 90), () => BackToMenu(false));
            return;
        }

        account = session.Account;
        account.Changed += ShowSaveStatus;
        ShowSaveStatus();

        // The end of a round is the save point: the round is added to the profile of the player and saved to the cloud.
        // A guest is not saved, and a failed save only shows a message.
        _ = account.RecordRoundAsync(RoundSummary.From(session, won));

        UIBuilder.CreateButton(t, "Play again", new Vector2(0, -330), new Vector2(360, 110), PlayAgain);
        UIBuilder.CreateButton(t, "Level menu", new Vector2(0, -460), new Vector2(360, 90), () => Scenes.Load(Scenes.Menu));
    }

    private void OnDestroy()
    {
        if (account != null)
        {
            account.Changed -= ShowSaveStatus;
        }
    }

    private void ShowSaveStatus()
    {
        if (saveText != null)
        {
            saveText.text = account.SaveStatus;
        }
    }

    private static void BackToMenu(bool raceAgain)
    {
        GameSession session = GameSession.Instance;
        session.LeaveRace();
        session.OpenRaceLobby = raceAgain;
        Scenes.Load(Scenes.Menu);
    }

    private void PlayAgain()
    {
        GameSession.Instance.StartRound();
        Scenes.Load(Scenes.City);
    }
}
