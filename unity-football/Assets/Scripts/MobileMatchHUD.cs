using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileMatchHUD : MonoBehaviour
{
    private FootballMatch match;
    private Text scoreText;
    private Text clockText;
    private Text statusText;
    private Text playerText;
    private Text staminaText;
    private Text overlayTitle;
    private Text overlayScore;
    private GameObject overlay;
    private Text pauseLabel;
    private static Sprite circleSprite;

    private void Start()
    {
        match = GetComponent<FootballMatch>();
        BuildCanvas();
        Refresh();
    }

    public void Refresh()
    {
        if (match == null || scoreText == null) return;
        scoreText.text = $"NORTHSIDE   {match.NorthsideScore}  —  {match.RedhavenScore}   REDHAVEN";
        var minute = Mathf.Min(90, Mathf.FloorToInt(match.ElapsedSeconds));
        var second = Mathf.FloorToInt((match.ElapsedSeconds - minute) * 60f);
        clockText.text = $"{minute:00}:{second:00}";
        statusText.text = match.IsPaused ? "MATCH PAUSED" : match.MatchEvent;
        playerText.text = match.ControlledPlayer == null
            ? "NO PLAYER"
            : $"NORTHSIDE  ·  NO. {match.ControlledPlayer.ShirtNumber}";
        staminaText.text = match.ControlledPlayer == null
            ? ""
            : $"STAMINA  {Mathf.RoundToInt(match.ControlledPlayer.Stamina)}%";
        pauseLabel.text = match.IsPaused ? "RESUME" : "PAUSE";
        overlay.SetActive(match.IsPaused || match.IsFinished);
        overlayTitle.text = match.IsFinished ? "FULL TIME" : "MATCH PAUSED";
        overlayScore.text = $"{match.NorthsideScore}  —  {match.RedhavenScore}";
        overlayScore.gameObject.SetActive(match.IsFinished);
        var resumeButton = overlay.transform.Find("ResumeButton").GetComponent<Button>();
        resumeButton.gameObject.SetActive(match.IsPaused && !match.IsFinished);
        var replayButton = overlay.transform.Find("ReplayButton").GetComponent<Button>();
        replayButton.gameObject.SetActive(match.IsFinished);
    }

    private void BuildCanvas()
    {
        var canvasObject = new GameObject("Touchline HUD");
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        if (FindObjectOfType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        scoreText = CreateText(canvasObject.transform, "Score", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(430f, 42f), 21, TextAnchor.MiddleCenter, Color.white, true);
        clockText = CreateText(canvasObject.transform, "Clock", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-70f, -27f), new Vector2(100f, 40f), 20, TextAnchor.MiddleCenter, new Color(0.83f, 0.94f, 0.68f), true);
        statusText = CreateText(canvasObject.transform, "Match event", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(480f, 30f), 15, TextAnchor.MiddleCenter, new Color(0.87f, 0.95f, 0.81f), true);
        playerText = CreateText(canvasObject.transform, "Controlled player", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -32f), new Vector2(260f, 30f), 15, TextAnchor.MiddleLeft, Color.white, true);
        staminaText = CreateText(canvasObject.transform, "Stamina", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -62f), new Vector2(220f, 25f), 13, TextAnchor.MiddleLeft, new Color(0.78f, 0.92f, 0.65f), true);

        var stickBase = CreatePanel(canvasObject.transform, "Joystick", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(140f, 140f), new Vector2(188f, 178f), new Color(0.07f, 0.15f, 0.11f, 0.82f), true);
        var knob = CreatePanel(stickBase.transform, "Knob", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), Vector2.zero, new Color(0.77f, 0.94f, 0.42f, 0.98f), true);
        var stick = stickBase.AddComponent<TouchJoystick>();
        stick.Knob = knob.GetComponent<RectTransform>();

        CreateAction(canvasObject.transform, "PASS", new Vector2(1f, 0f), new Vector2(-310f, 154f), 76f, () => match.Pass());
        CreateAction(canvasObject.transform, "THROUGH", new Vector2(1f, 0f), new Vector2(-220f, 232f), 78f, () => match.ThroughBall());
        CreateAction(canvasObject.transform, "SWITCH", new Vector2(1f, 0f), new Vector2(-133f, 156f), 74f, () => match.SwitchPlayer());
        CreateAction(canvasObject.transform, "TACKLE", new Vector2(1f, 0f), new Vector2(-220f, 78f), 78f, () => match.Tackle());
        CreateAction(canvasObject.transform, "SHOOT", new Vector2(1f, 0f), new Vector2(-112f, 266f), 94f, () => match.Shoot(), new Color(0.77f, 0.94f, 0.42f, 0.98f), new Color(0.08f, 0.15f, 0.07f, 1f));
        var sprint = CreateAction(canvasObject.transform, "SPRINT", new Vector2(1f, 0f), new Vector2(-325f, 64f), 70f, () => { }, new Color(0.12f, 0.23f, 0.16f, 0.9f), Color.white);
        sprint.gameObject.AddComponent<SprintHold>();

        var pauseObject = CreateButton(canvasObject.transform, "PAUSE", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-170f, -28f), new Vector2(82f, 38f), new Color(0.12f, 0.23f, 0.16f, 0.92f), Color.white, () => match.TogglePause());
        pauseLabel = pauseObject.GetComponentInChildren<Text>();

        overlay = CreatePanel(canvasObject.transform, "Match overlay", new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0.015f, 0.055f, 0.035f, 0.88f), true);
        overlayTitle = CreateText(overlay.transform, "Overlay title", new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), Vector2.zero, new Vector2(500f, 60f), 24, TextAnchor.MiddleCenter, Color.white, true);
        overlayScore = CreateText(overlay.transform, "Final score", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 70f), 42, TextAnchor.MiddleCenter, new Color(0.83f, 0.94f, 0.68f), true);
        var resume = CreateButton(overlay.transform, "RESUME", new Vector2(0.5f, 0.42f), new Vector2(0.5f, 0.42f), Vector2.zero, new Vector2(220f, 54f), new Color(0.77f, 0.94f, 0.42f), new Color(0.08f, 0.15f, 0.07f), () => match.TogglePause());
        resume.name = "ResumeButton";
        var replay = CreateButton(overlay.transform, "PLAY AGAIN", new Vector2(0.5f, 0.38f), new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(240f, 58f), new Color(0.77f, 0.94f, 0.42f), new Color(0.08f, 0.15f, 0.07f), () => match.RestartMatch());
        replay.name = "ReplayButton";
        overlay.SetActive(false);
    }

    private Button CreateAction(
        Transform parent,
        string label,
        Vector2 anchor,
        Vector2 position,
        float size,
        UnityEngine.Events.UnityAction action,
        Color? background = null,
        Color? foreground = null)
    {
        var color = background ?? new Color(0.1f, 0.22f, 0.15f, 0.93f);
        var textColor = foreground ?? Color.white;
        var buttonObject = CreateButton(parent, label, anchor, anchor, position, new Vector2(size, size), color, textColor, action);
        if (circleSprite == null) circleSprite = CreateCircleSprite();
        buttonObject.GetComponent<Image>().sprite = circleSprite;
        return buttonObject.GetComponent<Button>();
    }

    private static GameObject CreateButton(
        Transform parent,
        string label,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 position,
        Vector2 size,
        Color background,
        Color foreground,
        UnityEngine.Events.UnityAction action)
    {
        var buttonObject = CreatePanel(parent, label, anchorMin, anchorMax, size, position, background, true);
        var image = buttonObject.GetComponent<Image>();
        image.raycastTarget = true;
        var button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        var text = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 14, TextAnchor.MiddleCenter, foreground, true);
        text.text = label;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 10;
        text.resizeTextMaxSize = 16;
        return buttonObject;
    }

    private static GameObject CreatePanel(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        Vector2 position,
        Color color,
        bool raycast)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return panel;
    }

    private static Text CreateText(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 position,
        Vector2 size,
        int fontSize,
        TextAnchor alignment,
        Color color,
        bool bold)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        var rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        var text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Sprite CreateCircleSprite()
    {
        var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        var center = new Vector2(31.5f, 31.5f);
        for (var y = 0; y < 64; y++)
        {
            for (var x = 0; x < 64; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), center);
                texture.SetPixel(x, y, distance <= 31f ? Color.white : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f));
    }
}
