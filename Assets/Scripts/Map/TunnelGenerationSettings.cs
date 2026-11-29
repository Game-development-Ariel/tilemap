using UnityEngine;

/// <summary>
/// The numbers of the random tunnel: how big the map is, how many rooms it has and how they are connected.
/// It is an asset, so a designer changes the tunnel from the Inspector without touching code.
/// </summary>
[CreateAssetMenu(menuName = "Tunnel/Generation Settings")]
public class TunnelGenerationSettings : ScriptableObject
{
    [Header("Map size, in cells")]
    [Min(16)] public int width = 46;
    [Min(16)] public int height = 30;

    [Header("Rooms")]
    [Tooltip("How many rooms the generator tries to dig. Room 0 is the hero's cell")]
    [Min(2)] public int roomCount = 6;

    [Tooltip("The shortest side a room can have, in cells")]
    [Min(4)] public int minRoomSize = 5;

    [Tooltip("The longest side a room can have, in cells")]
    [Min(4)] public int maxRoomSize = 8;

    [Tooltip("How many cells of wall must stay between two rooms")]
    [Min(1)] public int wallBetweenRooms = 2;

    [Tooltip("How many random places the generator tries for each room before it gives up on that room")]
    [Min(1)] public int triesPerRoom = 40;

    [Header("Corridors")]
    [Tooltip("How wide a corridor is, in cells. With 2 the hero can slip past a wall while the guard walks by")]
    [Range(1, 3)] public int corridorWidth = 2;

    [Tooltip("Corridors added on top of the ones that connect every room. They make loops, so there is more than one way around the guard")]
    [Min(0)] public int extraCorridors = 2;

    [Header("Things in the level")]
    [Tooltip("How many pages of the previous captives are hidden in the rooms")]
    [Min(0)] public int pageCount = 3;

    [Tooltip("How many guards patrol the tunnel")]
    [Min(1)] public int guardCount = 1;

    [Header("Seed")]
    [Tooltip("On: every run builds the same tunnel, from the seed below. Off: a new tunnel every run")]
    public bool useFixedSeed = false;

    public int fixedSeed = 738;
}
