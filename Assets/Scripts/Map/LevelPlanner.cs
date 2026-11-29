using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Decides where things go in a tunnel the generator built:
/// the hero and the mattress in room 0 (his cell), the water in the room that is the longest walk away,
/// the guard's route through all the other rooms, and pages in the corners of rooms on the way.
/// </summary>
public static class LevelPlanner
{
    public static LevelPlan Plan(TunnelMap map, int pageCount)
    {
        var plan = new LevelPlan();
        RectInt cell = map.Rooms[0];
        plan.PlayerStart = TunnelMap.CenterOf(cell);
        // The mattress lies in the top left corner of the cell. yMax is one past the last row, so the top row is yMax - 1.
        plan.Mattress = new Vector2Int(cell.xMin, cell.yMax - 1);

        int bottleRoom = FarthestRoom(map, plan.PlayerStart);
        plan.Bottle = TunnelMap.CenterOf(map.Rooms[bottleRoom]);

        for (int i = 0; i < map.Rooms.Count; i++)
        {
            Vector2Int center = TunnelMap.CenterOf(map.Rooms[i]);
            plan.Bulbs.Add(center);
            if (i == 0)
            {
                continue; // The guard doesn't patrol inside the hero's cell, and no page hides there.
            }
            if (i == bottleRoom)
            {
                plan.GuardStartIndex = plan.GuardRoute.Count;
            }
            else if (plan.Pages.Count < pageCount)
            {
                // The bottom right corner of the room: off the guard's straight way through the middle.
                plan.Pages.Add(new Vector2Int(map.Rooms[i].xMax - 1, map.Rooms[i].yMin));
            }
            plan.GuardRoute.Add(center);
        }
        return plan;
    }

    /// <summary>The index of the room whose center is the most steps away from the start (by walking, not in a straight line).</summary>
    private static int FarthestRoom(TunnelMap map, Vector2Int start)
    {
        Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, start);
        int farthest = 1;
        int mostSteps = -1;
        for (int i = 1; i < map.Rooms.Count; i++)
        {
            Vector2Int center = TunnelMap.CenterOf(map.Rooms[i]);
            if (steps.TryGetValue(center, out int roomSteps) && roomSteps > mostSteps)
            {
                mostSteps = roomSteps;
                farthest = i;
            }
        }
        return farthest;
    }
}
