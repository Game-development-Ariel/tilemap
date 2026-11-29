using System;
using System.Collections.Generic;

/// <summary>
/// A small state machine. It is in one state at a time, and it has a list of transitions:
/// "from state A, go to state B when this condition is true".
/// Every Tick it checks the transitions that leave the current state, in the order they were added,
/// and takes the first one whose condition is true.
/// It knows nothing about guards, so it can be tested alone and used for anything.
/// </summary>
/// <typeparam name="TState">The type of the states, usually an enum.</typeparam>
public class StateMachine<TState>
{
    private class Transition
    {
        public TState From;
        public TState To;
        public Func<bool> Condition;
    }

    private readonly List<Transition> transitions = new List<Transition>();

    public TState Current { get; private set; }

    /// <summary>Raised after the state changed, with the old state and the new state.</summary>
    public event Action<TState, TState> Changed;

    public StateMachine(TState first)
    {
        Current = first;
    }

    public void AddTransition(TState from, TState to, Func<bool> condition)
    {
        transitions.Add(new Transition { From = from, To = to, Condition = condition });
    }

    /// <summary>Checks the transitions once. At most one transition is taken in a Tick.</summary>
    public void Tick()
    {
        foreach (Transition transition in transitions)
        {
            if (Equals(transition.From, Current) && transition.Condition())
            {
                MoveTo(transition.To);
                return;
            }
        }
    }

    /// <summary>Jumps to a state without a condition. The guard uses it to calm down after he caught the hero.</summary>
    public void MoveTo(TState state)
    {
        if (Equals(state, Current))
        {
            return;
        }
        TState previous = Current;
        Current = state;
        Changed?.Invoke(previous, state);
    }
}
