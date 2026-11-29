using UnityEngine;

/// <summary>
/// The Chase state: the guard runs to where the hero is now. The hero keeps moving,
/// so a new path is searched a few times a second.
/// </summary>
[RequireComponent(typeof(PathFollower), typeof(GuardEyes))]
public class GuardChase : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;

    private PathFollower follower;
    private GuardEyes eyes;
    private float secondsToNextSearch;

    /// <summary>The hero. The guard's brain sets it when the guard is created.</summary>
    public Transform Target { get; set; }

    /// <summary>True when the guard hasn't seen the hero for too long. The brain then makes him suspicious.</summary>
    public bool LostTarget => eyes.SecondsSinceSeen > settings.secondsUntilGivingUp;

    private void Awake()
    {
        follower = GetComponent<PathFollower>();
        eyes = GetComponent<GuardEyes>();
    }

    private void OnEnable()
    {
        follower.Speed = settings.chaseSpeed;
        secondsToNextSearch = 0f; // Search a path in the first frame of the chase.
    }

    private void Update()
    {
        secondsToNextSearch -= Time.deltaTime;
        if (secondsToNextSearch <= 0f)
        {
            secondsToNextSearch = settings.secondsBetweenPathSearches;
            follower.GoTo(follower.Level.WorldToCell(Target.position));
        }
    }
}
