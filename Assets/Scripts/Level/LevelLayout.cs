using System;
using System.Collections.Generic;
using UnityEngine;

// One square of the map: column x (from the left) and row y (from the top).
public readonly struct Cell : IEquatable<Cell>
{
    public readonly int x;
    public readonly int y;

    public Cell(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool Equals(Cell other)
    {
        return x == other.x && y == other.y;
    }

    public override bool Equals(object obj)
    {
        return obj is Cell other && Equals(other);
    }

    public override int GetHashCode()
    {
        return x * 7919 + y;
    }
}

// A level map written as lines of text, one character per square. It knows nothing about Unity scenes,
// so it can be tested without playing the game. The symbols are:
//   #  wall            .  city floor        ,  puzzle-room floor
//   P  player start    J  job board         i  interview-room floor
//   c  a place where a contact can stand (each contact of the level stands on one of them)
//   d  place where distractions appear
public class LevelLayout
{
    public const char Wall = '#';
    public const char City = '.';
    public const char Room = ',';
    public const char Start = 'P';
    public const char Board = 'J';
    public const char ContactZone = 'c';
    public const char DistractionZone = 'd';
    public const char InterviewRoom = 'i';

    private const string KnownSymbols = "#.,PJcdi";

    // Spawn areas stay this far from the edge of the zone, so nothing appears inside a wall.
    private const float SpawnMargin = 0.5f;

    private static readonly Cell[] Steps = { new Cell(1, 0), new Cell(-1, 0), new Cell(0, 1), new Cell(0, -1) };

    private readonly char[,] cells;

    public LevelLayout(string[] rows)
    {
        if (rows == null || rows.Length == 0)
        {
            throw new ArgumentException("A level needs at least one row.");
        }

        Width = rows[0].Length;
        Height = rows.Length;
        cells = new char[Width, Height];

        for (int y = 0; y < Height; y++)
        {
            if (rows[y].Length != Width)
            {
                throw new ArgumentException("Row " + y + " has " + rows[y].Length + " squares, but row 0 has " + Width + ".");
            }

            for (int x = 0; x < Width; x++)
            {
                char symbol = rows[y][x];
                if (KnownSymbols.IndexOf(symbol) < 0)
                {
                    throw new ArgumentException("Unknown symbol '" + symbol + "' at column " + x + ", row " + y + ".");
                }

                cells[x, y] = symbol;
            }
        }
    }

    public int Width { get; }

    public int Height { get; }

    public char At(Cell cell)
    {
        return cells[cell.x, cell.y];
    }

    public bool IsInside(Cell cell)
    {
        return cell.x >= 0 && cell.y >= 0 && cell.x < Width && cell.y < Height;
    }

    public bool IsWalkable(Cell cell)
    {
        return IsInside(cell) && At(cell) != Wall;
    }

    // The square that a point of the world is in (the opposite of CellCenter).
    public Cell CellAt(Vector2 world)
    {
        return new Cell(Mathf.FloorToInt(world.x + Width / 2f), Mathf.FloorToInt(Height / 2f - world.y));
    }

    // A point of the world as a position on the map: 0 to 1 from the left and 0 to 1 from the bottom.
    public Vector2 ToNormalized(Vector2 world)
    {
        return new Vector2((world.x + Width / 2f) / Width, (world.y + Height / 2f) / Height);
    }

    // The middle of a square in world units. The map is centred on (0, 0) and one square is one unit.
    public Vector2 CellCenter(Cell cell)
    {
        return new Vector2(cell.x - Width / 2f + 0.5f, Height / 2f - cell.y - 0.5f);
    }

    public List<Cell> CellsOf(char symbol)
    {
        var result = new List<Cell>();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (cells[x, y] == symbol)
                {
                    result.Add(new Cell(x, y));
                }
            }
        }

        return result;
    }

    // The world rectangle that covers all squares with this symbol. False when there is none.
    public bool TryGetBounds(char symbol, out Vector2 min, out Vector2 max)
    {
        List<Cell> found = CellsOf(symbol);
        min = Vector2.zero;
        max = Vector2.zero;
        if (found.Count == 0)
        {
            return false;
        }

        min = new Vector2(float.MaxValue, float.MaxValue);
        max = new Vector2(float.MinValue, float.MinValue);
        foreach (Cell cell in found)
        {
            Vector2 center = CellCenter(cell);
            min = Vector2.Min(min, center - Vector2.one * 0.5f);
            max = Vector2.Max(max, center + Vector2.one * 0.5f);
        }

        return true;
    }

    // Same as TryGetBounds, but smaller by the margin: the area where it is safe to spawn.
    public bool TryGetSpawnArea(char symbol, out Vector2 min, out Vector2 max)
    {
        if (!TryGetBounds(symbol, out min, out max))
        {
            return false;
        }

        min += Vector2.one * SpawnMargin;
        max -= Vector2.one * SpawnMargin;
        return true;
    }

    // Breadth-first search: every square the player can walk to from here (walls block, doors do not).
    public HashSet<Cell> ReachableFrom(Cell from)
    {
        var seen = new HashSet<Cell>();
        if (!IsWalkable(from))
        {
            return seen;
        }

        var queue = new Queue<Cell>();
        queue.Enqueue(from);
        seen.Add(from);
        while (queue.Count > 0)
        {
            Cell current = queue.Dequeue();
            foreach (Cell step in Steps)
            {
                var next = new Cell(current.x + step.x, current.y + step.y);
                if (IsWalkable(next) && seen.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return seen;
    }

    // Returns null when the map can be played, or a sentence that says what is wrong.
    public string Validate()
    {
        List<Cell> starts = CellsOf(Start);
        if (starts.Count != 1)
        {
            return "The map needs exactly one player start 'P', but it has " + starts.Count + ".";
        }

        if (CellsOf(Board).Count == 0)
        {
            return "The map needs a job board 'J'.";
        }

        if (CellsOf(Room).Count == 0)
        {
            return "The map needs a puzzle room ','.";
        }

        HashSet<Cell> reachable = ReachableFrom(starts[0]);
        foreach (char symbol in new[] { Board, Room, InterviewRoom, ContactZone })
        {
            foreach (Cell cell in CellsOf(symbol))
            {
                if (!reachable.Contains(cell))
                {
                    return "The square '" + symbol + "' at column " + cell.x + ", row " + cell.y + " cannot be reached from the start.";
                }
            }
        }

        for (int i = 0; i < Width; i++)
        {
            if (At(new Cell(i, 0)) != Wall || At(new Cell(i, Height - 1)) != Wall)
            {
                return "The top and bottom rows must be walls, so the player cannot leave the map.";
            }
        }

        for (int i = 0; i < Height; i++)
        {
            if (At(new Cell(0, i)) != Wall || At(new Cell(Width - 1, i)) != Wall)
            {
                return "The first and last columns must be walls, so the player cannot leave the map.";
            }
        }

        return null;
    }
}
