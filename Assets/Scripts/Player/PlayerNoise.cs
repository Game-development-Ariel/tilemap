using UnityEngine;

/// <summary>
/// Makes the noise of the hero's steps. Every step raises the Noise event, and a guard who is close enough hears it.
/// Quiet walking (the quiet key) makes no noise at all. That is the choice the level is about: fast and loud, or slow and silent.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
public class PlayerNoise : MonoBehaviour
{
    [SerializeField] private NoiseEvent noise;

    [Tooltip("Seconds between two steps")]
    [SerializeField] private float secondsBetweenSteps = 0.4f;

    [Tooltip("How far a step is heard, in world units (one unit is one tile)")]
    [SerializeField] private float stepRadius = 5f;

    private PlayerMovement movement;
    private float secondsToNextStep;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (!movement.IsWalking || movement.IsQuiet)
        {
            secondsToNextStep = 0f; // The first loud step is heard right away.
            return;
        }

        secondsToNextStep -= Time.deltaTime;
        if (secondsToNextStep <= 0f)
        {
            secondsToNextStep = secondsBetweenSteps;
            noise.Raise(transform.position, stepRadius);
        }
    }
}
