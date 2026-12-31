using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// The Text of Unity draws every letter from left to right, so Hebrew comes out backwards.
// This class breaks a text into lines and puts the letters of every line in the order in which they should be drawn.
// Words in English and numbers inside a Hebrew line keep their own direction.
public static class HebrewText
{
    private const char FirstLetter = '\u0590';
    private const char LastLetter = '\u05FF';
    private const float SafeWidth = 0.97f; // a little room, so the label does not break the lines once more

    // True when the first letter of the text is a Hebrew letter: the text is then written from right to left.
    public static bool IsHebrew(string text)
    {
        foreach (char c in text)
        {
            if (IsHebrewLetter(c))
            {
                return true;
            }

            if (char.IsLetter(c))
            {
                return false;
            }
        }

        return false;
    }

    public static bool HasHebrew(string text)
    {
        foreach (char c in text)
        {
            if (IsHebrewLetter(c))
            {
                return true;
            }
        }

        return false;
    }

    // The text as this label should show it. A text without Hebrew is not changed.
    public static string Layout(string text, Text label)
    {
        if (!HasHebrew(text))
        {
            return text;
        }

        TextGenerationSettings settings = label.GetGenerationSettings(Vector2.zero);
        float width = label.rectTransform.rect.width * SafeWidth;
        return Layout(text, width, part => label.cachedTextGeneratorForLayout.GetPreferredWidth(part, settings) / label.pixelsPerUnit);
    }

    public static string Layout(string text, float width, System.Func<string, float> measure)
    {
        bool rightToLeft = IsHebrew(text);
        var result = new StringBuilder();
        foreach (string paragraph in text.Replace("\r", "").Split('\n'))
        {
            foreach (string line in BreakLines(paragraph, width, measure))
            {
                if (result.Length > 0)
                {
                    result.Append('\n');
                }

                result.Append(DrawOrder(line, rightToLeft));
            }
        }

        return result.ToString();
    }

    // The letters of one line in the order in which they are drawn, from left to right.
    public static string DrawOrder(string line, bool rightToLeft)
    {
        // Every letter gets a direction. A space or a mark between two letters of the same direction joins them,
        // and any other mark follows the direction of the whole text.
        var toLeft = new bool[line.Length];
        int previous = -1;
        for (int i = 0; i <= line.Length; i++)
        {
            bool isEnd = i == line.Length;
            if (!isEnd && !IsHebrewLetter(line[i]) && !char.IsLetterOrDigit(line[i]))
            {
                continue;
            }

            bool before = previous < 0 ? rightToLeft : toLeft[previous];
            bool after = isEnd ? rightToLeft : IsHebrewLetter(line[i]);
            for (int k = previous + 1; k < i; k++)
            {
                toLeft[k] = before == after ? before : rightToLeft;
            }

            if (!isEnd)
            {
                toLeft[i] = after;
                previous = i;
            }
        }

        var parts = new List<string>();
        int start = 0;
        for (int i = 1; i <= line.Length; i++)
        {
            if (i == line.Length || toLeft[i] != toLeft[start])
            {
                string part = line.Substring(start, i - start);
                parts.Add(toLeft[start] ? Reverse(part) : part);
                start = i;
            }
        }

        if (rightToLeft)
        {
            parts.Reverse();
        }

        return string.Concat(parts);
    }

    private static List<string> BreakLines(string paragraph, float width, System.Func<string, float> measure)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string next in paragraph.Split(' '))
        {
            string word = next;
            while (word.Length > 1 && measure(word) > width)
            {
                // One word that is wider than the whole line is cut.
                int length = word.Length - 1;
                while (length > 1 && measure(word.Substring(0, length)) > width)
                {
                    length--;
                }

                if (line.Length > 0)
                {
                    lines.Add(line);
                    line = "";
                }

                lines.Add(word.Substring(0, length));
                word = word.Substring(length);
            }

            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && measure(longer) > width)
            {
                lines.Add(line);
                line = word;
            }
            else
            {
                line = longer;
            }
        }

        lines.Add(line);
        return lines;
    }

    private static string Reverse(string text)
    {
        var reversed = new StringBuilder(text.Length);
        for (int i = text.Length - 1; i >= 0; i--)
        {
            reversed.Append(Mirror(text[i]));
        }

        return reversed.ToString();
    }

    private static char Mirror(char c)
    {
        switch (c)
        {
            case '(': return ')';
            case ')': return '(';
            case '[': return ']';
            case ']': return '[';
            case '<': return '>';
            case '>': return '<';
            default: return c;
        }
    }

    private static bool IsHebrewLetter(char c)
    {
        return c >= FirstLetter && c <= LastLetter;
    }
}
