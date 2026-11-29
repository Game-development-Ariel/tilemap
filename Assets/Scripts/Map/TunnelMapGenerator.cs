using UnityEngine;

/// <summary>
/// Builds a random tunnel: rooms in random places, and corridors between them.
/// The same seed always gives the same tunnel, which makes the result easy to test and to show again.
///
/// The algorithm:
/// 1. Dig rooms of random size in random places. A room that touches an older room is thrown away.
/// 2. Connect every room to the room dug before it with an L-shaped corridor. Now every room can be reached.
/// 3. Add a few more corridors between random rooms. They make loops, so the hero can go around the guard.
/// </summary>
public static class TunnelMapGenerator
{
    public static TunnelMap Generate(TunnelGenerationSettings settings, int seed)
    {
        var random = new System.Random(seed);
        var map = new TunnelMap(settings.width, settings.height);

        DigRooms(map, settings, random);
        ConnectEveryRoomToThePreviousOne(map, settings, random);
        AddLoops(map, settings, random);
        return map;
    }

    private static void DigRooms(TunnelMap map, TunnelGenerationSettings settings, System.Random random)
    {
        int tries = settings.roomCount * settings.triesPerRoom;
        for (int i = 0; i < tries && map.Rooms.Count < settings.roomCount; i++)
        {
            RectInt room = RandomRoom(settings, random);
            if (!TouchesAnotherRoom(map, room, settings.wallBetweenRooms))
            {
                map.DigRoom(room);
            }
        }
    }

    /// <summary>A room of random size, somewhere inside the border of the map.</summary>
    private static RectInt RandomRoom(TunnelGenerationSettings settings, System.Random random)
    {
        // Next(a, b) returns a number from a up to b - 1, so 1 is added to include the largest size.
        int roomWidth = random.Next(settings.minRoomSize, settings.maxRoomSize + 1);
        int roomHeight = random.Next(settings.minRoomSize, settings.maxRoomSize + 1);

        // Cell 0 and the last cell are the border wall, so a room starts at 1 and ends one cell before the edge.
        int x = random.Next(1, settings.width - roomWidth);
        int y = random.Next(1, settings.height - roomHeight);
        return new RectInt(x, y, roomWidth, roomHeight);
    }

    private static bool TouchesAnotherRoom(TunnelMap map, RectInt room, int wallBetweenRooms)
    {
        // The room is grown by the wall it needs around it. If the grown room overlaps another room, they are too close.
        var grown = new RectInt(room.xMin - wallBetweenRooms, room.yMin - wallBetweenRooms,
            room.width + 2 * wallBetweenRooms, room.height + 2 * wallBetweenRooms);
        foreach (RectInt other in map.Rooms)
        {
            if (grown.Overlaps(other))
            {
                return true;
            }
        }
        return false;
    }

    private static void ConnectEveryRoomToThePreviousOne(TunnelMap map, TunnelGenerationSettings settings, System.Random random)
    {
        for (int i = 1; i < map.Rooms.Count; i++)
        {
            DigCorridor(map, map.Rooms[i - 1], map.Rooms[i], settings.corridorWidth, random);
        }
    }

    private static void AddLoops(TunnelMap map, TunnelGenerationSettings settings, System.Random random)
    {
        for (int i = 0; i < settings.extraCorridors; i++)
        {
            int first = random.Next(map.Rooms.Count);
            int second = random.Next(map.Rooms.Count);
            if (first != second)
            {
                DigCorridor(map, map.Rooms[first], map.Rooms[second], settings.corridorWidth, random);
            }
        }
    }

    /// <summary>
    /// Digs an L-shaped corridor between the centers of two rooms: one straight part along X and one along Y.
    /// A coin flip decides which part comes first, so the corridors don't all bend the same way.
    /// </summary>
    private static void DigCorridor(TunnelMap map, RectInt fromRoom, RectInt toRoom, int corridorWidth, System.Random random)
    {
        Vector2Int from = TunnelMap.CenterOf(fromRoom);
        Vector2Int to = TunnelMap.CenterOf(toRoom);
        bool horizontalFirst = random.Next(2) == 0;

        // The corner is where the corridor bends.
        Vector2Int corner = horizontalFirst ? new Vector2Int(to.x, from.y) : new Vector2Int(from.x, to.y);
        DigStraight(map, from, corner, corridorWidth);
        DigStraight(map, corner, to, corridorWidth);
    }

    /// <summary>Digs a straight line of cells between two cells that share a row or a column.</summary>
    private static void DigStraight(TunnelMap map, Vector2Int from, Vector2Int to, int corridorWidth)
    {
        bool alongX = from.y == to.y;
        // The corridor gets its width to the side: a corridor along X grows in Y, and the other way around.
        Vector2Int sideways = alongX ? Vector2Int.up : Vector2Int.right;
        Vector2Int step = new Vector2Int(System.Math.Sign(to.x - from.x), System.Math.Sign(to.y - from.y));

        Vector2Int cell = from;
        DigAcross(map, cell, sideways, corridorWidth);
        while (cell != to)
        {
            cell += step;
            DigAcross(map, cell, sideways, corridorWidth);
        }
    }

    private static void DigAcross(TunnelMap map, Vector2Int cell, Vector2Int sideways, int corridorWidth)
    {
        for (int i = 0; i < corridorWidth; i++)
        {
            map.Dig(cell + sideways * i);
        }
    }
}
