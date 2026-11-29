using System;
using UnityEngine;

/// <summary>
/// An event asset for a noise in the tunnel: where it was made and how far it carries.
/// The hero's steps raise it and the guards' ears listen to it, without knowing each other.
/// </summary>
[CreateAssetMenu(menuName = "Events/Noise Event")]
public class NoiseEvent : ScriptableObject
{
    private event Action<Vector2, float> Raised;

    /// <param name="position">Where the noise was made, in world units.</param>
    /// <param name="radius">How far it can be heard, in world units.</param>
    public void Raise(Vector2 position, float radius)
    {
        Raised?.Invoke(position, radius);
    }

    public void Subscribe(Action<Vector2, float> listener)
    {
        Raised += listener;
    }

    public void Unsubscribe(Action<Vector2, float> listener)
    {
        Raised -= listener;
    }
}
