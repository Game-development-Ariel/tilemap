using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the HUD: the hope bar, the hero's thoughts, the day title, the keys, the black fade and the debug page.
/// The HUD only listens to the game's events. The game doesn't know it exists.
/// </summary>
public static class HudBuilder
{
    // The HUD is laid out for this screen size and scales with the real screen.
    private static readonly Vector2 ReferenceScreen = new Vector2(1920f, 1080f);

    private static readonly Color TextColor = new Color(0.86f, 0.84f, 0.78f);
    private static readonly Color QuietTextColor = new Color(0.86f, 0.84f, 0.78f, 0.65f);
    private static readonly Color HopeColor = new Color(0.95f, 0.78f, 0.45f);
    private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.7f);

    // Anchors: (0,0) is the bottom left of the screen and (1,1) the top right.
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

    private const string KeysText = "WASD  move      Shift  walk quietly      R  new tunnel      F3  debug";

    public static void Build(TunnelLevel level, TunnelRound round, Hope hope)
    {
        var hud = new GameObject("HUD");
        Canvas canvas = hud.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = hud.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceScreen;
        scaler.matchWidthOrHeight = 0.5f;

        Font thoughtFont = Resources.Load<Font>("Fonts/CourierPrime");
        Font titleFont = Resources.Load<Font>("Fonts/CrimsonText");

        // The order here is the drawing order: what is created later is drawn on top.
        BuildHopeBar(hud.transform, hope);
        Text keys = AddText(hud.transform, "Keys", BottomRight, new Vector2(-40f, 30f), new Vector2(1100f, 40f), thoughtFont, 20, TextAnchor.LowerRight);
        keys.text = KeysText;
        keys.color = QuietTextColor;

        Image black = AddImage(hud.transform, "Fade", Color.clear);
        Stretch(black.rectTransform);
        ScreenFade fade = hud.AddComponent<ScreenFade>();
        SetupTools.SetField(fade, "black", black);
        SetupTools.SetField(fade, "playerCaught", LevelAssets.PlayerCaught);
        SetupTools.SetField(fade, "levelWon", LevelAssets.LevelWon);
        SetupTools.SetField(fade, "levelLost", LevelAssets.LevelLost);
        SetupTools.SetField(fade, "levelBuilt", LevelAssets.LevelBuilt);

        Text dayText = AddText(hud.transform, "Day Title", Center, new Vector2(0f, 120f), new Vector2(900f, 140f), titleFont, 84, TextAnchor.MiddleCenter);
        DayTitle dayTitle = hud.AddComponent<DayTitle>();
        SetupTools.SetField(dayTitle, "round", round);
        SetupTools.SetField(dayTitle, "levelBuilt", LevelAssets.LevelBuilt);
        SetupTools.SetField(dayTitle, "text", dayText);

        Text thoughtText = AddText(hud.transform, "Thought", BottomCenter, new Vector2(0f, 130f), new Vector2(1400f, 120f), thoughtFont, 30, TextAnchor.MiddleCenter);
        ThoughtLine line = hud.AddComponent<ThoughtLine>();
        SetupTools.SetField(line, "text", thoughtText);
        AddThought(hud, line, LevelAssets.LevelBuilt, "I need water. It is in one of the rooms.\nThey hear every step, unless I walk slowly.", 7f);
        AddThought(hud, line, LevelAssets.BottlePicked, "Water. Now back to the mattress.", 4f);
        AddThought(hud, line, LevelAssets.PlayerCaught, "Back in the cell. Whatever I carried is gone.", 4f);
        AddThought(hud, line, LevelAssets.PageFound, "A page. Someone was here before me, and held on.", 4f);
        AddThought(hud, line, LevelAssets.LevelWon, "Water. One more day.", 4f);
        AddThought(hud, line, LevelAssets.LevelLost, "No strength left today. Tomorrow I will try again.", 4f);

        BuildDebugPage(hud, level, thoughtFont);

        // Everything on the HUD goes on the UI layer, as Unity does for a canvas made from the menu.
        foreach (Transform part in hud.GetComponentsInChildren<Transform>(true))
        {
            part.gameObject.layer = LayerMask.NameToLayer("UI");
        }
    }

    private static void BuildHopeBar(Transform hud, Hope hope)
    {
        Image back = AddImage(hud, "Hope Bar", Color.white);
        back.sprite = Resources.Load<Sprite>("UI/BarBack");
        Place(back.rectTransform, TopLeft, new Vector2(40f, -40f), new Vector2(360f, 22f));

        Image fill = AddImage(back.transform, "Fill", HopeColor);
        fill.sprite = Resources.Load<Sprite>("UI/BarFill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        Stretch(fill.rectTransform);

        HopeBar bar = back.gameObject.AddComponent<HopeBar>();
        SetupTools.SetField(bar, "hope", hope);
        SetupTools.SetField(bar, "fill", fill);
    }

    private static void BuildDebugPage(GameObject hud, TunnelLevel level, Font font)
    {
        Image panel = AddImage(hud.transform, "Debug Page", PanelColor);
        Place(panel.rectTransform, TopRight, new Vector2(-30f, -30f), new Vector2(560f, 190f));
        Text text = AddText(panel.transform, "Text", Center, Vector2.zero, new Vector2(520f, 170f), font, 22, TextAnchor.UpperLeft);

        DebugPage page = hud.AddComponent<DebugPage>();
        SetupTools.SetField(page, "level", level);
        SetupTools.SetField(page, "text", text);
        SetupTools.SetField(page, "page", panel.gameObject);
    }

    private static void AddThought(GameObject hud, ThoughtLine line, GameEvent gameEvent, string thought, float seconds)
    {
        ThoughtOnEvent onEvent = hud.AddComponent<ThoughtOnEvent>();
        SetupTools.SetField(onEvent, "gameEvent", gameEvent);
        SetupTools.SetField(onEvent, "line", line);
        var fields = new UnityEditor.SerializedObject(onEvent);
        fields.FindProperty("thought").stringValue = thought;
        fields.FindProperty("seconds").floatValue = seconds;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        Image image = SetupTools.Child(parent, name).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false; // Nothing on the HUD is clicked.
        return image;
    }

    private static Text AddText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, Font font, int fontSize, TextAnchor alignment)
    {
        Text text = SetupTools.Child(parent, name).AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = TextColor;
        text.raycastTarget = false;
        Place(text.rectTransform, anchor, position, size);
        return text;
    }

    /// <summary>Puts a UI rectangle at a distance from an anchor point of its parent. The pivot is the same point of the rectangle.</summary>
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    /// <summary>Makes a UI rectangle cover its whole parent.</summary>
    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
