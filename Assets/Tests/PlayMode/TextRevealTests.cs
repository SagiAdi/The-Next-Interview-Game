using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

// A typing animation that is still running must never write over a text that is shown after it.
// This was a real bug: the interview screen showed "Evaluating..." instead of the reason when an answer was too short.
public class TextRevealTests
{
    [UnityTest]
    public IEnumerator A_shown_text_is_not_overwritten_by_an_older_animation()
    {
        var go = new GameObject("Label", typeof(Text));
        Text label = go.GetComponent<Text>();

        TextReveal.Of(label).Type("Evaluating...", 20f);
        TextReveal.Of(label).Show("Write a full sentence or two so we can evaluate you.");
        yield return null;
        yield return null;

        Assert.AreEqual("Write a full sentence or two so we can evaluate you.", label.text);
        Object.Destroy(go);
    }

    [UnityTest]
    public IEnumerator A_number_that_counts_stops_when_a_text_is_shown()
    {
        var go = new GameObject("Label", typeof(Text));
        Text label = go.GetComponent<Text>();

        TextReveal.Of(label).Count(0, 100, 5f, value => "Score " + value);
        TextReveal.Of(label).Show("Done");
        yield return null;
        yield return null;

        Assert.AreEqual("Done", label.text);
        Object.Destroy(go);
    }
}
