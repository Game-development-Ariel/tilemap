using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds the shortest way between two cells of the tunnel, with breadth-first search (BFS).
/// BFS visits the cells in rings around the start: first the cells one step away, then two steps away, and so on.
/// So the first time it reaches a cell, it got there by a shortest way.
/// Walking is in four directions only (no diagonals), so nobody cuts through the corner of a wall.
/// </summary>
public static class PathFinder
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left,
    };

    /// <summary>
    /// The shortest way from start to goal, as a list of cells that begins with start and ends with goal.
    /// The list is empty when there is no way, or when one of the two cells is a wall.
    /// </summary>
    public static List<Vector2Int> FindPath(TunnelMap map, Vector2Int start, Vector2Int goal)
    {
        var path = new List<Vector2Int>();
        if (!map.IsFloor(start) || !map.IsFloor(goal))
        {
            return path;
        }

        // For every cell the search reached: the cell it came from.
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var waiting = new Queue<Vector2Int>();
        cameFrom[start] = start;
        waiting.Enqueue(start);

        while (waiting.Count > 0)
        {
            Vector2Int cell = waiting.Dequeue();
            if (cell == goal)
            {
                break;
            }
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;
                if (map.IsFloor(next) && !cameFrom.ContainsKey(next))
                {
                    cameFrom[next] = cell;
                    waiting.Enqueue(next);
                }
            }
        }

        if (!cameFrom.ContainsKey(goal))
        {
            return path; // The search ended without reaching the goal.
        }

        // Walk back from the goal to the start through "came from", then turn the list around.
        for (Vector2Int cell = goal; cell != start; cell = cameFrom[cell])
        {
            path.Add(cell);
        }
        path.Add(start);
        path.Reverse();
        return path;
    }

    /// <summary>
    /// How many steps every reachable cell is from the start. A cell that can't be reached is not in the result.
    /// The level planner uses it to put the water in the room that is farthest from the hero's cell.
    /// </summary>
    public static Dictionary<Vector2Int, int> StepsFrom(TunnelMap map, Vector2Int start)
    {
        var steps = new Dictionary<Vector2Int, int>();
        if (!map.IsFloor(start))
        {
            return steps;
        }

        var waiting = new Queue<Vector2Int>();
        steps[start] = 0;
        waiting.Enqueue(start);
        while (waiting.Count > 0)
        {
            Vector2Int cell = waiting.Dequeue();
            foreach (Vector2Int direction in Directions)
            {
                Vector2Int next = cell + direction;
                if (map.IsFloor(next) && !steps.ContainsKey(next))
                {
                    steps[next] = steps[cell] + 1;
                    waiting.Enqueue(next);
                }
            }
        }
        return steps;
    }
}
