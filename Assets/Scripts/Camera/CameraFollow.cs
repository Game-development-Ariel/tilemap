using UnityEngine;

/// <summary>Keeps the camera on the hero, with a small delay so the picture moves softly.</summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Tooltip("Roughly how many seconds the camera takes to catch up with the hero")]
    [SerializeField] private float catchUpSeconds = 0.15f;

    [Tooltip("When the hero is farther than this from the camera (a new tunnel, or being brought back to the cell), the camera jumps to him")]
    [SerializeField] private float jumpDistance = 6f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        // The camera keeps its own Z, so it stays in front of the 2D world.
        Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);
        if (Vector3.Distance(transform.position, goal) > jumpDistance)
        {
            transform.position = goal;
            velocity = Vector3.zero;
            return;
        }
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, catchUpSeconds);
    }
}
