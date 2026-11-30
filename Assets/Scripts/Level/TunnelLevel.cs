using UnityEngine;

/// <summary>
/// The level that is being played: it asks the generator for a random tunnel, asks the planner where things go,
/// and tells everyone that a new level is ready (the LevelBuilt event).
/// It also translates between map cells and world positions, so the other scripts don't need the Grid.
/// </summary>
public class TunnelLevel : MonoBehaviour
{
    // A level needs two rooms at least: the hero's cell, and one more room for the water.
    private const int MinRoomsForLevel = 2;

    [SerializeField] private TunnelGenerationSettings settings;

    [Tooltip("The grid of the tilemaps. It gives the world position of a cell")]
    [SerializeField] private Grid grid;

    [Tooltip("Raised after a new tunnel was generated and planned")]
    [SerializeField] private GameEvent levelBuilt;

    public TunnelMap Map { get; private set; }
    public LevelPlan Plan { get; private set; }
    public TunnelGenerationSettings Settings => settings;

    /// <summary>The seed of the tunnel that is played now. The debug page (F3) shows it.</summary>
    public int Seed { get; private set; }

    // The listeners subscribe in OnEnable, which runs before any Start, so nobody misses the first level.
    private void Start()
    {
        BuildNewLevel();
    }

    /// <summary>Generates a new tunnel. With a fixed seed it is the same tunnel every time.</summary>
    public void BuildNewLevel()
    {
        // TickCount is the number of milliseconds since the computer started: a different seed on every run.
        Build(settings.useFixedSeed ? settings.fixedSeed : System.Environment.TickCount);
    }

    public void Build(int seed)
    {
        Seed = seed;
        Map = TunnelMapGenerator.Generate(settings, Seed);
        // A level needs the hero's cell and one more room. Very rarely the random rooms don't fit, so the next seed is tried.
        while (Map.Rooms.Count < MinRoomsForLevel)
        {
            Seed++;
            Map = TunnelMapGenerator.Generate(settings, Seed);
        }
        Plan = LevelPlanner.Plan(Map, settings.pageCount);
        levelBuilt.Raise();
    }

    /// <summary>The world position of the middle of a cell.</summary>
    public Vector3 CellToWorld(Vector2Int cell)
    {
        return grid.GetCellCenterWorld(new Vector3Int(cell.x, cell.y, 0));
    }

    public Vector2Int WorldToCell(Vector3 position)
    {
        Vector3Int cell = grid.WorldToCell(position);
        return new Vector2Int(cell.x, cell.y);
    }
}
