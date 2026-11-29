using UnityEngine;

/// <summary>
/// A page that a captive who was here before left behind. Finding it gives hope, once.
/// </summary>
public class MemoryPage : MonoBehaviour
{
    [SerializeField] private GameEvent pageFound;

    [Tooltip("How much hope the page gives")]
    [SerializeField] private int hopeGiven = 5;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Hope hope))
        {
            hope.Add(hopeGiven);
            pageFound.Raise();
            Destroy(gameObject);
        }
    }
}
