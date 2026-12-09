using NUnit.Framework;
using UnityEngine;

public class GridPathfinderTests
{
    private static readonly string[] Ring =
    {
        "#####",
        "#...#",
        "#.#.#",
        "#...#",
        "#####",
    };

    private static bool Never(Cell cell) => false;

    [Test]
    public void Finds_the_shortest_way_around_a_wall()
    {
        var layout = new LevelLayout(Ring);
        var path = GridPathfinder.FindPath(layout, new Cell(1, 1), Never, cell => cell.Equals(new Cell(3, 3)));

        Assert.IsNotNull(path);
        Assert.AreEqual(4, path.Count);
        Assert.AreEqual(new Cell(3, 3), path[path.Count - 1]);
    }

    [Test]
    public void The_path_does_not_include_the_start_and_is_empty_when_already_there()
    {
        var layout = new LevelLayout(Ring);
        var path = GridPathfinder.FindPath(layout, new Cell(1, 1), Never, cell => cell.Equals(new Cell(1, 1)));

        Assert.IsNotNull(path);
        Assert.AreEqual(0, path.Count);
    }

    [Test]
    public void Returns_null_when_there_is_no_way()
    {
        var layout = new LevelLayout(new[] { "#####", "#.#.#", "#####" });
        Assert.IsNull(GridPathfinder.FindPath(layout, new Cell(1, 1), Never, cell => cell.Equals(new Cell(3, 1))));
    }

    [Test]
    public void Blocked_squares_are_not_used()
    {
        var layout = new LevelLayout(Ring);
        var path = GridPathfinder.FindPath(
            layout, new Cell(1, 1), cell => cell.Equals(new Cell(2, 1)), cell => cell.Equals(new Cell(3, 1)));

        Assert.IsNotNull(path);
        Assert.AreEqual(6, path.Count, "It has to go the long way round, below the wall.");
        CollectionAssert.DoesNotContain(path, new Cell(2, 1));
    }

    [Test]
    public void In_every_level_a_bot_can_walk_from_the_start_to_the_board_the_puzzle_room_and_the_contacts()
    {
        foreach (LevelData level in Resources.LoadAll<LevelData>("Levels"))
        {
            LevelLayout layout = level.Layout;
            Cell start = layout.CellsOf(LevelLayout.Start)[0];
            bool NotBoard(Cell c) => layout.At(c) == LevelLayout.Board;

            Assert.IsNotNull(
                GridPathfinder.FindPath(layout, start, NotBoard, c => layout.At(c) == LevelLayout.Room),
                level.displayName + ": no way to the puzzle room");

            Assert.IsNotNull(
                GridPathfinder.FindPath(layout, start, NotBoard,
                    c => layout.At(c) != LevelLayout.Board && NextTo(layout, c, LevelLayout.Board)),
                level.displayName + ": no way to the job board");

            if (layout.CellsOf(LevelLayout.ContactZone).Count > 0)
            {
                Assert.IsNotNull(
                    GridPathfinder.FindPath(layout, start, NotBoard, c => layout.At(c) == LevelLayout.ContactZone),
                    level.displayName + ": no way to the contacts");
            }
        }
    }

    private static bool NextTo(LevelLayout layout, Cell cell, char symbol)
    {
        foreach (Cell d in new[] { new Cell(1, 0), new Cell(-1, 0), new Cell(0, 1), new Cell(0, -1) })
        {
            var n = new Cell(cell.x + d.x, cell.y + d.y);
            if (layout.IsInside(n) && layout.At(n) == symbol)
            {
                return true;
            }
        }

        return false;
    }
}
