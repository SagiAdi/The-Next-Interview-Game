using System;
using UnityEngine;
using UnityEngine.UI;

// Animates the text of a UI Text: letters that appear one after the other, or a number that counts up.
// It uses the real time, so it also works while the game is paused. The full text is set at once if
// it is asked to Show something, so nothing depends on the animation to finish.
[RequireComponent(typeof(Text))]
public class TextReveal : MonoBehaviour
{
    private Text label;
    private string fullText = "";
    private float charsPerSecond;
    private float shown;

    private Func<int, string> format;
    private int countFrom;
    private int countTo;
    private float countSeconds;
    private float countAge;
    private bool counting;

    private void Awake()
    {
        label = GetComponent<Text>();
    }

    public static TextReveal Of(Text text)
    {
        var reveal = text.GetComponent<TextReveal>();
        return reveal != null ? reveal : text.gameObject.AddComponent<TextReveal>();
    }

    // The whole text at once. It stops any animation that is still running, so an old animation
    // cannot write over this text a moment later.
    public void Show(string text)
    {
        counting = false;
        fullText = null;
        label.text = text;
    }

    // Letter by letter.
    public void Type(string text, float lettersPerSecond = 90f)
    {
        counting = false;
        fullText = text;
        charsPerSecond = lettersPerSecond;
        shown = 0f;
        label.text = "";
        enabled = true;
    }

    // A number that runs from one value to another. The format turns the number into the whole text.
    public void Count(int from, int to, float seconds, Func<int, string> toText)
    {
        fullText = null;
        counting = true;
        countFrom = from;
        countTo = to;
        countSeconds = Mathf.Max(0.01f, seconds);
        countAge = 0f;
        format = toText;
        label.text = toText(from);
        enabled = true;
    }

    private void Update()
    {
        if (counting)
        {
            countAge += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(countAge / countSeconds);
            float eased = 1f - (1f - t) * (1f - t);
            label.text = format(Mathf.RoundToInt(Mathf.Lerp(countFrom, countTo, eased)));
            if (t >= 1f)
            {
                counting = false;
            }

            return;
        }

        if (fullText == null)
        {
            return;
        }

        shown += Time.unscaledDeltaTime * charsPerSecond;
        int count = Mathf.Min(fullText.Length, Mathf.FloorToInt(shown));
        label.text = fullText.Substring(0, count);
        if (count >= fullText.Length)
        {
            fullText = null;
        }
    }
}
