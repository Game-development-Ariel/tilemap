using System.Collections;
using UnityEngine;

/// <summary>
/// Puts the hero in his cell: when a new tunnel is built, and again every time he is caught.
/// While he is being brought back he can't move, and the screen fade hides the jump.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private TunnelLevel level;
    [SerializeField] private GameEvent levelBuilt;
    [SerializeField] private GameEvent playerCaught;
    [SerializeField] private GameEvent levelWon;

    [Tooltip("Seconds from being caught until the hero is back in the cell. The screen is black by then")]
    [SerializeField] private float secondsUntilMoved = 0.6f;

    [Tooltip("Seconds the hero stays frozen in the cell before he can move again")]
    [SerializeField] private float secondsFrozenInCell = 0.8f;

    private PlayerMovement movement;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        levelBuilt.Subscribe(StartInCell);
        playerCaught.Subscribe(BringBack);
        levelWon.Subscribe(Freeze);
    }

    private void OnDisable()
    {
        levelBuilt.Unsubscribe(StartInCell);
        playerCaught.Unsubscribe(BringBack);
        levelWon.Unsubscribe(Freeze);
    }

    private void StartInCell()
    {
        StopAllCoroutines();
        MoveToCell();
        movement.enabled = true;
    }

    private void BringBack()
    {
        StopAllCoroutines();
        StartCoroutine(BringBackSlowly());
    }

    private IEnumerator BringBackSlowly()
    {
        movement.enabled = false;
        yield return new WaitForSeconds(secondsUntilMoved);
        MoveToCell();
        yield return new WaitForSeconds(secondsFrozenInCell);
        movement.enabled = true;
    }

    /// <summary>The level is over. The hero waits until the next tunnel is built.</summary>
    private void Freeze()
    {
        StopAllCoroutines();
        movement.enabled = false;
    }

    private void MoveToCell()
    {
        transform.position = level.CellToWorld(level.Plan.PlayerStart);
    }
}
