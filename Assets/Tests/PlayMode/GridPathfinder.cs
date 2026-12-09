using System;
using System.Collections.Generic;

// Breadth-first search on the squares of a level map. It finds the shortest way over squares
// that are not walls (and not blocked by the caller). Moves are up, down, left, right.
public static class GridPathfinder
{
    private static readonly Cell[] Steps = { new Cell(1, 0), new Cell(-1, 0), new Cell(0, 1), new Cell(0, -1) };

    // The squares to walk through, in order, without the start square. An empty list means "you are there".
    // Null means there is no way.
    public static List<Cell> FindPath(LevelLayout layout, Cell start, Func<Cell, bool> isBlocked, Func<Cell, bool> isGoal)
    {
        var parent = new Dictionary<Cell, Cell> { [start] = start };
        var queue = new Queue<Cell>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            Cell current = queue.Dequeue();
            if (isGoal(current))
            {
                return Rebuild(parent, start, current);
            }

            foreach (Cell step in Steps)
            {
                var next = new Cell(current.x + step.x, current.y + step.y);
                if (!layout.IsWalkable(next) || parent.ContainsKey(next) || isBlocked(next))
                {
                    continue;
                }

                parent[next] = current;
                queue.Enqueue(next);
            }
        }

        return null;
    }

    private static List<Cell> Rebuild(Dictionary<Cell, Cell> parent, Cell start, Cell goal)
    {
        var path = new List<Cell>();
        Cell current = goal;
        while (!current.Equals(start))
        {
            path.Add(current);
            current = parent[current];
        }

        path.Reverse();
        return path;
    }
}
