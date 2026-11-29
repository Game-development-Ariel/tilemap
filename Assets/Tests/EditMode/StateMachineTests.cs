using System.Collections.Generic;
using NUnit.Framework;

/// <summary>Tests of the state machine alone, with the guard's states and conditions that the test controls.</summary>
public class StateMachineTests
{
    private bool seesHero;
    private bool heardStep;
    private StateMachine<GuardState> machine;

    [SetUp]
    public void CreateMachine()
    {
        seesHero = false;
        heardStep = false;
        machine = new StateMachine<GuardState>(GuardState.Patrol);
        machine.AddTransition(GuardState.Patrol, GuardState.Chase, () => seesHero);
        machine.AddTransition(GuardState.Patrol, GuardState.Suspicious, () => heardStep);
        machine.AddTransition(GuardState.Suspicious, GuardState.Chase, () => seesHero);
    }

    [Test]
    public void StartsInTheFirstState()
    {
        Assert.AreEqual(GuardState.Patrol, machine.Current);
    }

    [Test]
    public void StaysWhenNoConditionIsTrue()
    {
        machine.Tick();

        Assert.AreEqual(GuardState.Patrol, machine.Current);
    }

    [Test]
    public void MovesWhenAConditionIsTrue()
    {
        heardStep = true;

        machine.Tick();

        Assert.AreEqual(GuardState.Suspicious, machine.Current);
    }

    [Test]
    public void TheTransitionAddedFirstWinsWhenTwoAreTrue()
    {
        seesHero = true;
        heardStep = true;

        machine.Tick();

        Assert.AreEqual(GuardState.Chase, machine.Current);
    }

    [Test]
    public void OnlyTransitionsOfTheCurrentStateAreChecked()
    {
        // Chase has no transition out, so nothing moves the machine from it.
        machine.MoveTo(GuardState.Chase);
        seesHero = true;
        heardStep = true;

        machine.Tick();

        Assert.AreEqual(GuardState.Chase, machine.Current);
    }

    [Test]
    public void OneTickTakesOnlyOneTransition()
    {
        // Patrol -> Suspicious and Suspicious -> Chase are both true, but the second waits for the next tick.
        heardStep = true;
        machine.Tick();
        seesHero = true;
        Assert.AreEqual(GuardState.Suspicious, machine.Current);

        machine.Tick();

        Assert.AreEqual(GuardState.Chase, machine.Current);
    }

    [Test]
    public void ChangedIsRaisedWithTheOldAndTheNewState()
    {
        var changes = new List<string>();
        machine.Changed += (previous, current) => changes.Add(previous + ">" + current);
        heardStep = true;

        machine.Tick();

        Assert.AreEqual(new[] { "Patrol>Suspicious" }, changes);
    }

    [Test]
    public void MoveToTheSameStateDoesNotRaiseChanged()
    {
        int changes = 0;
        machine.Changed += (previous, current) => changes++;

        machine.MoveTo(GuardState.Patrol);

        Assert.AreEqual(0, changes);
    }
}
