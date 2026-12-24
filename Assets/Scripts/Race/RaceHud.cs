using UnityEngine;
using UnityEngine.UI;

// The race bar under the numbers of the round: how far both players are on the way to the salary goal,
// what the rival is doing, news about the jobs, and the countdown of the start.
public class RaceHud : MonoBehaviour
{
    private const float BarWidth = 420f;
    private const float NewsSeconds = 5f;

    private static readonly Color MyColor = new Color(1f, 0.85f, 0.2f);
    private static readonly Color RivalColor = new Color(1f, 0.55f, 0.45f);

    private RaceMatch match;
    private Text myText;
    private Text rivalText;
    private RectTransform myBar;
    private RectTransform rivalBar;
    private Text newsText;
    private Text bigText;
    private float newsUntil;
    private int rivalSalary = -1;

    public void Build(RaceMatch raceMatch)
    {
        match = raceMatch;
        Canvas canvas = UIBuilder.CreateCanvas("Race HUD", 1);
        Transform band = UIBuilder.CreatePanel(canvas.transform, new Color(0.04f, 0.05f, 0.1f, 0.62f), new Vector2(1340, 92), new Vector2(-120, 356), "Race Band");
        myText = UIBuilder.CreateText(band, "", 26, new Vector2(-330, 16), new Vector2(640, 40));
        rivalText = UIBuilder.CreateText(band, "", 26, new Vector2(330, 16), new Vector2(640, 40));
        myText.color = MyColor;
        rivalText.color = RivalColor;
        myBar = CreateBar(band, -330f, MyColor);
        rivalBar = CreateBar(band, 330f, RivalColor);

        newsText = UIBuilder.CreateText(canvas.transform, "", 34, new Vector2(-120, 275), new Vector2(1340, 50));
        newsText.gameObject.AddComponent<Outline>().effectColor = Color.black;
        bigText = UIBuilder.CreateText(canvas.transform, "", 110, new Vector2(0, 90), new Vector2(1500, 260));
        bigText.gameObject.AddComponent<Outline>().effectColor = Color.black;
    }

    // Shows a line of news for a few seconds.
    public void Say(string text)
    {
        newsText.text = text;
        newsUntil = Time.time + NewsSeconds;
    }

    private static RectTransform CreateBar(Transform parent, float x, Color color)
    {
        RectTransform back = UIBuilder.CreatePanel(parent, new Color(1f, 1f, 1f, 0.18f), new Vector2(BarWidth, 14), new Vector2(x, -22), "Bar");
        RectTransform fill = UIBuilder.CreatePanel(back, color, new Vector2(BarWidth, 14), Vector2.zero, "Fill");
        fill.anchorMin = fill.anchorMax = fill.pivot = new Vector2(0f, 0.5f);
        fill.anchoredPosition = Vector2.zero;
        return fill;
    }

    private void Update()
    {
        if (match == null || match.State == null || match.Me == null)
        {
            return;
        }

        int goal = match.Settings.level.salaryGoal;
        int mine = match.State.SalaryOf(match.Me.Owner);
        myText.text = "You   " + mine + " / " + goal;
        SetBar(myBar, mine, goal);

        if (match.Rival != null)
        {
            int theirs = match.State.SalaryOf(match.Rival.Owner);
            rivalText.text = match.RivalName + "   " + theirs + " / " + goal + "   (" + Doing(match.Rival) + ")";
            SetBar(rivalBar, theirs, goal);
            if (rivalSalary >= 0 && theirs > rivalSalary)
            {
                Say(match.RivalName + " got a job! +" + (theirs - rivalSalary) + " a month.");
            }

            rivalSalary = theirs;
        }

        if (Time.time > newsUntil)
        {
            newsText.text = "";
        }

        bigText.text = BigText();
    }

    private string BigText()
    {
        if (match.CountdownLeft > 0f)
        {
            return Mathf.CeilToInt(match.CountdownLeft).ToString();
        }

        float frozen = GameSession.Instance.FrozenSeconds;
        return frozen > 0f ? "Wait " + Mathf.CeilToInt(frozen) : "";
    }

    private static string Doing(RacePlayer player)
    {
        switch (player.Place)
        {
            case RacePlace.Interview:
                return "in an interview";
            case RacePlace.Panel:
                return "busy";
            default:
                return "projects " + player.Projects;
        }
    }

    private static void SetBar(RectTransform bar, int value, int goal)
    {
        bar.sizeDelta = new Vector2(BarWidth * Mathf.Clamp01((float)value / Mathf.Max(1, goal)), bar.sizeDelta.y);
    }
}
