using UnityEngine;
using UnityEngine.UI;

// Shows Hebrew in an input field in the right direction. The field itself keeps the text as it was typed.
// While the text has Hebrew letters, the letters of the field are hidden, and a second label over them draws the text
// from right to left, with a mark where the next letter will be written.
[RequireComponent(typeof(InputField))]
public class HebrewInput : MonoBehaviour
{
    private const string CaretMark = "|";

    private InputField field;
    private Text label;
    private Color textColor;
    private Color selectionColor;
    private string shownText = "";
    private int shownCaret = -1;

    private void Awake()
    {
        field = GetComponent<InputField>();
        Text original = field.textComponent;
        textColor = original.color;
        selectionColor = field.selectionColor;
        RectTransform rect = original.rectTransform;
        label = UIBuilder.CreateText(transform, "", original.fontSize, rect.anchoredPosition, rect.sizeDelta, TextAnchor.UpperRight);
        label.color = textColor;
        label.horizontalOverflow = HorizontalWrapMode.Overflow; // the lines are already broken
        label.enabled = false;
        field.customCaretColor = true;
        field.caretColor = textColor;
    }

    private void LateUpdate()
    {
        string text = field.text;
        int caret = field.isFocused ? Mathf.Clamp(field.caretPosition, 0, text.Length) : -1;
        if (text == shownText && caret == shownCaret)
        {
            return;
        }

        shownText = text;
        shownCaret = caret;

        bool hebrew = HebrewText.HasHebrew(text);
        label.enabled = hebrew;
        field.textComponent.color = hebrew ? Color.clear : textColor;
        field.caretColor = hebrew ? Color.clear : textColor;
        field.selectionColor = hebrew ? Color.clear : selectionColor;
        if (hebrew)
        {
            label.alignment = HebrewText.IsHebrew(text) ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            label.text = LastLines(HebrewText.Layout(caret < 0 ? text : text.Insert(caret, CaretMark), label));
        }
    }

    // A long answer has more lines than the field. The player writes at the end, so the end is shown.
    private string LastLines(string text)
    {
        int max = Mathf.Max(1, Mathf.FloorToInt(label.rectTransform.rect.height / (label.fontSize * 1.15f)));
        string[] lines = text.Split('\n');
        return lines.Length <= max ? text : string.Join("\n", lines, lines.Length - max, max);
    }
}
