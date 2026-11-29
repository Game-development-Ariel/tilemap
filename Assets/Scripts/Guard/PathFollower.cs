using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Walks to a cell of the tunnel along the shortest way. It asks PathFinder for the way, then goes from cell to cell.
/// It doesn't decide where to go: the guard's states tell it (the next room, the place of a noise, the hero).
/// The object turns so that its "up" points where it walks. The flashlight and the eyes look that way.
/// </summary>
public class PathFollower : MonoBehaviour
{
    // Closer than this to the middle of a cell, in world units, the cell counts as reached.
    private const float ReachedDistance = 0.02f;

    [Tooltip("How fast the guard turns toward the walking direction, in degrees per second")]
    [SerializeField] private float turnSpeed = 400f;

    // The cells that are still ahead, in walking order.
    private readonly Queue<Vector2Int> cellsAhead = new Queue<Vector2Int>();

    /// <summary>The level whose map is searched. The guard's brain sets it when the guard is created.</summary>
    public TunnelLevel Level { get; set; }

    /// <summary>Walking speed, in world units per second. Every state sets its own.</summary>
    public float Speed { get; set; }

    /// <summary>True when there is nowhere left to walk: the goal was reached, or there was no way to it.</summary>
    public bool HasArrived => cellsAhead.Count == 0;

    /// <summary>The cells still ahead. The debug view draws them as a line.</summary>
    public IEnumerable<Vector2Int> CellsAhead => cellsAhead;

    /// <summary>Finds the shortest way from where the guard stands to the goal, and starts walking it.</summary>
    public void GoTo(Vector2Int goal)
    {
        cellsAhead.Clear();
        List<Vector2Int> path = PathFinder.FindPath(Level.Map, Level.WorldToCell(transform.position), goal);
        // The path begins with the cell the guard already stands on, so it starts from 1.
        for (int i = 1; i < path.Count; i++)
        {
            cellsAhead.Enqueue(path[i]);
        }
    }

    public void Stop()
    {
        cellsAhead.Clear();
    }

    private void Update()
    {
        if (HasArrived)
        {
            return;
        }

        Vector3 target = Level.CellToWorld(cellsAhead.Peek());
        Vector3 toTarget = target - transform.position;
        if (toTarget.magnitude <= ReachedDistance)
        {
            cellsAhead.Dequeue();
            return;
        }

        // MoveTowards never passes the target, so the guard stops exactly on the middle of the cell.
        transform.position = Vector3.MoveTowards(transform.position, target, Speed * Time.deltaTime);
        TurnToward(toTarget);
    }

    private void TurnToward(Vector3 direction)
    {
        // LookRotation with "forward" kept on the Z axis turns the object's "up" to the direction, in the 2D plane.
        Quaternion facing = Quaternion.LookRotation(Vector3.forward, direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * Time.deltaTime);
    }
}
