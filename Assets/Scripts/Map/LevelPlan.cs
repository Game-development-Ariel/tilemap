using System.Collections.Generic;
using UnityEngine;

/// <summary>Where everything of one level goes, in map cells. LevelPlanner fills it and LevelPlacer reads it.</summary>
public class LevelPlan
{
    /// <summary>Where the hero wakes up, and where he is brought back when he is caught.</summary>
    public Vector2Int PlayerStart;

    /// <summary>The left half of the mattress. The right half is one cell to the right.</summary>
    public Vector2Int Mattress;

    public Vector2Int Bottle;

    /// <summary>The cells the guard walks between, in order. After the last one he goes back to the first.</summary>
    public readonly List<Vector2Int> GuardRoute = new List<Vector2Int>();

    /// <summary>The place in GuardRoute where the first guard starts: the room of the water, far from the hero.</summary>
    public int GuardStartIndex;

    public readonly List<Vector2Int> Pages = new List<Vector2Int>();

    /// <summary>One weak bulb in the middle of every room.</summary>
    public readonly List<Vector2Int> Bulbs = new List<Vector2Int>();
}
