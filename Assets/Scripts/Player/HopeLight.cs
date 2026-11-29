using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The rule of the game "hope is power": the more hope the hero has, the farther he sees in the dark.
/// It changes the radius of the weak light around him.
/// </summary>
public class HopeLight : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private Light2D lightAroundHero;

    [Tooltip("The light's radius with no hope at all, in world units")]
    [SerializeField] private float radiusWithNoHope = 2.2f;

    [Tooltip("The light's radius with full hope, in world units")]
    [SerializeField] private float radiusWithFullHope = 5.5f;

    private void OnEnable()
    {
        hope.Changed += Refresh;
    }

    private void OnDisable()
    {
        hope.Changed -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        lightAroundHero.pointLightOuterRadius = Mathf.Lerp(radiusWithNoHope, radiusWithFullHope, hope.Part);
    }
}
