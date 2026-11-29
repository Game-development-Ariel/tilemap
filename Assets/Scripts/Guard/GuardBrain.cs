using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The guard's state machine. It holds the three states (Patrol, Suspicious, Chase) and the rules for moving between them:
///
///   Patrol     -> Chase       when he sees the hero
///   Patrol     -> Suspicious  when he hears a step
///   Suspicious -> Chase       when he sees the hero
///   Suspicious -> Patrol      when he looked around and found nothing
///   Chase      -> Suspicious  when he hasn't seen the hero for a few seconds (he checks the last place he saw him)
///
/// Every state is its own script on the guard. The brain turns on the script of the current state and turns off the others.
/// </summary>
[RequireComponent(typeof(GuardPatrol), typeof(GuardSuspicion), typeof(GuardChase))]
[RequireComponent(typeof(GuardEyes), typeof(GuardEars), typeof(PathFollower))]
public class GuardBrain : MonoBehaviour
{
    [Tooltip("After he catches the hero, the guard goes back to his patrol")]
    [SerializeField] private GameEvent playerCaught;

    private GuardPatrol patrol;
    private GuardSuspicion suspicion;
    private GuardChase chase;
    private GuardEyes eyes;
    private GuardEars ears;
    private StateMachine<GuardState> machine;

    public GuardState State => machine.Current;

    /// <summary>Raised when the state changes, with the new state. The flashlight changes its color with it.</summary>
    public event System.Action<GuardState> StateChanged;

    private void Awake()
    {
        patrol = GetComponent<GuardPatrol>();
        suspicion = GetComponent<GuardSuspicion>();
        chase = GetComponent<GuardChase>();
        eyes = GetComponent<GuardEyes>();
        ears = GetComponent<GuardEars>();

        machine = new StateMachine<GuardState>(GuardState.Patrol);
        // The order matters: for the same state, seeing is checked before hearing.
        machine.AddTransition(GuardState.Patrol, GuardState.Chase, () => eyes.SeesTarget);
        machine.AddTransition(GuardState.Patrol, GuardState.Suspicious, () => ears.HeardSomething);
        machine.AddTransition(GuardState.Suspicious, GuardState.Chase, () => eyes.SeesTarget);
        machine.AddTransition(GuardState.Suspicious, GuardState.Patrol, () => suspicion.IsDone);
        machine.AddTransition(GuardState.Chase, GuardState.Suspicious, () => chase.LostTarget);
        machine.Changed += OnStateChanged;
        TurnOnOnlyTheScriptOf(GuardState.Patrol);
    }

    private void OnEnable()
    {
        playerCaught.Subscribe(CalmDown);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(CalmDown);
    }

    /// <summary>LevelPlacer calls it right after it creates the guard: what the guard needs to know about the level.</summary>
    public void Setup(TunnelLevel level, Transform hero, List<Vector2Int> route, int startIndex)
    {
        GetComponent<PathFollower>().Level = level;
        eyes.Target = hero;
        chase.Target = hero;
        patrol.SetRoute(route, startIndex);
        // The patrol was enabled before it had a route. Turning it off and on makes it start walking.
        patrol.enabled = false;
        patrol.enabled = true;
    }

    private void Update()
    {
        machine.Tick();
    }

    private void OnStateChanged(GuardState previous, GuardState current)
    {
        TurnOnOnlyTheScriptOf(current);
        StateChanged?.Invoke(current);
    }

    private void TurnOnOnlyTheScriptOf(GuardState state)
    {
        patrol.enabled = state == GuardState.Patrol;
        suspicion.enabled = state == GuardState.Suspicious;
        chase.enabled = state == GuardState.Chase;
    }

    private void CalmDown()
    {
        ears.Forget();
        machine.MoveTo(GuardState.Patrol);
    }
}
