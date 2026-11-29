using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Builds the three prefabs that LevelPlacer creates for every tunnel: the guard, a page and a bulb.
/// </summary>
public static class PrefabBuilder
{
    private const string WallsLayer = "Walls";

    // Drawing order inside the one sorting layer: a higher number is drawn on top.
    public const int ItemOrder = 5;
    public const int CharacterOrder = 10;
    private const int PathLineOrder = 20;

    // The guard is the hero's sprite in a dark olive color, as in the real game.
    private static readonly Color GuardTint = new Color(0.45f, 0.5f, 0.38f);
    private const float FlashlightIntensity = 1.3f;
    private const float ShadowStrength = 0.95f;
    private const float GuardGlowRadius = 1.3f;
    private const float GuardGlowIntensity = 0.6f;

    private static readonly Color PathLineColor = new Color(0.4f, 0.9f, 1f, 0.8f);
    private const float PathLineWidth = 0.08f;

    private static readonly Color PageGlowColor = new Color(1f, 0.9f, 0.7f);
    private const float PageGlowRadius = 1.4f;
    private const float PageGlowIntensity = 0.45f;
    private const float PageTriggerRadius = 0.45f;

    private static readonly Color BulbColor = new Color(1f, 0.74f, 0.48f);
    private const float BulbRadius = 4.5f;
    private const float BulbIntensity = 0.5f;

    // The light of a point light is full up to this part of its radius, then fades out to the edge.
    private const float InnerRadiusPart = 0.15f;

    public static void BuildAll()
    {
        BuildGuard();
        BuildPage();
        BuildBulb();
    }

    private static void BuildGuard()
    {
        var guard = new GameObject("Guard");
        GuardSettings settings = LevelAssets.Guard;

        // The brain requires all the other guard scripts, so adding it adds them too.
        GuardBrain brain = guard.AddComponent<GuardBrain>();
        SetupTools.SetField(brain, "playerCaught", LevelAssets.PlayerCaught);

        GuardEyes eyes = guard.GetComponent<GuardEyes>();
        SetupTools.SetField(eyes, "settings", settings);
        SetupTools.SetField(eyes, "playerCaught", LevelAssets.PlayerCaught);
        SerializedObject eyeFields = new SerializedObject(eyes);
        eyeFields.FindProperty("walls").intValue = LayerMask.GetMask(WallsLayer);
        eyeFields.ApplyModifiedPropertiesWithoutUndo();

        SetupTools.SetField(guard.GetComponent<GuardEars>(), "noise", LevelAssets.Noise);
        SetupTools.SetField(guard.GetComponent<GuardPatrol>(), "settings", settings);

        // Only the state the guard starts in is enabled. The brain switches them while the game runs.
        GuardSuspicion suspicion = guard.GetComponent<GuardSuspicion>();
        SetupTools.SetField(suspicion, "settings", settings);
        suspicion.enabled = false;
        GuardChase chase = guard.GetComponent<GuardChase>();
        SetupTools.SetField(chase, "settings", settings);
        chase.enabled = false;

        GuardCatch guardCatch = guard.AddComponent<GuardCatch>();
        SetupTools.SetField(guardCatch, "settings", settings);
        SetupTools.SetField(guardCatch, "playerCaught", LevelAssets.PlayerCaught);

        SpriteRenderer body = AddSprite(guard.transform, "Body", LevelAssets.HeroSprite, CharacterOrder);
        body.color = GuardTint;

        // A point light with an angle is a cone. It points along the object's "up", like the guard's eyes.
        Light2D flashlight = AddPointLight(guard.transform, "Flashlight", Color.white, settings.viewDistance, FlashlightIntensity);
        flashlight.pointLightOuterAngle = settings.viewAngle;
        flashlight.pointLightInnerAngle = settings.viewAngle;

        // A weak light on the guard himself. Without it he is a black shape, because the flashlight only lights what is ahead.
        Light2D glow = AddPointLight(guard.transform, "Glow", Color.white, GuardGlowRadius, GuardGlowIntensity);
        glow.shadowsEnabled = false;

        GuardFlashlight flashlightColor = guard.AddComponent<GuardFlashlight>();
        SetupTools.SetField(flashlightColor, "settings", settings);
        SetupTools.SetField(flashlightColor, "brain", brain);
        SetupTools.SetField(flashlightColor, "flashlight", flashlight);

        GameObject path = SetupTools.Child(guard.transform, "Path Line");
        LineRenderer line = path.AddComponent<LineRenderer>();
        line.useWorldSpace = true; // The points are world positions, so the guard's turning doesn't move them.
        line.sharedMaterial = LevelAssets.UnlitMaterial;
        line.startColor = PathLineColor;
        line.endColor = PathLineColor;
        line.widthMultiplier = PathLineWidth;
        line.sortingOrder = PathLineOrder;
        line.positionCount = 0;
        SetupTools.SetField(path.AddComponent<PathLine>(), "follower", guard.GetComponent<PathFollower>());

        Save(guard, LevelAssets.GuardPrefabPath);
    }

    private static void BuildPage()
    {
        var page = new GameObject("Page");
        SpriteRenderer picture = page.AddComponent<SpriteRenderer>();
        picture.sprite = LevelAssets.PageSprite;
        picture.sharedMaterial = LevelAssets.LitMaterial;
        picture.sortingOrder = ItemOrder;

        CircleCollider2D trigger = page.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = PageTriggerRadius;

        SetupTools.SetField(page.AddComponent<MemoryPage>(), "pageFound", LevelAssets.PageFound);
        AddPointLight(page.transform, "Glow", PageGlowColor, PageGlowRadius, PageGlowIntensity);
        Save(page, LevelAssets.PagePrefabPath);
    }

    private static void BuildBulb()
    {
        var bulb = new GameObject("Bulb");
        Light2D light = AddPointLight(bulb.transform, "Light", BulbColor, BulbRadius, BulbIntensity);
        light.pointLightInnerRadius = BulbRadius * InnerRadiusPart;
        Save(bulb, LevelAssets.BulbPrefabPath);
    }

    /// <summary>A child with a picture that the 2D lights light up.</summary>
    public static SpriteRenderer AddSprite(Transform parent, string name, Sprite sprite, int order)
    {
        SpriteRenderer renderer = SetupTools.Child(parent, name).AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = LevelAssets.LitMaterial;
        renderer.sortingOrder = order;
        return renderer;
    }

    /// <summary>A child with a round light that the walls block.</summary>
    public static Light2D AddPointLight(Transform parent, string name, Color color, float radius, float intensity)
    {
        Light2D light = SetupTools.Child(parent, name).AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.pointLightOuterRadius = radius;
        light.pointLightInnerRadius = 0f;
        light.intensity = intensity;
        light.shadowsEnabled = true;
        light.shadowIntensity = ShadowStrength;
        return light;
    }

    private static void Save(GameObject instance, string path)
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        PrefabUtility.SaveAsPrefabAsset(instance, path);
        Object.DestroyImmediate(instance);
    }
}
