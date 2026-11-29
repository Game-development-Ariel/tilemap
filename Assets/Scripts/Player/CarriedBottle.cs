using UnityEngine;

/// <summary>Shows a small bottle on the hero while he carries the water, so the player sees that he has it.</summary>
public class CarriedBottle : MonoBehaviour
{
    [SerializeField] private BottleCarrier carrier;

    [Tooltip("The small picture of the bottle on the hero")]
    [SerializeField] private GameObject picture;

    private void Update()
    {
        picture.SetActive(carrier.HasBottle);
    }
}
