using UnityEngine;

/// <summary>The trigger around the bottle. When the hero walks into it, the bottle is taken.</summary>
public class BottlePickup : MonoBehaviour
{
    [SerializeField] private WaterBottle bottle;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out BottleCarrier carrier))
        {
            bottle.TakenBy(carrier);
        }
    }
}
