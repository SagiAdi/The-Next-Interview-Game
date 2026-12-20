using System;
using NUnit.Framework;
using UnityEngine;

public class LevelLayoutTests
{
    // A small valid map: a city on the left, a puzzle room on the right, a door between them.
    private static readonly string[] SmallMap =
    {
        "#######",
        "#c..,,#",
        "#P..,,#",
        "#J#.,,#",
        "#######",
    };

    [Test]
    public void Parses_size_and_symbols()
    {
        var layout = new LevelLayout(SmallMap);

        Assert.AreEqual(7, layout.Width);
        Assert.AreEqual(5, layout.Height);
        Assert.AreEqual(LevelLayout.Start, layout.At(new Cell(1, 2)));
        Assert.AreEqual(6, layout.CellsOf(LevelLayout.Room).Count);
    }

    [Test]
    public void Rejects_rows_of_different_length()
    {
        Assert.Throws<ArgumentException>(() => new LevelLayout(new[] { "###", "##" }));
    }

    [Test]
    public void Rejects_unknown_symbols()
    {
        Assert.Throws<ArgumentException>(() => new LevelLayout(new[] { "#x#" }));
    }

    [Test]
    public void Rejects_an_empty_map()
    {
        Assert.Throws<ArgumentException>(() => new LevelLayout(new string[0]));
    }

    [Test]
    public void Cell_centers_are_centred_on_the_origin()
    {
        var layout = new LevelLayout(SmallMap);

        // 7 columns: column 3 is the middle one. 5 rows: row 2 is the middle one.
        Assert.AreEqual(Vector2.zero, layout.CellCenter(new Cell(3, 2)));
        Assert.AreEqual(new Vector2(-3f, 2f), layout.CellCenter(new Cell(0, 0)));
    }

    [Test]
    public void Bounds_cover_all_squares_of_a_symbol()
    {
        var layout = new LevelLayout(SmallMap);

        Assert.IsTrue(layout.TryGetBounds(LevelLayout.Room, out Vector2 min, out Vector2 max));
        Assert.AreEqual(new Vector2(0.5f, -1.5f), min);
        Assert.AreEqual(new Vector2(2.5f, 1.5f), max);
    }

    [Test]
    public void Spawn_area_is_smaller_than_the_bounds()
    {
        var layout = new LevelLayout(SmallMap);

        layout.TryGetBounds(LevelLayout.Room, out Vector2 min, out Vector2 max);
        Assert.IsTrue(layout.TryGetSpawnArea(LevelLayout.Room, out Vector2 spawnMin, out Vector2 spawnMax));
        Assert.AreEqual(min + Vector2.one * 0.5f, spawnMin);
        Assert.AreEqual(max - Vector2.one * 0.5f, spawnMax);
    }

    [Test]
    public void A_missing_symbol_has_no_bounds()
    {
        var layout = new LevelLayout(SmallMap);

        Assert.IsFalse(layout.TryGetBounds(LevelLayout.DistractionZone, out _, out _));
    }

    [Test]
    public void Walls_are_not_walkable_and_outside_is_not_walkable()
    {
        var layout = new LevelLayout(SmallMap);

        Assert.IsFalse(layout.IsWalkable(new Cell(0, 0)));
        Assert.IsFalse(layout.IsWalkable(new Cell(-1, 2)));
        Assert.IsTrue(layout.IsWalkable(new Cell(2, 2)));
    }

    [Test]
    public void Reachable_squares_do_not_include_walls()
    {
        var layout = new LevelLayout(SmallMap);

        var reachable = layout.ReachableFrom(new Cell(1, 2));

        Assert.IsTrue(reachable.Contains(new Cell(5, 1)));
        Assert.IsFalse(reachable.Contains(new Cell(2, 3)));
    }

    [Test]
    public void A_wall_that_cuts_the_map_makes_it_invalid()
    {
        var layout = new LevelLayout(new[]
        {
            "#######",
            "#c#,,,#",
            "#P#,,,#",
            "#J#,,,#",
            "#######",
        });

        StringAssert.Contains("cannot be reached", layout.Validate());
    }

    [Test]
    public void A_valid_map_has_no_error()
    {
        Assert.IsNull(new LevelLayout(SmallMap).Validate());
    }

    [Test]
    public void Two_starts_make_the_map_invalid()
    {
        var layout = new LevelLayout(new[]
        {
            "#####",
            "#PP,#",
            "#J..#",
            "#####",
        });

        StringAssert.Contains("exactly one", layout.Validate());
    }

    [Test]
    public void A_map_with_an_open_edge_is_invalid()
    {
        var layout = new LevelLayout(new[]
        {
            "#####",
            "P.,.J",
            "#####",
        });

        StringAssert.Contains("walls", layout.Validate());
    }

    [Test]
    public void A_map_without_a_job_board_is_invalid()
    {
        var layout = new LevelLayout(new[]
        {
            "#####",
            "#P,.#",
            "#####",
        });

        StringAssert.Contains("job board", layout.Validate());
    }

    [Test]
    public void The_interview_room_is_a_symbol_of_its_own_and_must_be_reachable()
    {
        var layout = new LevelLayout(new[]
        {
            "#######",
            "#P.,,J#",
            "#.#####",
            "#..ii##",
            "#######",
        });

        Assert.AreEqual(2, layout.CellsOf(LevelLayout.InterviewRoom).Count);
        Assert.IsNull(layout.Validate());

        var cutOff = new LevelLayout(new[]
        {
            "#######",
            "#P.,,J#",
            "#######",
            "#.ii###",
            "#######",
        });

        StringAssert.Contains("cannot be reached", cutOff.Validate());
    }

    [Test]
    public void A_point_of_the_world_is_turned_back_into_its_square()
    {
        var layout = new LevelLayout(SmallMap);

        foreach (var cell in new[] { new Cell(0, 0), new Cell(3, 2), new Cell(6, 4), new Cell(2, 3) })
        {
            Assert.AreEqual(cell, layout.CellAt(layout.CellCenter(cell)));
        }

        // A little off the middle is still the same square.
        Assert.AreEqual(new Cell(3, 2), layout.CellAt(new Vector2(0.45f, -0.45f)));
    }

    [Test]
    public void The_map_position_goes_from_zero_to_one()
    {
        var layout = new LevelLayout(SmallMap);

        Assert.AreEqual(new Vector2(0.5f, 0.5f), layout.ToNormalized(Vector2.zero));
        Assert.AreEqual(new Vector2(0f, 0f), layout.ToNormalized(new Vector2(-3.5f, -2.5f)));
        Assert.AreEqual(new Vector2(1f, 1f), layout.ToNormalized(new Vector2(3.5f, 2.5f)));
    }
}
