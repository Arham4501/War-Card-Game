using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

public static class WarGameSetup
{
    [MenuItem("Tools/Setup War Game Scene")]
    static void SetupScene()
    {
        // ── Clean up existing objects ──────────────────────────────────
        foreach (string n in new[] { "Canvas", "GameManager", "EventSystem" })
        {
            var existing = GameObject.Find(n);
            if (existing != null) Object.DestroyImmediate(existing);
        }

        // ── Canvas ─────────────────────────────────────────────────────
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        // ── Background panel ────────────────────────────────────────────
        var bg = MakePanel(canvasGO.transform, "Background",
            stretch: true, offsetMin: Vector2.zero, offsetMax: Vector2.zero,
            color: new Color(0.08f, 0.08f, 0.14f));

        // ── Title ──────────────────────────────────────────────────────
        MakeText(bg.transform, "TitleText", "W A R",
            anchor: new Vector2(0.5f, 1f), pos: new Vector2(0, -55), size: new Vector2(500, 80),
            fontSize: 56, style: FontStyles.Bold, color: Color.white, align: TextAlignmentOptions.Center);

        // ── Top stats row ───────────────────────────────────────────────
        var aiCountText = MakeText(bg.transform, "AICountText", "CPU cards: 26",
            anchor: new Vector2(0.5f, 1f), pos: new Vector2(-250, -135), size: new Vector2(280, 38),
            fontSize: 20, style: FontStyles.Normal, color: new Color(0.75f, 0.75f, 0.75f), align: TextAlignmentOptions.Left);

        var roundText = MakeText(bg.transform, "RoundText", "Round: 0",
            anchor: new Vector2(0.5f, 1f), pos: new Vector2(100, -135), size: new Vector2(180, 38),
            fontSize: 20, style: FontStyles.Normal, color: new Color(0.75f, 0.75f, 0.75f), align: TextAlignmentOptions.Left);

        var warsText = MakeText(bg.transform, "WarsText", "Wars: 0",
            anchor: new Vector2(0.5f, 1f), pos: new Vector2(310, -135), size: new Vector2(180, 38),
            fontSize: 20, style: FontStyles.Normal, color: new Color(0.75f, 0.75f, 0.75f), align: TextAlignmentOptions.Left);

        // ── CPU label ──────────────────────────────────────────────────
        MakeText(bg.transform, "CPULabel", "C P U",
            anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(-200, 320), size: new Vector2(160, 30),
            fontSize: 16, style: FontStyles.Bold, color: new Color(0.55f, 0.55f, 0.65f), align: TextAlignmentOptions.Center);

        // ── CPU card panel ─────────────────────────────────────────────
        var aiCardPanel = MakePanel(bg.transform, "AICardPanel",
            stretch: false, anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(-200, 170), size: new Vector2(160, 220),
            color: new Color(0.12f, 0.12f, 0.18f));
        AddOutline(aiCardPanel, new Color(0.25f, 0.25f, 0.35f));

        var aiCardText = MakeTextStretched(aiCardPanel.transform, "AICardText", "?",
            padding: new Vector4(8, 8, 8, 8),
            fontSize: 64, style: FontStyles.Bold, color: Color.white, align: TextAlignmentOptions.Center);

        // ── YOU label ─────────────────────────────────────────────────
        MakeText(bg.transform, "YouLabel", "Y O U",
            anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(200, 320), size: new Vector2(160, 30),
            fontSize: 16, style: FontStyles.Bold, color: new Color(0.55f, 0.55f, 0.65f), align: TextAlignmentOptions.Center);

        // ── Player card panel ──────────────────────────────────────────
        var playerCardPanel = MakePanel(bg.transform, "PlayerCardPanel",
            stretch: false, anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(200, 170), size: new Vector2(160, 220),
            color: new Color(0.12f, 0.12f, 0.18f));
        AddOutline(playerCardPanel, new Color(0.25f, 0.25f, 0.35f));

        var playerCardText = MakeTextStretched(playerCardPanel.transform, "PlayerCardText", "?",
            padding: new Vector4(8, 8, 8, 8),
            fontSize: 64, style: FontStyles.Bold, color: Color.white, align: TextAlignmentOptions.Center);

        // ── VS label ───────────────────────────────────────────────────
        MakeText(bg.transform, "VSLabel", "VS",
            anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(0, 170), size: new Vector2(60, 60),
            fontSize: 22, style: FontStyles.Bold, color: new Color(0.4f, 0.4f, 0.5f), align: TextAlignmentOptions.Center);

        // ── Message text ───────────────────────────────────────────────
        var messageText = MakeText(bg.transform, "MessageText", "Press DRAW to flip!",
            anchor: new Vector2(0.5f, 0.5f), pos: new Vector2(0, -70), size: new Vector2(800, 65),
            fontSize: 30, style: FontStyles.Bold, color: Color.white, align: TextAlignmentOptions.Center);

        // ── Player count ───────────────────────────────────────────────
        var playerCountText = MakeText(bg.transform, "PlayerCountText", "Your cards: 26",
            anchor: new Vector2(0.5f, 0f), pos: new Vector2(-250, 235), size: new Vector2(280, 38),
            fontSize: 20, style: FontStyles.Normal, color: new Color(0.75f, 0.75f, 0.75f), align: TextAlignmentOptions.Left);

        // ── History panel ──────────────────────────────────────────────
        var historyPanel = MakePanel(bg.transform, "HistoryPanel",
            stretch: false, anchor: new Vector2(0.5f, 0f), pos: new Vector2(0, 140), size: new Vector2(750, 180),
            color: new Color(0.04f, 0.04f, 0.09f, 0.9f));

        var historyText = MakeTextStretched(historyPanel.transform, "HistoryText", "",
            padding: new Vector4(12, 8, 12, 8),
            fontSize: 15, style: FontStyles.Normal, color: new Color(0.72f, 0.72f, 0.72f), align: TextAlignmentOptions.TopLeft);

        // ── Buttons ────────────────────────────────────────────────────
        var drawBtn = MakeButton(bg.transform, "DrawButton", "DRAW",
            anchor: new Vector2(0.5f, 0f), pos: new Vector2(-130, 55), size: new Vector2(220, 65),
            bgColor: new Color(0.12f, 0.48f, 0.12f));

        var newGameBtn = MakeButton(bg.transform, "NewGameButton", "NEW GAME",
            anchor: new Vector2(0.5f, 0f), pos: new Vector2(130, 55), size: new Vector2(220, 65),
            bgColor: new Color(0.18f, 0.18f, 0.32f));

        // ── EventSystem ────────────────────────────────────────────────
        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // ── GameManager ────────────────────────────────────────────────
        var managerGO = new GameObject("GameManager");
        var warGame   = managerGO.AddComponent<WarGame>();

        warGame.playerCardText  = playerCardText;
        warGame.aiCardText      = aiCardText;
        warGame.playerCardPanel = playerCardPanel.GetComponent<Image>();
        warGame.aiCardPanel     = aiCardPanel.GetComponent<Image>();
        warGame.playerCountText = playerCountText;
        warGame.aiCountText     = aiCountText;
        warGame.roundText       = roundText;
        warGame.warsText        = warsText;
        warGame.messageText     = messageText;
        warGame.historyText     = historyText;
        warGame.drawButton      = drawBtn.GetComponent<Button>();
        warGame.newGameButton   = newGameBtn.GetComponent<Button>();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = managerGO;

        Debug.Log("✅ War Game scene built! Press Play to test.");
    }

    // ── Helpers ────────────────────────────────────────────────────────

    static GameObject MakePanel(Transform parent, string name,
        bool stretch,
        Vector2 offsetMin = default, Vector2 offsetMax = default,
        Vector2 anchor = default, Vector2 pos = default, Vector2 size = default,
        Color color = default)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();

        if (stretch)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }
        else
        {
            rt.anchorMin        = anchor;
            rt.anchorMax        = anchor;
            rt.pivot            = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta        = size;
        }

        var img = go.AddComponent<Image>();
        img.color = color == default ? Color.white : color;
        return go;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string text,
        Vector2 anchor, Vector2 pos, Vector2 size,
        float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = anchor;
        rt.anchorMax        = anchor;
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta        = size;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = fontSize;
        tmp.fontStyle = style;
        tmp.color     = color;
        tmp.alignment = align;
        tmp.richText  = true;
        tmp.enableWordWrapping = true;
        return tmp;
    }

    static TextMeshProUGUI MakeTextStretched(Transform parent, string name, string text,
        Vector4 padding, float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding.x, padding.y);
        rt.offsetMax = new Vector2(-padding.z, -padding.w);

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = fontSize;
        tmp.fontStyle = style;
        tmp.color     = color;
        tmp.alignment = align;
        tmp.richText  = true;
        tmp.enableWordWrapping = true;
        return tmp;
    }

    static GameObject MakeButton(Transform parent, string name, string label,
        Vector2 anchor, Vector2 pos, Vector2 size, Color bgColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = anchor;
        rt.anchorMax        = anchor;
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta        = size;

        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        var cb  = btn.colors;
        cb.normalColor      = bgColor;
        cb.highlightedColor = bgColor * 1.35f;
        cb.pressedColor     = bgColor * 0.65f;
        cb.selectedColor    = bgColor;
        btn.colors = cb;

        MakeText(go.transform, "Text", label,
            anchor: new Vector2(0.5f, 0.5f), pos: Vector2.zero, size: size,
            fontSize: 22, style: FontStyles.Bold, color: Color.white, align: TextAlignmentOptions.Center);

        return go;
    }

    static void AddOutline(GameObject go, Color color)
    {
        var outline = go.AddComponent<Outline>();
        outline.effectColor    = color;
        outline.effectDistance = new Vector2(2, -2);
    }
}
