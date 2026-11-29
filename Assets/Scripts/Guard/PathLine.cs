using UnityEngine;

/// <summary>
/// Draws the path the guard is walking as a line, only while the debug view is on (F3).
/// It shows the result of the path search during the presentation.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class PathLine : MonoBehaviour
{
    [SerializeField] private PathFollower follower;

    private LineRenderer line;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
    }

    private void LateUpdate()
    {
        line.enabled = DebugView.IsOn;
        if (!line.enabled)
        {
            return;
        }

        // The first point is the guard himself, then every cell that is still ahead.
        line.positionCount = 1;
        line.SetPosition(0, follower.transform.position);
        foreach (Vector2Int cell in follower.CellsAhead)
        {
            line.positionCount++;
            line.SetPosition(line.positionCount - 1, follower.Level.CellToWorld(cell));
        }
    }
}
