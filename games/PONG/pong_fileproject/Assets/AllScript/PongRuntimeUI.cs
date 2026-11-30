using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class PongRuntimeUI : MonoBehaviour
{
    private readonly List<Image> screenBackgrounds = new List<Image>();
    private readonly List<Image> panels = new List<Image>();
    private readonly List<Image> primaryImages = new List<Image>();
    private readonly List<Image> secondaryImages = new List<Image>();
    private readonly List<Image> sliderFills = new List<Image>();
    private readonly List<Text> normalTexts = new List<Text>();
    private readonly List<Text> mutedTexts = new List<Text>();
    private readonly List<Text> primaryButtonTexts = new List<Text>();
    private readonly List<Text> secondaryButtonTexts = new List<Text>();
    private readonly List<Outline> colorOutlines = new List<Outline>();
    private readonly List<GameObject> menuScreens = new List<GameObject>();
    private readonly Dictionary<GameObject, Selectable> defaultSelections = new Dictionary<GameObject, Selectable>();

    private GameManager manager;
    private Font font;
    private Canvas canvas;
    private GameObject mainScreen;
    private GameObject setupScreen;
    private GameObject cosmeticsScreen;
    private GameObject settingsScreen;
    private GameObject statsScreen;
    private GameObject hud;
    private GameObject pauseScreen;
    private GameObject resultScreen;
    private Image brightnessOverlay;
    private Text playerOneScore;
    private Text playerTwoScore;
    private Text opponentLabel;
    private Text targetLabel;
    private Text countdownText;
    private Text resultTitle;
    private Text resultSummary;
    private Text modeButtonText;
    private Text difficultyButtonText;
    private Text targetButtonText;
    private Text colorNameText;
    private Text effectButtonText;
    private Text themeButtonText;
    private Text fullscreenButtonText;
    private Text qualityButtonText;
    private Text resolutionButtonText;
    private Text frameRateButtonText;
    private Text statsText;
    private Button difficultyButton;
    private Image ballPreview;
    private Slider volumeSlider;
    private Slider musicSlider;
    private Slider sfxSlider;
    private Slider brightnessSlider;
    private PongThemePalette currentPalette;

    public void Build(GameManager gameManager)
    {
        manager = gameManager;
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        CreateEventSystem();
        CreateCanvas();
        BuildHud();
        BuildMainMenu();
        BuildMatchSetup();
        BuildCosmetics();
        BuildSettings();
        BuildStatistics();
        BuildPause();
        BuildResult();
        BuildBrightnessOverlay();
        RefreshAll();
    }

    public void ShowMainMenu()
    {
        ShowMenuScreen(mainScreen);
        RefreshAll();
    }

    public void ShowHud()
    {
        HideMenuScreens();
        hud.SetActive(true);
        pauseScreen.SetActive(false);
        resultScreen.SetActive(false);
    }

    public void ShowPause()
    {
        pauseScreen.SetActive(true);
        SelectDefault(pauseScreen);
    }

    public void HidePause()
    {
        pauseScreen.SetActive(false);
    }

    public void ShowMatchResult(string title, string summary)
    {
        resultTitle.text = title;
        resultSummary.text = summary;
        resultScreen.SetActive(true);
        pauseScreen.SetActive(false);
        SelectDefault(resultScreen);
    }

    public void UpdateScore(int scoreOne, int scoreTwo, int target, string opponent)
    {
        playerOneScore.text = scoreOne.ToString();
        playerTwoScore.text = scoreTwo.ToString();
        opponentLabel.text = opponent;
        targetLabel.text = "TARGET " + target;
    }

    public void ShowCountdown(string value)
    {
        countdownText.text = value;
        countdownText.gameObject.SetActive(!string.IsNullOrEmpty(value));
    }

    public void SetBrightness(float brightness)
    {
        if (brightnessOverlay == null)
        {
            return;
        }

        var color = Color.black;
        color.a = (1f - Mathf.Clamp(brightness, 0.35f, 1f)) * 0.72f;
        brightnessOverlay.color = color;
    }

    public void RefreshAll()
    {
        if (manager == null || manager.Preferences == null)
        {
            return;
        }

        var preferences = manager.Preferences;
        modeButtonText.text = preferences.Mode == PongGameMode.VersusComputer
            ? "MODE: LAWAN AI"
            : "MODE: DUA PEMAIN";
        difficultyButtonText.text = "AI: " + GetDifficultyName(preferences.Difficulty);
        difficultyButton.interactable = preferences.Mode == PongGameMode.VersusComputer;
        targetButtonText.text = "TARGET SKOR: " + preferences.TargetScore;
        colorNameText.text = "WARNA BOLA: " + PongPreferences.BallColorNames[preferences.BallColorIndex].ToUpperInvariant();
        effectButtonText.text = "EFEK: " + GetEffectName(preferences.BallEffect);
        themeButtonText.text = "TEMA: " + GetThemeName(preferences.Theme);
        fullscreenButtonText.text = "FULLSCREEN: " + (preferences.Fullscreen ? "ON" : "OFF");
        qualityButtonText.text = "KUALITAS: " + GetQualityName(preferences.QualityLevel);
        resolutionButtonText.text = "RESOLUSI: " + preferences.ResolutionWidth + " × " + preferences.ResolutionHeight;
        var rates = new[] { 30, 60, 120, -1 };
        var rate = rates[Mathf.Clamp(preferences.FrameRateMode, 0, rates.Length - 1)];
        frameRateButtonText.text = "TARGET FPS: " + (rate < 0 ? "VSYNC" : rate + " FPS");
        ballPreview.color = PongPreferences.BallColors[preferences.BallColorIndex];

        for (var i = 0; i < colorOutlines.Count; i++)
        {
            colorOutlines[i].enabled = i == preferences.BallColorIndex;
        }

        if (volumeSlider != null) volumeSlider.value = preferences.Volume;
        if (musicSlider != null) musicSlider.value = preferences.MusicVolume;
        if (sfxSlider != null) sfxSlider.value = preferences.SfxVolume;
        if (brightnessSlider != null) brightnessSlider.value = preferences.Brightness;
        SetBrightness(preferences.Brightness);
        RefreshStatistics();
    }

    public void ApplyTheme(PongThemePalette palette)
    {
        currentPalette = palette;
        for (var i = 0; i < screenBackgrounds.Count; i++)
        {
            var color = palette.Background;
            color.a = 0.94f;
            screenBackgrounds[i].color = color;
        }

        for (var i = 0; i < panels.Count; i++) panels[i].color = palette.Panel;
        for (var i = 0; i < primaryImages.Count; i++) primaryImages[i].color = palette.Accent;
        for (var i = 0; i < secondaryImages.Count; i++) secondaryImages[i].color = palette.PanelAlt;
        for (var i = 0; i < sliderFills.Count; i++) sliderFills[i].color = palette.AccentAlt;
        for (var i = 0; i < normalTexts.Count; i++) normalTexts[i].color = palette.Text;
        for (var i = 0; i < mutedTexts.Count; i++) mutedTexts[i].color = palette.Muted;

        var primaryTextColor = RelativeLuminance(palette.Accent) > 0.62f ? Color.black : Color.white;
        for (var i = 0; i < primaryButtonTexts.Count; i++) primaryButtonTexts[i].color = primaryTextColor;
        for (var i = 0; i < secondaryButtonTexts.Count; i++) secondaryButtonTexts[i].color = palette.Text;

        for (var i = 0; i < colorOutlines.Count; i++)
        {
            colorOutlines[i].effectColor = palette.AccentAlt;
        }
    }

    private void BuildMainMenu()
    {
        var card = CreateMenuScreen("Main Menu", out mainScreen, 600f, 700f);
        AddText(card, "PONG 2.0", 44, 76f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        AddText(card, "ARENA KLASIK • GAYA MODERN", 14, 32f, FontStyle.Bold, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 8f);
        var playAiButton = AddButton(card, "TANGGA TANTANGAN AI", true, delegate
        {
            manager.SetMode(PongGameMode.VersusComputer);
            ShowMenuScreen(setupScreen);
        });
        defaultSelections[mainScreen] = playAiButton;
        AddButton(card, "DUA PEMAIN LOKAL", false, delegate
        {
            manager.SetMode(PongGameMode.LocalVersus);
            ShowMenuScreen(setupScreen);
        });
        AddButton(card, "KOSMETIK & TEMA", false, delegate { ShowMenuScreen(cosmeticsScreen); });
        AddButton(card, "PENGATURAN", false, delegate { ShowMenuScreen(settingsScreen); });
        AddButton(card, "STATISTIK & KONTROL", false, delegate { ShowMenuScreen(statsScreen); });
        AddSpacer(card, 4f);
        AddButton(card, "KELUAR", false, manager.QuitGame);
        AddText(card, "P1: W/S atau GAMEPAD 1  •  P2: PANAH atau GAMEPAD 2  •  ESC: JEDA", 12, 42f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
    }

    private void BuildMatchSetup()
    {
        var card = CreateMenuScreen("Atur Pertandingan", out setupScreen, 600f, 600f);
        AddText(card, "ATUR PERTANDINGAN", 38, 74f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        AddText(card, "Pilih aturan sebelum bermain", 15, 34f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 18f);
        var modeButton = AddButton(card, string.Empty, false, CycleMode);
        modeButtonText = modeButton.GetComponentInChildren<Text>();
        defaultSelections[setupScreen] = modeButton;
        difficultyButton = AddButton(card, string.Empty, false, CycleDifficulty);
        difficultyButtonText = difficultyButton.GetComponentInChildren<Text>();
        targetButtonText = AddButton(card, string.Empty, false, CycleTargetScore).GetComponentInChildren<Text>();
        AddSpacer(card, 22f);
        AddButton(card, "MULAI PERTANDINGAN", true, manager.StartConfiguredMatch);
        AddButton(card, "KEMBALI", false, delegate { ShowMenuScreen(mainScreen); });
    }

    private void BuildCosmetics()
    {
        var card = CreateMenuScreen("Kosmetik", out cosmeticsScreen, 680f, 760f);
        AddText(card, "KOSMETIK & TEMA", 36, 70f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        AddText(card, "Pilih warna, efek, dan suasana arena", 14, 34f, FontStyle.Normal, TextAnchor.MiddleCenter, true);

        var previewObject = new GameObject("Ball Preview", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        previewObject.transform.SetParent(card, false);
        ballPreview = previewObject.GetComponent<Image>();
        ballPreview.sprite = manager.GetBallSprite();
        ballPreview.preserveAspect = true;
        var previewLayout = previewObject.GetComponent<LayoutElement>();
        previewLayout.preferredHeight = 120f;
        previewLayout.preferredWidth = 120f;

        colorNameText = AddText(card, string.Empty, 15, 30f, FontStyle.Bold, TextAnchor.MiddleCenter, true);
        BuildColorSwatches(card);
        var effectButton = AddButton(card, string.Empty, false, CycleEffect);
        effectButtonText = effectButton.GetComponentInChildren<Text>();
        defaultSelections[cosmeticsScreen] = effectButton;
        themeButtonText = AddButton(card, string.Empty, false, CycleTheme).GetComponentInChildren<Text>();
        AddText(card, "TANPA EFEK • JEJAK NEON • PERCIKAN • DENYUT", 12, 30f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 12f);
        AddButton(card, "KEMBALI", false, delegate { ShowMenuScreen(mainScreen); });
    }

    private void BuildSettings()
    {
        var card = CreateMenuScreen("Pengaturan", out settingsScreen, 660f, 780f);
        AddText(card, "PENGATURAN", 38, 76f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        AddText(card, "Perubahan tersimpan otomatis", 14, 32f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 12f);

        volumeSlider = AddSlider(card, "MASTER VOLUME", 0f, 1f, manager.Preferences.Volume);
        defaultSelections[settingsScreen] = volumeSlider;
        volumeSlider.onValueChanged.AddListener(manager.SetVolume);
        musicSlider = AddSlider(card, "VOLUME MUSIK", 0f, 1f, manager.Preferences.MusicVolume);
        musicSlider.onValueChanged.AddListener(manager.SetMusicVolume);
        sfxSlider = AddSlider(card, "VOLUME EFEK", 0f, 1f, manager.Preferences.SfxVolume);
        sfxSlider.onValueChanged.AddListener(manager.SetSfxVolume);
        brightnessSlider = AddSlider(card, "KECERAHAN", 0.35f, 1f, manager.Preferences.Brightness);
        brightnessSlider.onValueChanged.AddListener(manager.SetBrightness);
        fullscreenButtonText = AddButton(card, string.Empty, false, manager.ToggleFullscreen).GetComponentInChildren<Text>();
        qualityButtonText = AddButton(card, string.Empty, false, manager.CycleQuality).GetComponentInChildren<Text>();
        resolutionButtonText = AddButton(card, string.Empty, false, manager.CycleResolution).GetComponentInChildren<Text>();
        frameRateButtonText = AddButton(card, string.Empty, false, manager.CycleFrameRate).GetComponentInChildren<Text>();
        AddSpacer(card, 14f);
        AddButton(card, "KEMBALI", false, delegate { ShowMenuScreen(mainScreen); });
    }

    private void BuildStatistics()
    {
        var card = CreateMenuScreen("Statistik", out statsScreen, 700f, 720f);
        AddText(card, "STATISTIK", 38, 72f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        statsText = AddText(card, string.Empty, 17, 240f, FontStyle.Normal, TextAnchor.MiddleCenter, false);
        AddText(card, "AI terbuka: " + (PongPreferences.HighestAiDifficulty + 1) + "/3", 15, 32f, FontStyle.Bold, TextAnchor.MiddleCenter, true);
        AddText(card, "KONTROL", 20, 38f, FontStyle.Bold, TextAnchor.MiddleCenter, true);
        AddText(
            card,
            "PEMAIN 1     W/S atau GAMEPAD 1\nPEMAIN 2     PANAH atau GAMEPAD 2\nJEDA         ESC/START\n\nMenu dapat dikontrol dengan mouse, keyboard, atau gamepad.",
            15,
            150f,
            FontStyle.Normal,
            TextAnchor.MiddleCenter,
            true);
        AddButton(card, "BUKA SEMUA", false, manager.UnlockAllProgress);
        AddButton(card, "RESET PROGRESS", false, manager.ResetProgress);
        var backButton = AddButton(card, "KEMBALI", false, delegate { ShowMenuScreen(mainScreen); });
        defaultSelections[statsScreen] = backButton;
    }

    private void BuildHud()
    {
        hud = CreateUiObject("HUD", canvas == null ? null : canvas.transform);
        StretchFull(hud.GetComponent<RectTransform>());

        var centerLine = CreateImage("Center Line", hud.transform, Color.white);
        var centerRect = centerLine.rectTransform;
        centerRect.anchorMin = new Vector2(0.5f, 0.08f);
        centerRect.anchorMax = new Vector2(0.5f, 0.92f);
        centerRect.sizeDelta = new Vector2(3f, 0f);
        secondaryImages.Add(centerLine);

        playerOneScore = CreateHudText("P1 Score", hud.transform, "0", 72, new Vector2(0.38f, 0.9f), new Vector2(0.48f, 0.99f));
        playerTwoScore = CreateHudText("P2 Score", hud.transform, "0", 72, new Vector2(0.52f, 0.9f), new Vector2(0.62f, 0.99f));
        CreateHudText("P1 Label", hud.transform, "PEMAIN 1", 14, new Vector2(0.36f, 0.855f), new Vector2(0.48f, 0.9f));
        opponentLabel = CreateHudText("Opponent Label", hud.transform, "PEMAIN 2", 14, new Vector2(0.52f, 0.855f), new Vector2(0.64f, 0.9f));
        targetLabel = CreateHudText("Target", hud.transform, "TARGET 5", 13, new Vector2(0.43f, 0.81f), new Vector2(0.57f, 0.85f));
        CreateHudText("Pause Hint", hud.transform, "ESC  JEDA", 12, new Vector2(0.86f, 0.94f), new Vector2(0.98f, 0.985f));

        countdownText = CreateHudText("Countdown", hud.transform, string.Empty, 104, new Vector2(0.35f, 0.37f), new Vector2(0.65f, 0.63f));
        countdownText.fontStyle = FontStyle.Bold;
        countdownText.gameObject.SetActive(false);
        hud.SetActive(false);
    }

    private void BuildPause()
    {
        Transform card;
        pauseScreen = CreateOverlay("Pause", 520f, 500f, out card);
        AddText(card, "DIJEDA", 42, 90f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        AddText(card, "Pertandingan berhenti sementara.", 14, 40f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 20f);
        var resumeButton = AddButton(card, "LANJUTKAN", true, manager.ResumeGame);
        defaultSelections[pauseScreen] = resumeButton;
        AddButton(card, "ULANGI", false, manager.Rematch);
        AddButton(card, "MENU UTAMA", false, delegate { manager.ReturnToMainMenu(false); });
        pauseScreen.SetActive(false);
    }

    private void BuildResult()
    {
        Transform card;
        resultScreen = CreateOverlay("Hasil Pertandingan", 560f, 560f, out card);
        resultTitle = AddText(card, "PEMAIN 1 MENANG", 38, 100f, FontStyle.Bold, TextAnchor.MiddleCenter, false);
        resultSummary = AddText(card, string.Empty, 22, 110f, FontStyle.Normal, TextAnchor.MiddleCenter, true);
        AddSpacer(card, 16f);
        var rematchButton = AddButton(card, "ULANGI", true, manager.Rematch);
        defaultSelections[resultScreen] = rematchButton;
        AddButton(card, "MENU UTAMA", false, delegate { manager.ReturnToMainMenu(false); });
        resultScreen.SetActive(false);
    }

    private void BuildColorSwatches(Transform parent)
    {
        var row = CreateUiObject("Color Swatches", parent);
        var layoutElement = row.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 68f;
        layoutElement.preferredWidth = 520f;
        var layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 16f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        var colors = PongPreferences.BallColors;
        for (var i = 0; i < colors.Length; i++)
        {
            var index = i;
            var swatch = new GameObject("Color " + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement), typeof(Outline));
            swatch.transform.SetParent(row.transform, false);
            swatch.GetComponent<Image>().color = colors[i];
            var size = swatch.GetComponent<LayoutElement>();
            size.preferredWidth = 54f;
            size.preferredHeight = 54f;
            var outline = swatch.GetComponent<Outline>();
            outline.effectDistance = new Vector2(4f, -4f);
            colorOutlines.Add(outline);
            swatch.GetComponent<Button>().onClick.AddListener(delegate
            {
                manager.PlayButtonSound();
                manager.SetBallColor(index);
            });
        }
    }

    private void CycleMode()
    {
        manager.SetMode(manager.Preferences.Mode == PongGameMode.LocalVersus
            ? PongGameMode.VersusComputer
            : PongGameMode.LocalVersus);
    }

    private void CycleDifficulty()
    {
        var next = ((int)manager.Preferences.Difficulty + 1) % (PongPreferences.HighestAiDifficulty + 1);
        manager.SetDifficulty((PongAiDifficulty)next);
    }

    private void CycleTargetScore()
    {
        var targets = new[] { 3, 5, 7, 10 };
        var currentIndex = Array.IndexOf(targets, manager.Preferences.TargetScore);
        manager.SetTargetScore(targets[(currentIndex + 1) % targets.Length]);
    }

    private void CycleEffect()
    {
        manager.SetBallEffect((PongBallEffect)(((int)manager.Preferences.BallEffect + 1) % 4));
    }

    private void CycleTheme()
    {
        manager.SetTheme((PongUiTheme)(((int)manager.Preferences.Theme + 1) % 3));
    }

    private void CreateCanvas()
    {
        var canvasObject = new GameObject("PONG 2.0 UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f, 900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        // Prioritize vertical fit so the 1024x768 standalone resolution never
        // clips or stacks menu cards outside the visible area.
        scaler.matchWidthOrHeight = 1f;
    }

    private void CreateEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null)
        {
            return;
        }

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        eventSystem.transform.SetParent(transform, false);
    }

    private Transform CreateMenuScreen(string name, out GameObject screen, float width, float height)
    {
        screen = CreateUiObject(name, canvas.transform);
        StretchFull(screen.GetComponent<RectTransform>());
        var background = screen.AddComponent<Image>();
        background.raycastTarget = true;
        screenBackgrounds.Add(background);
        menuScreens.Add(screen);

        var artObject = CreateUiObject("Original Menu Art", screen.transform);
        var art = artObject.AddComponent<RawImage>();
        art.texture = Resources.Load<Texture2D>("DenzGamesUI/PongMenuBackground");
        art.color = new Color(1f, 1f, 1f, 0.72f);
        art.raycastTarget = false;
        StretchFull(artObject.GetComponent<RectTransform>());

        var card = CreateCard(name + " Card", screen.transform, width, height);
        screen.SetActive(false);
        return card;
    }

    private GameObject CreateOverlay(string name, float width, float height, out Transform card)
    {
        var overlay = CreateUiObject(name, canvas.transform);
        StretchFull(overlay.GetComponent<RectTransform>());
        var background = overlay.AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.76f);
        card = CreateCard(name + " Card", overlay.transform, width, height);
        return overlay;
    }

    private Transform CreateCard(string name, Transform parent, float width, float height)
    {
        var card = CreateUiObject(name, parent);
        var rect = card.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = Vector2.zero;
        var image = card.AddComponent<Image>();
        panels.Add(image);
        var outline = card.AddComponent<Outline>();
        outline.effectDistance = new Vector2(2f, -2f);
        outline.effectColor = new Color(1f, 1f, 1f, 0.08f);

        var layout = card.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(42, 42, 30, 30);
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return card.transform;
    }

    private Text AddText(Transform parent, string value, int size, float height, FontStyle style, TextAnchor alignment, bool muted)
    {
        var textObject = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LayoutElement));
        textObject.transform.SetParent(parent, false);
        var text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        var element = textObject.GetComponent<LayoutElement>();
        element.preferredHeight = height;
        if (muted) mutedTexts.Add(text); else normalTexts.Add(text);
        return text;
    }

    private Button AddButton(Transform parent, string label, bool primary, Action action)
    {
        var buttonObject = new GameObject("Button " + label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        buttonObject.transform.SetParent(parent, false);
        var image = buttonObject.GetComponent<Image>();
        var button = buttonObject.GetComponent<Button>();
        var layout = buttonObject.GetComponent<LayoutElement>();
        layout.preferredHeight = 52f;
        layout.preferredWidth = 440f;
        if (primary) primaryImages.Add(image); else secondaryImages.Add(image);

        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        labelObject.transform.SetParent(buttonObject.transform, false);
        var labelRect = labelObject.GetComponent<RectTransform>();
        StretchFull(labelRect);
        labelRect.offsetMin = new Vector2(16f, 4f);
        labelRect.offsetMax = new Vector2(-16f, -4f);
        var text = labelObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = 16;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.text = label;
        if (primary) primaryButtonTexts.Add(text); else secondaryButtonTexts.Add(text);

        button.onClick.AddListener(delegate
        {
            manager.PlayButtonSound();
            action();
        });
        return button;
    }

    private Slider AddSlider(Transform parent, string label, float minimum, float maximum, float value)
    {
        var container = CreateUiObject(label, parent);
        var layout = container.AddComponent<LayoutElement>();
        layout.preferredHeight = 84f;
        layout.preferredWidth = 450f;

        var text = CreateTextObject("Label", container.transform, label, 14, TextAnchor.UpperLeft);
        var textRect = text.rectTransform;
        textRect.anchorMin = new Vector2(0f, 0.58f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        mutedTexts.Add(text);

        var sliderObject = CreateUiObject("Slider", container.transform);
        var sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0f, 0.05f);
        sliderRect.anchorMax = new Vector2(1f, 0.46f);
        sliderRect.offsetMin = new Vector2(6f, 0f);
        sliderRect.offsetMax = new Vector2(-6f, 0f);
        var slider = sliderObject.AddComponent<Slider>();
        slider.minValue = minimum;
        slider.maxValue = maximum;
        slider.value = value;

        var background = CreateImage("Background", sliderObject.transform, Color.white);
        var backgroundRect = background.rectTransform;
        backgroundRect.anchorMin = new Vector2(0f, 0.36f);
        backgroundRect.anchorMax = new Vector2(1f, 0.64f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        secondaryImages.Add(background);

        var fillArea = CreateUiObject("Fill Area", sliderObject.transform);
        var fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0f, 0.36f);
        fillAreaRect.anchorMax = new Vector2(1f, 0.64f);
        fillAreaRect.offsetMin = Vector2.zero;
        fillAreaRect.offsetMax = Vector2.zero;
        var fill = CreateImage("Fill", fillArea.transform, Color.white);
        StretchFull(fill.rectTransform);
        sliderFills.Add(fill);

        var handle = CreateImage("Handle", sliderObject.transform, Color.white);
        var handleRect = handle.rectTransform;
        handleRect.sizeDelta = new Vector2(26f, 26f);
        primaryImages.Add(handle);

        slider.fillRect = fill.rectTransform;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }

    private Text CreateHudText(string name, Transform parent, string value, int size, Vector2 anchorMin, Vector2 anchorMax)
    {
        var text = CreateTextObject(name, parent, value, size, TextAnchor.MiddleCenter);
        var rect = text.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        normalTexts.Add(text);
        return text;
    }

    private Text CreateTextObject(string name, Transform parent, string value, int size, TextAnchor anchor)
    {
        var textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.transform.SetParent(parent, false);
        var text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.alignment = anchor;
        return text;
    }

    private Image CreateImage(string name, Transform parent, Color color)
    {
        var imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        var image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static GameObject CreateUiObject(string name, Transform parent)
    {
        var gameObject = new GameObject(name, typeof(RectTransform));
        if (parent != null)
        {
            gameObject.transform.SetParent(parent, false);
        }
        return gameObject;
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void AddSpacer(Transform parent, float height)
    {
        var spacer = CreateUiObject("Spacer", parent);
        var layout = spacer.AddComponent<LayoutElement>();
        layout.preferredHeight = height;
    }

    private void BuildBrightnessOverlay()
    {
        brightnessOverlay = CreateImage("Brightness Overlay", canvas.transform, Color.clear);
        StretchFull(brightnessOverlay.rectTransform);
        brightnessOverlay.raycastTarget = false;
        brightnessOverlay.transform.SetAsLastSibling();
    }

    private void ShowMenuScreen(GameObject screen)
    {
        HideMenuScreens();
        hud.SetActive(false);
        pauseScreen.SetActive(false);
        resultScreen.SetActive(false);
        screen.SetActive(true);
        RefreshAll();
        SelectDefault(screen);
    }

    private void HideMenuScreens()
    {
        for (var i = 0; i < menuScreens.Count; i++)
        {
            menuScreens[i].SetActive(false);
        }
    }

    private void RefreshStatistics()
    {
        if (statsText == null)
        {
            return;
        }

        statsText.text =
            "TOTAL PERTANDINGAN   " + PongPreferences.TotalMatches + "\n" +
            "LAWAN AI — MENANG    " + PongPreferences.AiWins + "\n" +
            "LAWAN AI — KALAH     " + PongPreferences.AiLosses + "\n" +
            "PVP — PEMAIN 1       " + PongPreferences.PlayerOneWins + "\n" +
            "PVP — PEMAIN 2       " + PongPreferences.PlayerTwoWins + "\n" +
            "RALLY TERPANJANG     " + PongPreferences.LongestRally;
    }

    private string GetQualityName(int index)
    {
        var names = QualitySettings.names;
        return names.Length == 0 ? "DEFAULT" : names[Mathf.Clamp(index, 0, names.Length - 1)].ToUpperInvariant();
    }

    private static string GetDifficultyName(PongAiDifficulty difficulty)
    {
        if (difficulty == PongAiDifficulty.Easy) return "MUDAH";
        if (difficulty == PongAiDifficulty.Hard) return "SULIT";
        return "NORMAL";
    }

    private static string GetEffectName(PongBallEffect effect)
    {
        switch (effect)
        {
            case PongBallEffect.NeonTrail: return "NEON TRAIL";
            case PongBallEffect.Spark: return "PERCIKAN";
            case PongBallEffect.Pulse: return "DENYUT";
            default: return "TANPA EFEK";
        }
    }

    private static string GetThemeName(PongUiTheme theme)
    {
        switch (theme)
        {
            case PongUiTheme.RetroMonochrome: return "RETRO MONOKROM";
            case PongUiTheme.MinimalModern: return "MINIMAL MODERN";
            default: return "NEON ARCADE";
        }
    }

    private static float RelativeLuminance(Color color)
    {
        return color.r * 0.2126f + color.g * 0.7152f + color.b * 0.0722f;
    }

    private void SelectDefault(GameObject screen)
    {
        Selectable selectable;
        if (EventSystem.current == null || !defaultSelections.TryGetValue(screen, out selectable) || selectable == null)
        {
            return;
        }

        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
