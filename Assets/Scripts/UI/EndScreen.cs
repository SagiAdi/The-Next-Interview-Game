using UnityEngine;

// The Win and Game Over screens. The "won" checkbox decides which one this is.
public class EndScreen : MonoBehaviour
{
    [SerializeField, Tooltip("On in the Win scene, off in the GameOver scene.")]
    private bool won;

    private void Start()
    {
        Canvas canvas = UIBuilder.CreateCanvas("End Screen", 0);
        Transform t = canvas.transform;
        UIBuilder.CreatePanel(t, new Color(0.08f, 0.1f, 0.16f), new Vector2(4000, 4000), Vector2.zero, "Background");

        // A lost round has its own title and text when it ended before the time was up
        // (no jobs left, or no puzzles left). See InterviewSession and PuzzleSupply.
        GameSession session = GameSession.Instance;
        bool endedEarly = !won && !string.IsNullOrEmpty(session.ResultTitle);
        string title = won ? "Goal reached!" : endedEarly ? session.ResultTitle : "Time is up";
        string body = won || endedEarly
            ? session.ResultText
            : "Salary " + session.TotalSalary + " of the " + session.SalaryGoal + " you needed. Solve more puzzles, meet the right people, then try again.";

        UIBuilder.CreateText(t, title, 90, new Vector2(0, 250), new Vector2(1600, 140));
        UIBuilder.CreateText(t, body, 40, new Vector2(0, 0), new Vector2(1500, 300));
        UIBuilder.CreateButton(t, "Play again", new Vector2(0, -330), new Vector2(360, 110), PlayAgain);
        UIBuilder.CreateButton(t, "Level menu", new Vector2(0, -460), new Vector2(360, 90), () => Scenes.Load(Scenes.Menu));
    }

    private void PlayAgain()
    {
        GameSession.Instance.StartRound();
        Scenes.Load(Scenes.City);
    }
}
