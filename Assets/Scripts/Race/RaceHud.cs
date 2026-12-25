using UnityEngine;
using UnityEngine.UI;

// The race bar under the numbers of the round: how far both players are on the way to the salary goal,
// what the rival is doing, news about the jobs, and the countdown of the start.
public class RaceHud : MonoBehaviour
{
    private const float NewsSeconds = 5f;
    private const int CanvasOrder = 1;

    // The layout, in pixels of the reference screen. My side is on the left, the side of the rival is the same distance to the right.
    private const float SideX = 330f;
    private const float NumbersY = 16f;
    private const float BarY = -22f;
    private const float BarWidth = 420f;
    private const float BarHeight = 14f;
    private const int NumbersFontSize = 26;
    private const int NewsFontSize = 34;
    private const int BigFontSize = 110;

    private static readonly Vector2 BandSize = new Vector2(1340, 92);
    private static readonly Vector2 BandPosition = new Vector2(-120, 356);
    private static readonly Vector2 NumbersSize = new Vector2(640, 40);
    private static readonly Vector2 NewsSize = new Vector2(1340, 50);
    private static readonly Vector2 NewsPosition = new Vector2(-120, 275);
    private static readonly Vector2 BigTextSize = new Vector2(1500, 260);
    private static readonly Vector2 BigTextPosition = new Vector2(0, 90);
    private static readonly Vector2 LeftMiddle = new Vector2(0f, 0.5f);

    private static readonly Color BandColor = new Color(0.04f, 0.05f, 0.1f, 0.62f);
    private static readonly Color BarBackColor = new Color(1f, 1f, 1f, 0.18f);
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
        Canvas canvas = UIBuilder.CreateCanvas("Race HUD", CanvasOrder);
        Transform band = UIBuilder.CreatePanel(canvas.transform, BandColor, BandSize, BandPosition, "Race Band");
        myText = UIBuilder.CreateText(band, "", NumbersFontSize, new Vector2(-SideX, NumbersY), NumbersSize);
        rivalText = UIBuilder.CreateText(band, "", NumbersFontSize, new Vector2(SideX, NumbersY), NumbersSize);
        myText.color = MyColor;
        rivalText.color = RivalColor;
        myBar = CreateBar(band, -SideX, MyColor);
        rivalBar = CreateBar(band, SideX, RivalColor);

        newsText = UIBuilder.CreateText(canvas.transform, "", NewsFontSize, NewsPosition, NewsSize);
        newsText.gameObject.AddComponent<Outline>().effectColor = Color.black;
        bigText = UIBuilder.CreateText(canvas.transform, "", BigFontSize, BigTextPosition, BigTextSize);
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
        RectTransform back = UIBuilder.CreatePanel(parent, BarBackColor, new Vector2(BarWidth, BarHeight), new Vector2(x, BarY), "Bar");
        RectTransform fill = UIBuilder.CreatePanel(back, color, new Vector2(BarWidth, BarHeight), Vector2.zero, "Fill");
        fill.anchorMin = fill.anchorMax = fill.pivot = LeftMiddle;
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
