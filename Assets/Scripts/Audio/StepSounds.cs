using UnityEngine;

/// <summary>
/// Plays a soft step sound for every noise the hero's steps make.
/// So the player hears exactly what the guard can hear: no sound means no noise.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class StepSounds : MonoBehaviour
{
    [SerializeField] private NoiseEvent noise;

    [Tooltip("One of these is picked at random for every step")]
    [SerializeField] private AudioClip[] steps;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.35f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        noise.Subscribe(PlayStep);
    }

    private void OnDisable()
    {
        noise.Unsubscribe(PlayStep);
    }

    private void PlayStep(Vector2 position, float radius)
    {
        source.PlayOneShot(steps[Random.Range(0, steps.Length)], volume);
    }
}
