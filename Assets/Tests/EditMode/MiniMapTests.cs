using NUnit.Framework;
using UnityEngine;

public class MiniMapTests
{
    private static readonly string[] Map =
    {
        "#####",
        "#PdJ#",
        "#c,i#",
        "#####",
    };

    // A texture stores 8 bits per channel, so colors are compared to within one step.
    private static void AssertSame(Color expected, Color actual, string message = null)
    {
        const float oneStep = 0.01f; // a little more than 1/255
        Assert.AreEqual(expected.r, actual.r, oneStep, message);
        Assert.AreEqual(expected.g, actual.g, oneStep, message);
        Assert.AreEqual(expected.b, actual.b, oneStep, message);
    }

    [Test]
    public void The_texture_has_one_pixel_per_square_and_the_top_row_of_the_map_is_at_the_top()
    {
        var layout = new LevelLayout(Map);
        Texture2D texture = MiniMap.BuildTexture(layout);

        Assert.AreEqual(5, texture.width);
        Assert.AreEqual(4, texture.height);

        // Row 0 of a texture is the bottom: the wall row at the bottom of the map is the first one.
        AssertSame(MiniMap.ColorOf(LevelLayout.Wall), texture.GetPixel(2, 0));
        AssertSame(MiniMap.ColorOf(LevelLayout.Room), texture.GetPixel(2, 1));
        AssertSame(MiniMap.ColorOf(LevelLayout.Board), texture.GetPixel(3, 2));
        Object.DestroyImmediate(texture);
    }

    [Test]
    public void The_places_of_people_and_distractions_look_like_the_city_so_they_give_nothing_away()
    {
        var layout = new LevelLayout(Map);
        Texture2D texture = MiniMap.BuildTexture(layout);

        Color city = MiniMap.ColorOf(LevelLayout.City);
        Assert.AreEqual(city, MiniMap.ColorOf(LevelLayout.ContactZone));
        Assert.AreEqual(city, MiniMap.ColorOf(LevelLayout.DistractionZone));
        AssertSame(city, texture.GetPixel(1, 1), "the square of a contact");
        AssertSame(city, texture.GetPixel(2, 2), "the square of a distraction");
        Object.DestroyImmediate(texture);
    }

    [Test]
    public void The_interview_room_has_its_own_color()
    {
        Assert.AreNotEqual(MiniMap.ColorOf(LevelLayout.InterviewRoom), MiniMap.ColorOf(LevelLayout.Room));
        Assert.AreNotEqual(MiniMap.ColorOf(LevelLayout.InterviewRoom), MiniMap.ColorOf(LevelLayout.City));
    }
}
