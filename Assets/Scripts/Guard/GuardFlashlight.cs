using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The guard's flashlight. Its cone is as long and as wide as what the guard sees,
/// and its color tells the player what the guard is doing: pale when he patrols, yellow when he is suspicious, red when he chases.
/// </summary>
public class GuardFlashlight : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;
    [SerializeField] private GuardBrain brain;
    [SerializeField] private Light2D flashlight;

    // The light is full inside this part of the cone's angle, and fades out toward its edge.
    private const float BrightPartOfAngle = 0.7f;

    private void OnEnable()
    {
        brain.StateChanged += ShowState;
    }

    private void OnDisable()
    {
        brain.StateChanged -= ShowState;
    }

    private void Start()
    {
        flashlight.pointLightOuterRadius = settings.viewDistance;
        flashlight.pointLightOuterAngle = settings.viewAngle;
        flashlight.pointLightInnerAngle = settings.viewAngle * BrightPartOfAngle;
        ShowState(brain.State);
    }

    private void ShowState(GuardState state)
    {
        switch (state)
        {
            case GuardState.Patrol:
                flashlight.color = settings.patrolColor;
                break;
            case GuardState.Suspicious:
                flashlight.color = settings.suspiciousColor;
                break;
            case GuardState.Chase:
                flashlight.color = settings.chaseColor;
                break;
        }
    }
}
