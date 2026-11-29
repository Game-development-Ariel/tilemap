/// <summary>The three things a guard can be doing.</summary>
public enum GuardState
{
    /// <summary>Walks his route from room to room.</summary>
    Patrol,

    /// <summary>Heard a step, or lost the hero. Goes to that place and looks around.</summary>
    Suspicious,

    /// <summary>Sees the hero and runs after him.</summary>
    Chase,
}
