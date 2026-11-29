using UnityEngine;

/// <summary>
/// The numbers of a guard: how fast he walks in every state, how far he sees, and how long he keeps looking.
/// It is an asset, so all the guards share it and a designer tunes them from the Inspector.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Guard Settings")]
public class GuardSettings : ScriptableObject
{
    [Header("Speed, in world units per second (the hero walks 3.6)")]
    public float patrolSpeed = 1.7f;
    public float suspiciousSpeed = 2.3f;
    public float chaseSpeed = 3.1f;

    [Header("Patrol")]
    [Tooltip("Seconds the guard stands in a room before he walks to the next one")]
    public float secondsInEveryRoom = 1.5f;

    [Header("Eyes")]
    [Tooltip("How far the flashlight reaches, in world units")]
    public float viewDistance = 6f;

    [Tooltip("The full angle of the flashlight's cone, in degrees")]
    [Range(10f, 180f)] public float viewAngle = 70f;

    [Header("Suspicious")]
    [Tooltip("Seconds the guard looks around at the place he came to check")]
    public float secondsLookingAround = 3f;

    [Tooltip("How fast he turns while he looks around, in degrees per second")]
    public float lookAroundTurnSpeed = 110f;

    [Header("Chase")]
    [Tooltip("Seconds without seeing the hero before the guard gives up the chase")]
    public float secondsUntilGivingUp = 2.5f;

    [Tooltip("Seconds between two path searches during a chase. The hero moves, so the path gets old quickly")]
    public float secondsBetweenPathSearches = 0.3f;

    [Tooltip("Closer than this to the hero, in world units, the guard catches him")]
    public float catchDistance = 0.75f;

    [Tooltip("Seconds after a catch in which the guards see nothing, so the hero is taken to his cell and is not caught twice")]
    public float secondsBlindAfterCatch = 2.5f;

    [Header("Flashlight color in every state")]
    public Color patrolColor = new Color(1f, 0.93f, 0.75f);
    public Color suspiciousColor = new Color(1f, 0.8f, 0.3f);
    public Color chaseColor = new Color(1f, 0.35f, 0.25f);
}
