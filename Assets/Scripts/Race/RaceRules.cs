using System.Collections.Generic;

public enum RaceResult
{
    // Nobody won yet.
    Open,
    First,
    Second,
    Draw,
}

// The rules of the race, without any network code, so they can be tested.
public static class RaceRules
{
    // The first player whose salary reaches the goal wins. When the time is up the higher salary wins,
    // then the player with more unused projects.
    public static RaceResult Decide(int firstSalary, int secondSalary, int firstProjects, int secondProjects, int goal, bool timeUp)
    {
        bool firstReached = firstSalary >= goal;
        bool secondReached = secondSalary >= goal;
        if (!timeUp && !firstReached && !secondReached)
        {
            return RaceResult.Open;
        }

        if (firstSalary != secondSalary)
        {
            return firstSalary > secondSalary ? RaceResult.First : RaceResult.Second;
        }

        if (firstProjects != secondProjects)
        {
            return firstProjects > secondProjects ? RaceResult.First : RaceResult.Second;
        }

        return RaceResult.Draw;
    }

    // The squares of the puzzle room where a puzzle can stand: not next to a doorway, so a puzzle never blocks the way.
    public static List<Cell> PuzzleCells(LevelLayout layout)
    {
        var cells = new List<Cell>();
        foreach (Cell cell in layout.CellsOf(LevelLayout.Room))
        {
            bool free = true;
            for (int dy = -1; dy <= 1 && free; dy++)
            {
                for (int dx = -1; dx <= 1 && free; dx++)
                {
                    char symbol = layout.At(new Cell(cell.x + dx, cell.y + dy));
                    free = symbol == LevelLayout.Room;
                }
            }

            if (free)
            {
                cells.Add(cell);
            }
        }

        return cells;
    }

    // Two puzzles need at least one empty square between them.
    public static bool IsFarFromAll(Cell cell, IEnumerable<Cell> others)
    {
        foreach (Cell other in others)
        {
            if (System.Math.Abs(cell.x - other.x) <= 1 && System.Math.Abs(cell.y - other.y) <= 1)
            {
                return false;
            }
        }

        return true;
    }
}
