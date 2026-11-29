using UnityEngine;

/// <summary>
/// The water bottle. The hero takes it by walking into it, and it comes back when he drops it or when a new tunnel is built.
/// LevelPlacer moves it to its room, so this script only shows and hides it.
/// </summary>
public class WaterBottle : MonoBehaviour
{
    [SerializeField] private GameEvent bottleDropped;
    [SerializeField] private GameEvent levelBuilt;

    [Tooltip("The child with the picture, the glow and the trigger. It is turned off while the hero carries the bottle")]
    [SerializeField] private GameObject visibleBottle;

    private void OnEnable()
    {
        bottleDropped.Subscribe(Show);
        levelBuilt.Subscribe(Show);
    }

    private void OnDisable()
    {
        bottleDropped.Unsubscribe(Show);
        levelBuilt.Unsubscribe(Show);
    }

    private void Show()
    {
        visibleBottle.SetActive(true);
    }

    /// <summary>Called by BottlePickup, the trigger on the visible child.</summary>
    public void TakenBy(BottleCarrier carrier)
    {
        if (!carrier.HasBottle)
        {
            carrier.PickUp();
            visibleBottle.SetActive(false);
        }
    }
}
