using UnityEngine;

/// <summary>
/// The Suspicious state: the guard goes to the place of the newest clue (a step he heard, or where he last saw the hero),
/// looks around there for a few seconds, and then he is done.
/// A new noise on the way sends him to the new place.
/// </summary>
[RequireComponent(typeof(PathFollower), typeof(GuardEyes), typeof(GuardEars))]
public class GuardSuspicion : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;

    private PathFollower follower;
    private GuardEyes eyes;
    private GuardEars ears;
    private float secondsLeftLooking;

    /// <summary>True after he looked around and found nothing. The brain then sends him back to patrol.</summary>
    public bool IsDone => follower.HasArrived && secondsLeftLooking <= 0f;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        eyes = GetComponent<GuardEyes>();
        ears = GetComponent<GuardEars>();
    }

    private void OnEnable()
    {
        follower.Speed = settings.suspiciousSpeed;
        // The newer clue wins: a sight from a second ago is better than a noise from a minute ago.
        bool sawLast = eyes.SecondsSinceSeen < ears.SecondsSinceHeard;
        CheckPlace(sawLast ? eyes.LastSeenPosition : ears.LastHeardPosition);
    }

    private void CheckPlace(Vector3 place)
    {
        ears.Forget();
        follower.GoTo(follower.Level.WorldToCell(place));
        secondsLeftLooking = settings.secondsLookingAround;
    }

    private void Update()
    {
        if (ears.HeardSomething)
        {
            CheckPlace(ears.LastHeardPosition);
            return;
        }
        if (follower.HasArrived)
        {
            // Turning in place sweeps the flashlight over the room.
            transform.Rotate(0f, 0f, settings.lookAroundTurnSpeed * Time.deltaTime);
            secondsLeftLooking -= Time.deltaTime;
        }
    }
}
