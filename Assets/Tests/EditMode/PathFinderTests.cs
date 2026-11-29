using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the BFS path search, on small maps that are written here as text.</summary>
public class PathFinderTests
{
    /// <summary>Builds a map from text rows. '.' is floor and '#' is wall. The first row is the top of the map.</summary>
    private static TunnelMap MapFrom(params string[] rows)
    {
        // TunnelMap never digs its border, so the text is placed one cell inside a larger map.
        var map = new TunnelMap(rows[0].Length + 2, rows.Length + 2);
        for (int row = 0; row < rows.Length; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '.')
                {
                    map.Dig(Cell(column, row, rows.Length));
                }
            }
        }
        return map;
    }

    /// <summary>The map cell of a text column and row. Rows go down in the text but up in the map, so the row is flipped.</summary>
    private static Vector2Int Cell(int column, int row, int rowCount)
    {
        return new Vector2Int(column + 1, rowCount - row);
    }

    [Test]
    public void PathInAStraightCorridorVisitsEveryCell()
    {
        TunnelMap map = MapFrom(".....");

        List<Vector2Int> path = PathFinder.FindPath(map, Cell(0, 0, 1), Cell(4, 0, 1));

        Assert.AreEqual(5, path.Count);
        Assert.AreEqual(Cell(0, 0, 1), path[0]);
        Assert.AreEqual(Cell(4, 0, 1), path[4]);
    }

    [Test]
    public void PathGoesAroundAWall()
    {
        TunnelMap map = MapFrom(
            "...",
            ".#.",
            ".#.");
        Vector2Int start = Cell(0, 2, 3);
        Vector2Int goal = Cell(2, 2, 3);

        List<Vector2Int> path = PathFinder.FindPath(map, start, goal);

        // Up two cells, right two cells, down two cells: 7 cells with the start.
        Assert.AreEqual(7, path.Count);
        foreach (Vector2Int cell in path)
        {
            Assert.IsTrue(map.IsFloor(cell), "the path walks through the wall at " + cell);
        }
    }

    [Test]
    public void PathIsTheShortestOfTwoWays()
    {
        // The way through the top row is longer than the way through the bottom row.
        TunnelMap map = MapFrom(
            ".....",
            ".###.",
            ".###.",
            "..#..",
            ".....");
        Vector2Int start = Cell(0, 3, 5);
        Vector2Int goal = Cell(4, 3, 5);

        List<Vector2Int> path = PathFinder.FindPath(map, start, goal);

        // Down one, right four, up one: 7 cells with the start.
        Assert.AreEqual(7, path.Count);
    }

    [Test]
    public void EveryStepOfAPathIsToANeighborCell()
    {
        TunnelMap map = MapFrom(
            "....",
            ".##.",
            "....");

        List<Vector2Int> path = PathFinder.FindPath(map, Cell(0, 2, 3), Cell(3, 0, 3));

        for (int i = 1; i < path.Count; i++)
        {
            Vector2Int step = path[i] - path[i - 1];
            Assert.AreEqual(1, Mathf.Abs(step.x) + Mathf.Abs(step.y), "step " + i + " is not to a neighbor (or is diagonal)");
        }
    }

    [Test]
    public void NoPathWhenAWallCutsTheMap()
    {
        TunnelMap map = MapFrom(".#.");

        List<Vector2Int> path = PathFinder.FindPath(map, Cell(0, 0, 1), Cell(2, 0, 1));

        Assert.IsEmpty(path);
    }

    [Test]
    public void NoPathToAWallCell()
    {
        TunnelMap map = MapFrom("..#");

        Assert.IsEmpty(PathFinder.FindPath(map, Cell(0, 0, 1), Cell(2, 0, 1)));
        Assert.IsEmpty(PathFinder.FindPath(map, Cell(2, 0, 1), Cell(0, 0, 1)));
    }

    [Test]
    public void PathToTheSameCellIsOnlyThatCell()
    {
        TunnelMap map = MapFrom("...");

        List<Vector2Int> path = PathFinder.FindPath(map, Cell(1, 0, 1), Cell(1, 0, 1));

        Assert.AreEqual(1, path.Count);
        Assert.AreEqual(Cell(1, 0, 1), path[0]);
    }

    [Test]
    public void StepsFromCountsTheWalkAndNotTheStraightLine()
    {
        TunnelMap map = MapFrom(
            "...",
            ".#.",
            ".#.");

        Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, Cell(0, 2, 3));

        Assert.AreEqual(0, steps[Cell(0, 2, 3)]);
        // The cell is two cells to the right, but the walk around the wall is six steps.
        Assert.AreEqual(6, steps[Cell(2, 2, 3)]);
    }

    [Test]
    public void StepsFromLeavesOutCellsThatCanNotBeReached()
    {
        TunnelMap map = MapFrom(".#.");

        Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, Cell(0, 0, 1));

        Assert.IsFalse(steps.ContainsKey(Cell(2, 0, 1)));
        Assert.IsFalse(steps.ContainsKey(Cell(1, 0, 1)));
    }
}
