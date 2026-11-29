using UnityEngine;

/// <summary>
/// Puts the things of the level where the plan says, every time a new tunnel is built:
/// moves the mattress and the bottle, and creates the guards, the pages and the bulbs from their prefabs.
/// What it created for the previous tunnel is removed first.
/// </summary>
public class LevelPlacer : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;
    [SerializeField] private GameEvent levelBuilt;

    [Header("Objects that are already in the scene")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform mattress;
    [SerializeField] private Transform bottle;

    [Header("Prefabs that are created for every tunnel")]
    [SerializeField] private GuardBrain guardPrefab;
    [SerializeField] private GameObject pagePrefab;
    [SerializeField] private GameObject bulbPrefab;

    [Tooltip("Everything this script creates becomes a child of this object, so it is easy to remove")]
    [SerializeField] private Transform createdObjects;

    // The mattress is two cells wide and its plan cell is the left one, so its middle is half a cell to the right.
    private static readonly Vector3 MattressOffset = new Vector3(0.5f, 0f, 0f);

    private void OnEnable()
    {
        levelBuilt.Subscribe(Place);
    }

    private void OnDisable()
    {
        levelBuilt.Unsubscribe(Place);
    }

    private void Place()
    {
        RemoveWhatWasCreated();
        LevelPlan plan = level.Plan;

        mattress.position = level.CellToWorld(plan.Mattress) + MattressOffset;
        bottle.position = level.CellToWorld(plan.Bottle);

        foreach (Vector2Int cell in plan.Pages)
        {
            Instantiate(pagePrefab, level.CellToWorld(cell), Quaternion.identity, createdObjects);
        }
        foreach (Vector2Int cell in plan.Bulbs)
        {
            Instantiate(bulbPrefab, level.CellToWorld(cell), Quaternion.identity, createdObjects);
        }
        PlaceGuards(plan);
    }

    /// <summary>The guards share one route. Each starts at a different place on it, spread evenly.</summary>
    private void PlaceGuards(LevelPlan plan)
    {
        int guardCount = level.Settings.guardCount;
        for (int i = 0; i < guardCount; i++)
        {
            // % wraps around: after the last place in the route comes the first.
            int startIndex = (plan.GuardStartIndex + i * plan.GuardRoute.Count / guardCount) % plan.GuardRoute.Count;
            Vector3 position = level.CellToWorld(plan.GuardRoute[startIndex]);
            GuardBrain guard = Instantiate(guardPrefab, position, Quaternion.identity, createdObjects);
            guard.Setup(level, player, plan.GuardRoute, startIndex);
        }
    }

    private void RemoveWhatWasCreated()
    {
        foreach (Transform child in createdObjects)
        {
            Destroy(child.gameObject);
        }
    }
}
