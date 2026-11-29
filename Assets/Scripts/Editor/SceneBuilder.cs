using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

/// <summary>
/// Builds the whole scene of the level from code: the camera, the light, the tilemaps, the level scripts,
/// the hero, the mattress, the bottle, the sounds and the HUD.
/// The tunnel itself is not in the scene. It is generated when the game starts (see TunnelLevel).
/// </summary>
public static class SceneBuilder
{
    private const string WallsLayer = "Walls";

    // The camera shows this many world units from the middle of the screen to its top.
    private const float CameraHalfHeight = 6.5f;
    private const float CameraZ = -10f;

    // The light that is everywhere, even far from the bulbs: very weak and a little cold.
    private const float AmbientIntensity = 0.1f;
    private static readonly Color AmbientColor = new Color(0.55f, 0.6f, 0.78f);

    // Drawing order of the tilemaps. The items and the characters are above them (see PrefabBuilder).
    private const int FloorOrder = 0;
    private const int WallOrder = 1;
    private const int MattressOrder = 2;

    private const float HeroColliderRadius = 0.3f;
    private static readonly Color HeroLightColor = new Color(1f, 0.92f, 0.8f);
    private const float HeroLightRadius = 4f;
    private const float HeroLightIntensity = 0.55f;

    // The small bottle on the hero's back: drawn above him, behind his head (the sprite faces up), at half size.
    private const int CarriedBottleOrder = PrefabBuilder.CharacterOrder + 1;
    private static readonly Vector3 CarriedBottlePosition = new Vector3(0f, -0.2f, 0f);
    private const float CarriedBottleScale = 0.5f;

    private static readonly Color BottleGlowColor = new Color(0.6f, 0.8f, 1f);
    private const float BottleGlowRadius = 1.8f;
    private const float BottleGlowIntensity = 0.6f;
    private const float BottleTriggerRadius = 0.45f;

    // The mattress is two tiles wide and one tile high.
    private static readonly Vector2 MattressSize = new Vector2(2f, 1f);
    private const float MattressHalfTile = 0.5f;

    private const float AmbienceVolume = 0.35f;

    [MenuItem("Tools/Tilemap Level/Build Scene")]
    public static void Build()
    {
        PrefabBuilder.BuildAll();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject hero = BuildHero();
        BuildCamera(hero.transform);
        BuildAmbientLight();
        Grid grid = BuildTilemaps(out Tilemap floor, out Tilemap walls);
        GameObject mattress = BuildMattress();
        GameObject bottle = BuildBottle();
        TunnelLevel level = BuildLevel(grid, floor, walls, hero, mattress, bottle);

        SetupTools.SetField(hero.GetComponent<PlayerRespawn>(), "level", level);
        BuildSounds();
        HudBuilder.Build(level, level.GetComponent<TunnelRound>(), hero.GetComponent<Hope>());

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, LevelAssets.ScenePath);
        // The game has one scene, and it is where the game starts.
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(LevelAssets.ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Scene built and saved: " + LevelAssets.ScenePath);
    }

    private static GameObject BuildHero()
    {
        var hero = new GameObject("Hero");
        Rigidbody2D body2D = hero.AddComponent<Rigidbody2D>();
        body2D.gravityScale = 0f; // A top-down world has no "down".
        body2D.freezeRotation = true;
        body2D.interpolation = RigidbodyInterpolation2D.Interpolate;
        body2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        hero.AddComponent<CircleCollider2D>().radius = HeroColliderRadius;

        SpriteRenderer body = PrefabBuilder.AddSprite(hero.transform, "Body", LevelAssets.HeroSprite, PrefabBuilder.CharacterOrder);
        SetupTools.SetField(hero.AddComponent<PlayerMovement>(), "body", body.transform);
        SetupTools.SetField(hero.AddComponent<PlayerNoise>(), "noise", LevelAssets.Noise);
        Hope hope = hero.AddComponent<Hope>();

        BottleCarrier carrier = hero.AddComponent<BottleCarrier>();
        SetupTools.SetField(carrier, "bottlePicked", LevelAssets.BottlePicked);
        SetupTools.SetField(carrier, "bottleDropped", LevelAssets.BottleDropped);
        SetupTools.SetField(carrier, "bottleDelivered", LevelAssets.BottleDelivered);
        SetupTools.SetField(carrier, "playerCaught", LevelAssets.PlayerCaught);
        SetupTools.SetField(carrier, "levelBuilt", LevelAssets.LevelBuilt);

        PlayerRespawn respawn = hero.AddComponent<PlayerRespawn>();
        SetupTools.SetField(respawn, "levelBuilt", LevelAssets.LevelBuilt);
        SetupTools.SetField(respawn, "playerCaught", LevelAssets.PlayerCaught);
        SetupTools.SetField(respawn, "levelWon", LevelAssets.LevelWon);

        // The carried bottle is a child of the body, so it turns with the hero.
        SpriteRenderer carried = PrefabBuilder.AddSprite(body.transform, "Carried Bottle", LevelAssets.BottleSprite, CarriedBottleOrder);
        carried.transform.localPosition = CarriedBottlePosition;
        carried.transform.localScale = Vector3.one * CarriedBottleScale;
        CarriedBottle carriedBottle = hero.AddComponent<CarriedBottle>();
        SetupTools.SetField(carriedBottle, "carrier", carrier);
        SetupTools.SetField(carriedBottle, "picture", carried.gameObject);

        Light2D light = PrefabBuilder.AddPointLight(hero.transform, "Light", HeroLightColor, HeroLightRadius, HeroLightIntensity);
        HopeLight hopeLight = hero.AddComponent<HopeLight>();
        SetupTools.SetField(hopeLight, "hope", hope);
        SetupTools.SetField(hopeLight, "lightAroundHero", light);
        return hero;
    }

    private static void BuildCamera(Transform hero)
    {
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, CameraZ);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = CameraHalfHeight;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        cameraObject.AddComponent<AudioListener>();
        SetupTools.SetField(cameraObject.AddComponent<CameraFollow>(), "target", hero);
    }

    private static void BuildAmbientLight()
    {
        Light2D ambient = new GameObject("Global Light 2D").AddComponent<Light2D>();
        ambient.lightType = Light2D.LightType.Global;
        ambient.intensity = AmbientIntensity;
        ambient.color = AmbientColor;
    }

    private static Grid BuildTilemaps(out Tilemap floor, out Tilemap walls)
    {
        Grid grid = new GameObject("TunnelGrid").AddComponent<Grid>();
        floor = AddTilemap(grid.transform, "Floor", FloorOrder);
        walls = AddTilemap(grid.transform, "Walls", WallOrder);
        walls.gameObject.layer = LayerMask.NameToLayer(WallsLayer);

        // One collider for all the wall tiles: every tile gets a square, and the composite merges the squares into big shapes.
        walls.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        walls.gameObject.AddComponent<CompositeCollider2D>();
        walls.gameObject.AddComponent<TilemapCollider2D>().compositeOperation = Collider2D.CompositeOperation.Merge;
        // The walls block the lights. The shadow caster takes its shape from the collider, so it follows the generated map.
        walls.gameObject.AddComponent<ShadowCaster2D>();
        return grid;
    }

    private static Tilemap AddTilemap(Transform grid, string name, int order)
    {
        GameObject layer = SetupTools.Child(grid, name);
        Tilemap tilemap = layer.AddComponent<Tilemap>();
        TilemapRenderer renderer = layer.AddComponent<TilemapRenderer>();
        renderer.sharedMaterial = LevelAssets.LitMaterial;
        renderer.sortingOrder = order;
        return tilemap;
    }

    private static GameObject BuildMattress()
    {
        var mattress = new GameObject("Mattress");
        PrefabBuilder.AddSprite(mattress.transform, "Left", LevelAssets.MattressLeft, MattressOrder)
            .transform.localPosition = new Vector3(-MattressHalfTile, 0f, 0f);
        PrefabBuilder.AddSprite(mattress.transform, "Right", LevelAssets.MattressRight, MattressOrder)
            .transform.localPosition = new Vector3(MattressHalfTile, 0f, 0f);
        BoxCollider2D trigger = mattress.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = MattressSize;
        mattress.AddComponent<MattressGoal>();
        return mattress;
    }

    private static GameObject BuildBottle()
    {
        var bottle = new GameObject("Water Bottle");
        WaterBottle waterBottle = bottle.AddComponent<WaterBottle>();
        SetupTools.SetField(waterBottle, "bottleDropped", LevelAssets.BottleDropped);
        SetupTools.SetField(waterBottle, "levelBuilt", LevelAssets.LevelBuilt);

        SpriteRenderer picture = PrefabBuilder.AddSprite(bottle.transform, "Visible Bottle", LevelAssets.BottleSprite, PrefabBuilder.ItemOrder);
        GameObject visible = picture.gameObject;
        CircleCollider2D trigger = visible.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = BottleTriggerRadius;
        SetupTools.SetField(visible.AddComponent<BottlePickup>(), "bottle", waterBottle);
        PrefabBuilder.AddPointLight(visible.transform, "Glow", BottleGlowColor, BottleGlowRadius, BottleGlowIntensity);
        SetupTools.SetField(waterBottle, "visibleBottle", visible);
        return bottle;
    }

    private static TunnelLevel BuildLevel(Grid grid, Tilemap floor, Tilemap walls, GameObject hero, GameObject mattress, GameObject bottle)
    {
        var levelObject = new GameObject("Level");
        TunnelLevel level = levelObject.AddComponent<TunnelLevel>();
        SetupTools.SetField(level, "settings", LevelAssets.Generation);
        SetupTools.SetField(level, "grid", grid);
        SetupTools.SetField(level, "levelBuilt", LevelAssets.LevelBuilt);

        TilemapPainter painter = levelObject.AddComponent<TilemapPainter>();
        SetupTools.SetField(painter, "level", level);
        SetupTools.SetField(painter, "levelBuilt", LevelAssets.LevelBuilt);
        SetupTools.SetField(painter, "floorLayer", floor);
        SetupTools.SetField(painter, "wallLayer", walls);
        SetupTools.SetArray(painter, "floorTiles", LevelAssets.FloorTiles);
        SetupTools.SetArray(painter, "wallTopTiles", LevelAssets.WallTopTiles);
        SetupTools.SetArray(painter, "wallFaceTiles", LevelAssets.WallFaceTiles);

        LevelPlacer placer = levelObject.AddComponent<LevelPlacer>();
        SetupTools.SetField(placer, "level", level);
        SetupTools.SetField(placer, "levelBuilt", LevelAssets.LevelBuilt);
        SetupTools.SetField(placer, "player", hero.transform);
        SetupTools.SetField(placer, "mattress", mattress.transform);
        SetupTools.SetField(placer, "bottle", bottle.transform);
        SetupTools.SetField(placer, "guardPrefab", SetupTools.Load<GuardBrain>(LevelAssets.GuardPrefabPath));
        SetupTools.SetField(placer, "pagePrefab", SetupTools.Load<GameObject>(LevelAssets.PagePrefabPath));
        SetupTools.SetField(placer, "bulbPrefab", SetupTools.Load<GameObject>(LevelAssets.BulbPrefabPath));
        SetupTools.SetField(placer, "createdObjects", SetupTools.Child(levelObject.transform, "Created Objects").transform);

        TunnelRound round = levelObject.AddComponent<TunnelRound>();
        SetupTools.SetField(round, "level", level);
        SetupTools.SetField(round, "hope", hero.GetComponent<Hope>());
        SetupTools.SetField(round, "playerCaught", LevelAssets.PlayerCaught);
        SetupTools.SetField(round, "bottleDelivered", LevelAssets.BottleDelivered);
        SetupTools.SetField(round, "levelWon", LevelAssets.LevelWon);
        SetupTools.SetField(round, "levelLost", LevelAssets.LevelLost);

        SetupTools.SetField(levelObject.AddComponent<NewTunnelKey>(), "level", level);
        return level;
    }

    private static void BuildSounds()
    {
        var sounds = new GameObject("Sounds");
        AudioSource ambience = sounds.AddComponent<AudioSource>();
        ambience.clip = LevelAssets.Sound("Ambience");
        ambience.loop = true;
        ambience.volume = AmbienceVolume;
        ambience.playOnAwake = true;

        // The short sounds get their own source on a child, so they don't stop the ambience.
        GameObject effects = SetupTools.Child(sounds.transform, "Effects");
        effects.AddComponent<AudioSource>().playOnAwake = false;
        AddSound(effects, LevelAssets.PlayerCaught, "Caught");
        AddSound(effects, LevelAssets.BottlePicked, "Water");
        AddSound(effects, LevelAssets.PageFound, "Memory");
        AddSound(effects, LevelAssets.LevelWon, "Win");
        AddSound(effects, LevelAssets.LevelLost, "Lose");

        StepSounds steps = effects.AddComponent<StepSounds>();
        SetupTools.SetField(steps, "noise", LevelAssets.Noise);
        SetupTools.SetArray(steps, "steps", new Object[]
        {
            LevelAssets.Sound("Step1"), LevelAssets.Sound("Step2"), LevelAssets.Sound("Step3"), LevelAssets.Sound("Step4"),
        });
    }

    private static void AddSound(GameObject effects, GameEvent gameEvent, string clipName)
    {
        SoundOnEvent sound = effects.AddComponent<SoundOnEvent>();
        SetupTools.SetField(sound, "gameEvent", gameEvent);
        SetupTools.SetField(sound, "clip", LevelAssets.Sound(clipName));
    }
}
