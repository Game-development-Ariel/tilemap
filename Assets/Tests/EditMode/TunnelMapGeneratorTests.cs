using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>Tests of the random tunnel generator, on many seeds: the tunnel is closed, connected and repeatable.</summary>
public class TunnelMapGeneratorTests
{
    private const int SeedsToTry = 200;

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
    public void TheSameSeedGivesTheSameTunnel()
    {
        TunnelMap first = TunnelMapGenerator.Generate(settings, 738);
        TunnelMap second = TunnelMapGenerator.Generate(settings, 738);

        Assert.AreEqual(first.Rooms.Count, second.Rooms.Count);
        for (int x = 0; x < first.Width; x++)
        {
            for (int y = 0; y < first.Height; y++)
            {
                var cell = new Vector2Int(x, y);
                Assert.AreEqual(first.IsFloor(cell), second.IsFloor(cell), "cell " + cell);
            }
        }
    }

    [Test]
    public void DifferentSeedsGiveDifferentTunnels()
    {
        TunnelMap first = TunnelMapGenerator.Generate(settings, 1);
        TunnelMap second = TunnelMapGenerator.Generate(settings, 2);

        Assert.AreNotEqual(first.Rooms[0], second.Rooms[0]);
    }

    [Test]
    public void TheMapHasTheSizeFromTheSettings()
    {
        settings.width = 40;
        settings.height = 25;

        TunnelMap map = TunnelMapGenerator.Generate(settings, 5);

        Assert.AreEqual(40, map.Width);
        Assert.AreEqual(25, map.Height);
    }

    [Test]
    public void TheBorderIsAlwaysWall()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            for (int x = 0; x < map.Width; x++)
            {
                Assert.IsFalse(map.IsFloor(new Vector2Int(x, 0)), $"seed {seed}: bottom border at x={x}");
                Assert.IsFalse(map.IsFloor(new Vector2Int(x, map.Height - 1)), $"seed {seed}: top border at x={x}");
            }
            for (int y = 0; y < map.Height; y++)
            {
                Assert.IsFalse(map.IsFloor(new Vector2Int(0, y)), $"seed {seed}: left border at y={y}");
                Assert.IsFalse(map.IsFloor(new Vector2Int(map.Width - 1, y)), $"seed {seed}: right border at y={y}");
            }
        }
    }

    [Test]
    public void ThereAreAtLeastTwoRoomsAndNeverMoreThanAsked()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);

            Assert.GreaterOrEqual(map.Rooms.Count, 2, "seed " + seed);
            Assert.LessOrEqual(map.Rooms.Count, settings.roomCount, "seed " + seed);
        }
    }

    [Test]
    public void RoomsDoNotTouchEachOther()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            for (int i = 0; i < map.Rooms.Count; i++)
            {
                for (int j = i + 1; j < map.Rooms.Count; j++)
                {
                    Assert.IsFalse(map.Rooms[i].Overlaps(map.Rooms[j]), $"seed {seed}: rooms {i} and {j} overlap");
                }
            }
        }
    }

    [Test]
    public void EveryRoomCanBeReachedFromTheHerosCell()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, TunnelMap.CenterOf(map.Rooms[0]));

            foreach (RectInt room in map.Rooms)
            {
                Assert.IsTrue(steps.ContainsKey(TunnelMap.CenterOf(room)), $"seed {seed}: the room at {room.position} can't be reached");
            }
        }
    }

    [Test]
    public void EveryFloorCellCanBeReached()
    {
        for (int seed = 0; seed < SeedsToTry; seed++)
        {
            TunnelMap map = TunnelMapGenerator.Generate(settings, seed);
            Dictionary<Vector2Int, int> steps = PathFinder.StepsFrom(map, TunnelMap.CenterOf(map.Rooms[0]));

            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    var cell = new Vector2Int(x, y);
                    if (map.IsFloor(cell))
                    {
                        Assert.IsTrue(steps.ContainsKey(cell), $"seed {seed}: floor cell {cell} is cut off");
                    }
                }
            }
        }
    }

    [Test]
    public void CorridorsHaveTheWidthFromTheSettings()
    {
        // Two rooms and no loops: the only floor outside the rooms is one corridor.
        settings.roomCount = 2;
        settings.extraCorridors = 0;
        settings.corridorWidth = 1;
        int narrow = CountFloor(TunnelMapGenerator.Generate(settings, 11));

        settings.corridorWidth = 3;
        int wide = CountFloor(TunnelMapGenerator.Generate(settings, 11));

        Assert.Greater(wide, narrow);
    }

    private static int CountFloor(TunnelMap map)
    {
        int count = 0;
        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {
                if (map.IsFloor(new Vector2Int(x, y)))
                {
                    count++;
                }
            }
        }
        return count;
    }
}
