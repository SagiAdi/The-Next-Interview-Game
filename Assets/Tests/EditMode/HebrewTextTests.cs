using NUnit.Framework;
using UnityEngine;

// The order in which the letters of a Hebrew text are drawn. In these tests every letter is one unit wide.
public class HebrewTextTests
{
    private static string Layout(string text, float width = 1000f)
    {
        return HebrewText.Layout(text, width, part => part.Length);
    }

    [Test]
    public void Hebrew_is_drawn_backwards()
    {
        Assert.AreEqual("םלוע םולש", Layout("שלום עולם"));
    }

    [Test]
    public void English_is_not_changed()
    {
        Assert.AreEqual("I built 3 games (in C#).", Layout("I built 3 games (in C#)."));
    }

    [Test]
    public void English_words_and_numbers_inside_hebrew_keep_their_direction()
    {
        Assert.AreEqual("םישדוח 12 ךותב Unity Engine יתדמל", Layout("למדתי Unity Engine בתוך 12 חודשים"));
    }

    [Test]
    public void A_dot_at_the_end_is_on_the_left_and_brackets_are_turned()
    {
        Assert.AreEqual(".(בוט) םולש", Layout("שלום (טוב)."));
    }

    [Test]
    public void A_hebrew_word_inside_english_is_turned_alone()
    {
        Assert.AreEqual("My name is איגש and I code", Layout("My name is שגיא and I code"));
    }

    [Test]
    public void Lines_are_broken_before_the_letters_are_turned()
    {
        Assert.AreEqual("תחא\nםיתש\nשולש", Layout("אחת שתים שלוש", 5f));
    }

    [Test]
    public void A_word_that_is_wider_than_the_line_is_cut()
    {
        Assert.AreEqual("בבא\nגגג\nד", Layout("אבבגגגד", 3f));
    }

    [Test]
    public void The_direction_is_the_direction_of_the_first_letter()
    {
        Assert.IsTrue(HebrewText.IsHebrew("3 שנים ב-Unity"));
        Assert.IsFalse(HebrewText.IsHebrew("Unity זה כיף"));
        Assert.IsFalse(HebrewText.IsHebrew("123 ..."));
    }

    [Test]
    public void The_font_of_the_game_has_hebrew_letters()
    {
        var font = Resources.Load<Font>("Fonts/Arimo-Regular");

        Assert.IsNotNull(font);
        Assert.IsTrue(font.HasCharacter('ש'));
        Assert.IsTrue(font.HasCharacter('A'));
    }
}
