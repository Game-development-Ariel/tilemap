using UnityEngine;

/// <summary>The mattress in the hero's cell. Coming back to it with the water ends the day well.</summary>
public class MattressGoal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out BottleCarrier carrier) && carrier.HasBottle)
        {
            carrier.Deliver();
        }
    }
}
