using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The Patrol state: the guard walks his route from room to room, and stands a moment in every room.
/// It runs only while the guard's brain has it enabled.
/// </summary>
[RequireComponent(typeof(PathFollower))]
public class GuardPatrol : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;

    private PathFollower follower;
    private List<Vector2Int> route;
    private int nextStop;
    private float secondsLeftInRoom;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
    }

    /// <summary>The cells to walk between, and the one the guard stands on at the start.</summary>
    public void SetRoute(List<Vector2Int> routeCells, int startIndex)
    {
        route = routeCells;
        nextStop = startIndex;
    }

    // Entering the state: walk at patrol speed to the stop he was heading to.
    private void OnEnable()
    {
        if (route == null)
        {
            return; // The guard was just created and has no route yet. Setup enables the state again.
        }
        follower.Speed = settings.patrolSpeed;
        follower.GoTo(route[nextStop]);
        secondsLeftInRoom = settings.secondsInEveryRoom;
    }

    private void Update()
    {
        if (!follower.HasArrived)
        {
            return;
        }

        secondsLeftInRoom -= Time.deltaTime;
        if (secondsLeftInRoom <= 0f)
        {
            // % wraps around: after the last stop comes the first.
            nextStop = (nextStop + 1) % route.Count;
            follower.GoTo(route[nextStop]);
            secondsLeftInRoom = settings.secondsInEveryRoom;
        }
    }
}
