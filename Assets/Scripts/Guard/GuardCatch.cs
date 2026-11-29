using UnityEngine;

/// <summary>
/// Catches the hero: when the guard sees him and is close enough to grab him, it raises PlayerCaught.
/// </summary>
[RequireComponent(typeof(GuardEyes))]
public class GuardCatch : MonoBehaviour
{
    [SerializeField] private GuardSettings settings;
    [SerializeField] private GameEvent playerCaught;

    private GuardEyes eyes;

    private void Awake()
    {
        eyes = GetComponent<GuardEyes>();
    }

    private void Update()
    {
        if (eyes.SeesTarget && Vector3.Distance(transform.position, eyes.Target.position) <= settings.catchDistance)
        {
            playerCaught.Raise();
        }
    }
}
