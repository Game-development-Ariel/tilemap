using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The map of one tunnel level, as a grid of cells. Every cell is floor or wall.
/// It is plain data with no Unity objects, so the generator, the path finder and the tests can all use it.
/// </summary>
public class TunnelMap
{
    // The outer ring of cells always stays wall, so the tunnel is closed on every side.
    private const int BorderThickness = 1;

    private readonly bool[,] isFloor;
    private readonly List<RectInt> rooms = new List<RectInt>();

    public int Width { get; }
    public int Height { get; }

    /// <summary>The rooms, in the order they were dug. Room 0 is the hero's cell.</summary>
    public IReadOnlyList<RectInt> Rooms => rooms;

    /// <summary>A new map is all wall. The generator digs the floor into it.</summary>
    public TunnelMap(int width, int height)
    {
        Width = width;
        Height = height;
        isFloor = new bool[width, height];
    }

    /// <summary>True if the cell is on the map at all.</summary>
    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
    }

    /// <summary>True if someone can stand on the cell. Everything outside the map counts as wall.</summary>
    public bool IsFloor(Vector2Int cell)
    {
        return IsInside(cell) && isFloor[cell.x, cell.y];
    }

    /// <summary>Turns one cell into floor. A cell on the border is left as wall.</summary>
    public void Dig(Vector2Int cell)
    {
        bool onBorder = cell.x < BorderThickness || cell.x >= Width - BorderThickness
            || cell.y < BorderThickness || cell.y >= Height - BorderThickness;
        if (!onBorder)
        {
            isFloor[cell.x, cell.y] = true;
        }
    }

    /// <summary>Turns a whole rectangle into floor and remembers it as a room.</summary>
    public void DigRoom(RectInt room)
    {
        foreach (Vector2Int cell in room.allPositionsWithin)
        {
            Dig(cell);
        }
        rooms.Add(room);
    }

    /// <summary>The middle cell of a room.</summary>
    public static Vector2Int CenterOf(RectInt room)
    {
        return new Vector2Int(room.xMin + room.width / 2, room.yMin + room.height / 2);
    }
}
