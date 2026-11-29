using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// The paths of the assets the builders use, and the data assets (events and settings) that are created if they are missing.
/// An asset that already exists is kept as it is, so numbers tuned in the Inspector survive a rebuild.
/// </summary>
public static class LevelAssets
{
    public const string ScenePath = "Assets/Scenes/Tunnel.unity";
    public const string GuardPrefabPath = "Assets/Prefabs/Guard.prefab";
    public const string PagePrefabPath = "Assets/Prefabs/Page.prefab";
    public const string BulbPrefabPath = "Assets/Prefabs/Bulb.prefab";

    private const string EventsFolder = "Assets/Data/Events/";
    private const string TilesFolder = "Assets/Tiles/Tunnel/";
    private const string AudioFolder = "Assets/Resources/Audio/";

    // The material that 2D lights light up. Without it a sprite is always fully bright.
    private const string LitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat";
    private const string UnlitMaterialPath = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";

    public static GameEvent LevelBuilt => Event("LevelBuilt");
    public static GameEvent PlayerCaught => Event("PlayerCaught");
    public static GameEvent BottlePicked => Event("BottlePicked");
    public static GameEvent BottleDropped => Event("BottleDropped");
    public static GameEvent BottleDelivered => Event("BottleDelivered");
    public static GameEvent LevelWon => Event("LevelWon");
    public static GameEvent LevelLost => Event("LevelLost");
    public static GameEvent PageFound => Event("PageFound");
    public static NoiseEvent Noise => SetupTools.Asset<NoiseEvent>(EventsFolder + "Noise.asset");

    public static TunnelGenerationSettings Generation => SetupTools.Asset<TunnelGenerationSettings>("Assets/Data/TunnelGeneration.asset");
    public static GuardSettings Guard => SetupTools.Asset<GuardSettings>("Assets/Data/GuardSettings.asset");

    public static Material LitMaterial => SetupTools.Load<Material>(LitMaterialPath);
    public static Material UnlitMaterial => SetupTools.Load<Material>(UnlitMaterialPath);

    public static Sprite HeroSprite => SetupTools.Load<Sprite>("Assets/Sprites/Player/Player.png");
    public static Sprite BottleSprite => SetupTools.Load<Sprite>("Assets/Sprites/Items/WaterBottle.png");
    public static Sprite PageSprite => SetupTools.Load<Sprite>("Assets/Sprites/Tunnel/Note.png");
    public static Sprite MattressLeft => SetupTools.Load<Sprite>("Assets/Sprites/Tunnel/MattressL.png");
    public static Sprite MattressRight => SetupTools.Load<Sprite>("Assets/Sprites/Tunnel/MattressR.png");

    public static TileBase[] FloorTiles => Tiles("Floor0", "Floor1", "Floor2", "Floor3");
    public static TileBase[] WallTopTiles => Tiles("WallTop0", "WallTop1");
    public static TileBase[] WallFaceTiles => Tiles("WallFace0", "WallFace1", "WallFace2");

    public static AudioClip Sound(string name)
    {
        return SetupTools.Load<AudioClip>(AudioFolder + name + ".wav");
    }

    private static GameEvent Event(string name)
    {
        return SetupTools.Asset<GameEvent>(EventsFolder + name + ".asset");
    }

    private static TileBase[] Tiles(params string[] names)
    {
        var tiles = new TileBase[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            tiles[i] = SetupTools.Load<TileBase>(TilesFolder + names[i] + ".asset");
        }
        return tiles;
    }
}
