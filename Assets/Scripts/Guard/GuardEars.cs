using UnityEngine;

/// <summary>
/// The guard's ears. They listen to the Noise event and remember the last noise that was close enough to hear.
/// </summary>
public class GuardEars : MonoBehaviour
{
    [SerializeField] private NoiseEvent noise;

    /// <summary>True from the moment a noise is heard until someone calls Forget.</summary>
    public bool HeardSomething { get; private set; }

    public Vector3 LastHeardPosition { get; private set; }

    /// <summary>Seconds since the last noise the guard heard. Very large if he never heard one.</summary>
    public float SecondsSinceHeard { get; private set; } = float.MaxValue;

    private void OnEnable()
    {
        noise.Subscribe(Hear);
    }

    private void OnDisable()
    {
        noise.Unsubscribe(Hear);
    }

    private void Update()
    {
        if (SecondsSinceHeard < float.MaxValue)
        {
            SecondsSinceHeard += Time.deltaTime;
        }
    }

    private void Hear(Vector2 position, float radius)
    {
        if (Vector2.Distance(transform.position, position) <= radius)
        {
            HeardSomething = true;
            LastHeardPosition = position;
            SecondsSinceHeard = 0f;
        }
    }

    /// <summary>The noise was dealt with. The next noise counts as new.</summary>
    public void Forget()
    {
        HeardSomething = false;
    }
}
