using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the planner: everything is placed on floor, and the water is the longest walk from the hero's cell.</summary>
public class LevelPlannerTests
{
    private const int SeedsToTry = 100;
    private const int PageCount = 3;

    private TunnelGenerationSettings settings;

    [SetUp]
    public void CreateSettings()
    {
        settings = ScriptableObject.CreateInstance<TunnelGenerationSettings>();
    }

    [TearDown]
    public void DestroySettings()
    {
        Object.DestroyImmediate(settings);
    }

    [Test]
    public void EverythingIsPlacedOnFloor()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            LevelPlan plan = LevelPlanner.Plan(map, PageCount);

            Assert.IsTrue(map.IsFloor(plan.PlayerStart), $"seed {seed}: hero");
            Assert.IsTrue(map.IsFloor(plan.Mattress), $"seed {seed}: mattress, left half");
            Assert.IsTrue(map.IsFloor(plan.Mattress + Vector2Int.right), $"seed {seed}: mattress, right half");
            Assert.IsTrue(map.IsFloor(plan.Bottle), $"seed {seed}: bottle");
            foreach (Vector2Int cell in plan.GuardRoute)
            {
                Assert.IsTrue(map.IsFloor(cell), $"seed {seed}: guard stop {cell}");
            }
            foreach (Vector2Int cell in plan.Pages)
            {
                Assert.IsTrue(map.IsFloor(cell), $"seed {seed}: page {cell}");
            }
        }
    }

    [Test]
    public void TheHeroAndTheMattressAreInRoomZero()
    {
        TunnelMap map = TunnelMapGenerator.Generate(settings, 7);
        LevelPlan plan = LevelPlanner.Plan(map, PageCount);

        Assert.IsTrue(map.Rooms[0].Contains(plan.PlayerStart));
        Assert.IsTrue(map.Rooms[0].Contains(plan.Mattress));
    }

    [Test]
    public void TheBottleIsInTheRoomThatIsTheLongestWalkAway()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            LevelPlan plan = LevelPlanner.Plan(map, PageCount);
            Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, plan.PlayerStart);

            for (int i = 1; i < map.Rooms.Count; i++)
            {
                Assert.GreaterOrEqual(steps[plan.Bottle], steps[TunnelMap.CenterOf(map.Rooms[i])], $"seed {seed}: room {i} is farther than the bottle");
            }
        }
    }

    [Test]
    public void TheGuardRouteVisitsEveryRoomButTheHerosCell()
    {
        TunnelMap map = TunnelMapGenerator.Generate(settings, 7);
        LevelPlan plan = LevelPlanner.Plan(map, PageCount);

        Assert.AreEqual(map.Rooms.Count - 1, plan.GuardRoute.Count);
        Assert.IsFalse(plan.GuardRoute.Contains(plan.PlayerStart));
    }

    [Test]
    public void TheGuardStartsInTheRoomOfTheBottle()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            LevelPlan plan = LevelPlanner.Plan(map, PageCount);

            Assert.AreEqual(plan.Bottle, plan.GuardRoute[plan.GuardStartIndex], "seed " + seed);
        }
    }

    [Test]
    public void ThereAreNeverMorePagesThanAsked()
    {
        TunnelMap map = TunnelMapGenerator.Generate(settings, 7);

        Assert.LessOrEqual(LevelPlanner.Plan(map, 2).Pages.Count, 2);
        Assert.IsEmpty(LevelPlanner.Plan(map, 0).Pages);
    }

    [Test]
    public void ThereIsABulbInEveryRoom()
    {
        TunnelMap map = TunnelMapGenerator.Generate(settings, 7);
        LevelPlan plan = LevelPlanner.Plan(map, PageCount);

        Assert.AreEqual(map.Rooms.Count, plan.Bulbs.Count);
    }
}
