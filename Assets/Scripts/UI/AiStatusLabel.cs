using UnityEngine;
using UnityEngine.UI;

// A line in the menu that tells the person who runs the exhibition if the AI interviewer works.
// It appears only in a copy of the game that has a key file (see AiSettings).
public class AiStatusLabel : MonoBehaviour
{
    private static readonly Color Good = new Color(0.55f, 1f, 0.6f);
    private static readonly Color Bad = new Color(1f, 0.6f, 0.5f);

    private Text label;

    public static void Create(Transform parent)
    {
        AiSettings settings = AiSettings.Load();
        if (settings == null)
        {
            return;
        }

        Text text = UIBuilder.CreateText(parent, "", 28, new Vector2(0, -495), new Vector2(1500, 50));
        text.gameObject.AddComponent<AiStatusLabel>().Begin(text, settings);
    }

    private void Begin(Text text, AiSettings settings)
    {
        label = text;
        if (!settings.HasKey)
        {
            Show("AI interviewer: paste a key into " + AiSettings.FileName + " and start the game again", Bad);
            return;
        }

        Show("AI interviewer: connecting...", Color.white);
        StartCoroutine(new AiEvaluator(settings).Check(problem =>
        {
            if (problem.Length == 0)
            {
                Show("AI interviewer: ready", Good);
            }
            else
            {
                Show("AI interviewer: " + problem + ". The simple score is used.", Bad);
            }
        }));
    }

    private void Show(string text, Color color)
    {
        label.text = text;
        label.color = color;
    }
}
