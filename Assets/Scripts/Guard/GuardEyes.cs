using UnityEngine;

/// <summary>
/// The guard's eyes. He sees the hero only when three things are true: the hero is close enough,
/// he is inside the cone of the flashlight, and there is no wall between them.
/// The rule of the game is "light is being seen", so the cone is the same size as the flashlight's light.
/// </summary>
public class GuardEyes : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;

    [Tooltip("The layer of the wall tiles. A wall between the guard and the hero hides the hero")]
    [SerializeField] private LayerMask walls;

    [Tooltip("After the hero is caught he is taken back to his cell. Until then no guard should catch him again")]
    [SerializeField] private GameEvent playerCaught;

    // While this is above 0 the guard sees nothing.
    private float secondsLeftBlind;

    /// <summary>The hero. The guard's brain sets it when the guard is created.</summary>
    public Transform Target { get; set; }

    public bool SeesTarget { get; private set; }

    /// <summary>Where the hero was the last time the guard saw him.</summary>
    public Vector3 LastSeenPosition { get; private set; }

    /// <summary>Seconds since the guard last saw the hero. Very large if he never did.</summary>
    public float SecondsSinceSeen { get; private set; } = float.MaxValue;

    private void OnEnable()
    {
        playerCaught.Subscribe(LookAway);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(LookAway);
    }

    private void LookAway()
    {
        secondsLeftBlind = settings.secondsBlindAfterCatch;
        SeesTarget = false;
    }

    private void Update()
    {
        if (secondsLeftBlind > 0f)
        {
            secondsLeftBlind -= Time.deltaTime;
            return;
        }

        SeesTarget = Target != null && CanSee(Target.position);
        if (SeesTarget)
        {
            LastSeenPosition = Target.position;
            SecondsSinceSeen = 0f;
        }
        else if (SecondsSinceSeen < float.MaxValue)
        {
            SecondsSinceSeen += Time.deltaTime;
        }
    }

    private bool CanSee(Vector3 position)
    {
        Vector3 toTarget = position - transform.position;
        if (toTarget.magnitude > settings.viewDistance)
        {
            return false; // Too far.
        }
        // The guard looks along his "up". The cone is half its angle to each side of it.
        if (Vector3.Angle(transform.up, toTarget) > settings.viewAngle / 2f)
        {
            return false; // Outside the cone.
        }
        // Linecast returns the first wall on the straight line between the two points, if there is one.
        return !Physics2D.Linecast(transform.position, position, walls);
    }
}
