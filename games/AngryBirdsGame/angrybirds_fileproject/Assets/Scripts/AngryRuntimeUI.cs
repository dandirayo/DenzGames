using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class AngryRuntimeUI : MonoBehaviour
{
    const string AutoStartKey = "DenzGames.Angry.v2.AutoStart";
    static readonly Color PanelColor = new Color(0.14f, 0.09f, 0.035f, 0.94f);
    static readonly Color ButtonColor = new Color(0.82f, 0.34f, 0.08f, 1f);

    GameController controller;
    Font font;
    Canvas canvas;
    GameObject background;
    GameObject mainPanel;
    GameObject levelPanel;
    GameObject settingsPanel;
    GameObject pausePanel;
    GameObject resultPanel;
    GameObject confirmPanel;
    GameObject hud;
    Image brightnessOverlay;
    Text hudText;
    Text resultTitle;
    Text resultDetail;
    Text qualityText;
    Text resolutionText;
    Text fullscreenText;
    Text frameRateText;
    Button nextButton;
    Button mainFirst;
    Button levelFirst;
    Button settingsFirst;
    Button pauseFirst;
    Action confirmAction;
    Coroutine resolutionTrial;
    int previousWidth;
    int previousHeight;
    bool previousFullscreen;
    bool paused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        GameController game = FindObjectOfType<GameController>();
        if (game != null && game.GetComponent<AngryRuntimeUI>() == null)
            game.gameObject.AddComponent<AngryRuntimeUI>();
    }

    void Awake()
    {
        controller = GetComponent<GameController>();
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        AngryGameSettings.Load();
        EnsureEventSystem();
        BuildInterface();
        controller.LevelFinished += ShowResult;
        controller.HudChanged += RefreshHud;
    }

    IEnumerator Start()
    {
        yield return null;
        int autoStart = PlayerPrefs.GetInt(AutoStartKey, -1);
        PlayerPrefs.SetInt(AutoStartKey, -1);
        PlayerPrefs.Save();
        if (autoStart == -2)
            ShowLevelSelect();
        else if (autoStart >= 0 && AngryProgress.IsUnlocked(autoStart))
            StartLevel(autoStart);
        else
            ShowMainMenu();
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetButtonDown("Cancel")) return;
        if (confirmPanel.activeSelf)
        {
            CloseConfirm();
            return;
        }
        if (settingsPanel.activeSelf && paused)
        {
            ReturnToPause();
            return;
        }
        if (settingsPanel.activeSelf || levelPanel.activeSelf)
        {
            ShowMainMenu();
            return;
        }
        if (!controller.IsPlaying && !paused) return;
        if (paused) Resume(); else Pause();
    }

    void BuildInterface()
    {
        GameObject canvasObject = UiObject("Angry Birds UI", transform, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        background = UiObject("Menu Background", canvasObject.transform, typeof(RawImage));
        Stretch(background.GetComponent<RectTransform>());
        background.GetComponent<RawImage>().texture = Resources.Load<Texture2D>("DenzGamesUI/AngryMenuBackground");
        background.GetComponent<RawImage>().color = Color.white;

        mainPanel = Panel("Menu Utama", canvasObject.transform, new Vector2(510f, 590f));
        TextAt("TANTANGAN KETAPEL", mainPanel.transform, 0f, 220f, 420f, 70f, 38);
        TextAt("Taklukkan benteng dengan burung sesedikit mungkin", mainPanel.transform, 0f, 168f, 440f, 45f, 16);
        mainFirst = ButtonAt("MULAI", mainPanel.transform, 82f, delegate { StartLevel(Mathf.Min(AngryProgress.LastSelected, AngryProgress.HighestUnlocked)); });
        ButtonAt("PILIH LEVEL", mainPanel.transform, 17f, ShowLevelSelect);
        ButtonAt("PENGATURAN", mainPanel.transform, -48f, ShowSettings);
        ButtonAt("KELUAR", mainPanel.transform, -113f, Quit);
        TextAt("Mouse: tarik ketapel  |  Klik saat terbang: kemampuan khusus", mainPanel.transform, 0f, -205f, 450f, 60f, 15);

        levelPanel = Panel("Pilih Level", canvasObject.transform, new Vector2(650f, 680f));
        TextAt("PILIH TANTANGAN", levelPanel.transform, 0f, 285f, 520f, 55f, 34);
        for (int i = 0; i < AngryProgress.LevelCount; i++)
        {
            int captured = i;
            Button button = ButtonAt("", levelPanel.transform, 195f - i * 62f, delegate { StartLevel(captured); });
            if (i == 0) levelFirst = button;
        }
        ButtonAt("BUKA SEMUA", levelPanel.transform, -145f, ConfirmUnlockAll);
        ButtonAt("RESET PROGRESS", levelPanel.transform, -205f, ConfirmResetProgress);
        ButtonAt("KEMBALI", levelPanel.transform, -265f, ShowMainMenu);

        settingsPanel = Panel("Pengaturan", canvasObject.transform, new Vector2(760f, 700f));
        TextAt("PENGATURAN", settingsPanel.transform, 0f, 300f, 580f, 55f, 34);
        SliderAt("MASTER", settingsPanel.transform, 215f, AngryGameSettings.Data.masterVolume, delegate(float v) { AngryGameSettings.Data.masterVolume = v; SettingsChanged(); });
        SliderAt("MUSIK", settingsPanel.transform, 155f, AngryGameSettings.Data.musicVolume, delegate(float v) { AngryGameSettings.Data.musicVolume = v; SettingsChanged(); });
        SliderAt("EFEK", settingsPanel.transform, 95f, AngryGameSettings.Data.sfxVolume, delegate(float v) { AngryGameSettings.Data.sfxVolume = v; SettingsChanged(); });
        SliderAt("BRIGHTNESS", settingsPanel.transform, 35f, AngryGameSettings.Data.brightness, SetBrightness);
        settingsFirst = ButtonAt("", settingsPanel.transform, -40f, CycleQuality);
        qualityText = settingsFirst.GetComponentInChildren<Text>();
        Button resolutionButton = ButtonAt("", settingsPanel.transform, -100f, CycleResolution);
        resolutionText = resolutionButton.GetComponentInChildren<Text>();
        Button fullscreenButton = ButtonAt("", settingsPanel.transform, -160f, ToggleFullscreen);
        fullscreenText = fullscreenButton.GetComponentInChildren<Text>();
        Button fpsButton = ButtonAt("", settingsPanel.transform, -220f, CycleFrameRate);
        frameRateText = fpsButton.GetComponentInChildren<Text>();
        ButtonAt("RESET DEFAULT", settingsPanel.transform, -280f, ConfirmResetSettings);
        ButtonAt("KEMBALI", settingsPanel.transform, -340f, ShowMainMenu);

        pausePanel = Panel("Jeda", canvasObject.transform, new Vector2(480f, 440f));
        TextAt("PERMAINAN DIJEDA", pausePanel.transform, 0f, 155f, 400f, 55f, 32);
        pauseFirst = ButtonAt("LANJUTKAN", pausePanel.transform, 65f, Resume);
        ButtonAt("ULANGI LEVEL", pausePanel.transform, 0f, RestartLevel);
        ButtonAt("PENGATURAN", pausePanel.transform, -65f, ShowSettingsFromPause);
        ButtonAt("MENU UTAMA", pausePanel.transform, -130f, ReturnToMenu);

        resultPanel = Panel("Hasil", canvasObject.transform, new Vector2(520f, 500f));
        resultTitle = TextAt("", resultPanel.transform, 0f, 175f, 440f, 60f, 38);
        resultDetail = TextAt("", resultPanel.transform, 0f, 95f, 440f, 90f, 20);
        nextButton = ButtonAt("LEVEL BERIKUTNYA", resultPanel.transform, 5f, NextLevel);
        ButtonAt("ULANGI", resultPanel.transform, -65f, RestartLevel);
        ButtonAt("PILIH LEVEL", resultPanel.transform, -135f, ReloadToLevelSelect);
        ButtonAt("MENU UTAMA", resultPanel.transform, -205f, ReturnToMenu);

        confirmPanel = Panel("Konfirmasi", canvasObject.transform, new Vector2(520f, 310f));
        TextAt("APAKAH ANDA YAKIN?", confirmPanel.transform, 0f, 95f, 440f, 55f, 28);
        ButtonAt("YA", confirmPanel.transform, 10f, ConfirmYes);
        ButtonAt("BATAL", confirmPanel.transform, -60f, CloseConfirm);

        hud = UiObject("HUD", canvasObject.transform, typeof(Image));
        RectTransform hudRect = hud.GetComponent<RectTransform>();
        hudRect.anchorMin = new Vector2(0f, 1f);
        hudRect.anchorMax = new Vector2(1f, 1f);
        hudRect.pivot = new Vector2(0.5f, 1f);
        hudRect.sizeDelta = new Vector2(0f, 58f);
        hudRect.anchoredPosition = Vector2.zero;
        hud.GetComponent<Image>().color = new Color(0.08f, 0.045f, 0.015f, 0.82f);
        hudText = TextAt("", hud.transform, 0f, 0f, 1100f, 58f, 20);
        RectTransform textRect = hudText.rectTransform;
        textRect.anchorMin = textRect.anchorMax = new Vector2(0.5f, 0.5f);

        GameObject overlay = UiObject("Brightness", canvasObject.transform, typeof(Image));
        Stretch(overlay.GetComponent<RectTransform>());
        brightnessOverlay = overlay.GetComponent<Image>();
        brightnessOverlay.raycastTarget = false;
        overlay.transform.SetAsLastSibling();
        SetBrightness(AngryGameSettings.Data.brightness);
        RefreshSettingLabels();
        HideAll();
    }

    void ShowMainMenu()
    {
        paused = false;
        controller.PrepareForMenu();
        HideAll();
        background.SetActive(true);
        mainPanel.SetActive(true);
        Select(mainFirst);
    }

    void ShowLevelSelect()
    {
        HideAll();
        background.SetActive(true);
        levelPanel.SetActive(true);
        RefreshLevelButtons();
        Select(levelFirst);
    }

    void ShowSettings()
    {
        HideAll();
        background.SetActive(true);
        settingsPanel.SetActive(true);
        RefreshSettingLabels();
        Select(settingsFirst);
    }

    void ShowSettingsFromPause()
    {
        ShowSettings();
        paused = true;
    }

    void ReturnToPause()
    {
        HideAll();
        hud.SetActive(true);
        pausePanel.SetActive(true);
        Select(pauseFirst);
    }

    void StartLevel(int level)
    {
        if (!AngryProgress.IsUnlocked(level)) return;
        paused = false;
        HideAll();
        hud.SetActive(true);
        controller.BeginLevel(level);
        RefreshHud();
    }

    void Pause()
    {
        paused = true;
        controller.SetPaused(true);
        pausePanel.SetActive(true);
        Select(pauseFirst);
    }

    void Resume()
    {
        paused = false;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        background.SetActive(false);
        hud.SetActive(true);
        controller.SetPaused(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    void ShowResult(bool victory, int stars, int score)
    {
        HideAll();
        background.SetActive(true);
        resultPanel.SetActive(true);
        resultTitle.text = victory ? "LEVEL SELESAI!" : "COBA LAGI";
        resultDetail.text = victory
            ? new string('★', stars) + new string('☆', 3 - stars) + "\nSKOR " + score
            : "Burung habis sebelum semua target jatuh.";
        nextButton.gameObject.SetActive(victory && controller.CurrentLevel + 1 < AngryProgress.LevelCount);
        Select(nextButton.gameObject.activeSelf ? nextButton : nextButton.transform.parent.GetComponentInChildren<Button>());
    }

    void RefreshHud()
    {
        if (hudText == null) return;
        hudText.text = AngryProgress.LevelNames[controller.CurrentLevel].ToUpperInvariant()
            + "     BURUNG: " + controller.BirdsRemaining
            + "     TARGET: " + controller.EnemiesRemaining
            + "     SKOR: " + controller.Score;
    }

    void RefreshLevelButtons()
    {
        Button[] buttons = levelPanel.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < AngryProgress.LevelCount && i < buttons.Length; i++)
        {
            bool unlocked = AngryProgress.IsUnlocked(i);
            int stars = AngryProgress.GetStars(i);
            buttons[i].interactable = unlocked;
            buttons[i].GetComponentInChildren<Text>().text = unlocked
                ? (i + 1) + ". " + AngryProgress.LevelNames[i].ToUpperInvariant() + "   " + new string('★', stars) + new string('☆', 3 - stars)
                : (i + 1) + ". TERKUNCI";
        }
    }

    void SettingsChanged()
    {
        AngryGameSettings.Save();
        AngryGameSettings.Apply(false);
    }

    void SetBrightness(float value)
    {
        AngryGameSettings.Data.brightness = Mathf.Clamp(value, 0.35f, 1f);
        float normalized = Mathf.InverseLerp(0.35f, 1f, AngryGameSettings.Data.brightness);
        if (brightnessOverlay != null)
            brightnessOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.65f, 0f, normalized));
        AngryGameSettings.Save();
    }

    void CycleQuality()
    {
        if (QualitySettings.names.Length == 0) return;
        AngryGameSettings.Data.qualityIndex = (AngryGameSettings.Data.qualityIndex + 1) % QualitySettings.names.Length;
        SettingsChanged();
        RefreshSettingLabels();
    }

    void CycleResolution()
    {
        Resolution[] resolutions = Screen.resolutions;
        if (resolutions.Length == 0) return;
        previousWidth = Screen.width;
        previousHeight = Screen.height;
        previousFullscreen = Screen.fullScreen;
        int current = 0;
        for (int i = 0; i < resolutions.Length; i++)
            if (resolutions[i].width == AngryGameSettings.Data.resolutionWidth && resolutions[i].height == AngryGameSettings.Data.resolutionHeight) current = i;
        Resolution next = resolutions[(current + 1) % resolutions.Length];
        AngryGameSettings.Data.resolutionWidth = next.width;
        AngryGameSettings.Data.resolutionHeight = next.height;
        AngryGameSettings.Apply(true);
        AngryGameSettings.Save();
        RefreshSettingLabels();
        if (resolutionTrial != null) StopCoroutine(resolutionTrial);
        resolutionTrial = StartCoroutine(ResolutionCountdown());
    }

    IEnumerator ResolutionCountdown()
    {
        ShowConfirm(delegate { resolutionTrial = null; });
        float remaining = 10f;
        while (remaining > 0f && confirmPanel.activeSelf)
        {
            remaining -= Time.unscaledDeltaTime;
            yield return null;
        }
        if (resolutionTrial != null)
        {
            AngryGameSettings.Data.resolutionWidth = previousWidth;
            AngryGameSettings.Data.resolutionHeight = previousHeight;
            AngryGameSettings.Data.fullscreen = previousFullscreen;
            AngryGameSettings.Apply(true);
            AngryGameSettings.Save();
            CloseConfirm();
            resolutionTrial = null;
        }
    }

    void ToggleFullscreen()
    {
        AngryGameSettings.Data.fullscreen = !AngryGameSettings.Data.fullscreen;
        AngryGameSettings.Apply(true);
        AngryGameSettings.Save();
        RefreshSettingLabels();
    }

    void CycleFrameRate()
    {
        AngryGameSettings.Data.frameRateMode = (AngryGameSettings.Data.frameRateMode + 1) % 4;
        SettingsChanged();
        RefreshSettingLabels();
    }

    void RefreshSettingLabels()
    {
        if (qualityText != null)
        {
            string[] names = QualitySettings.names;
            qualityText.text = names.Length == 0 ? "GRAFIK" : "GRAFIK: " + names[Mathf.Clamp(AngryGameSettings.Data.qualityIndex, 0, names.Length - 1)].ToUpperInvariant();
        }
        if (resolutionText != null) resolutionText.text = "RESOLUSI: " + AngryGameSettings.Data.resolutionWidth + " × " + AngryGameSettings.Data.resolutionHeight;
        if (fullscreenText != null) fullscreenText.text = "FULLSCREEN: " + (AngryGameSettings.Data.fullscreen ? "ON" : "OFF");
        if (frameRateText != null) frameRateText.text = "TARGET FPS: " + AngryGameSettings.FrameRateLabel;
    }

    void ConfirmUnlockAll() { ShowConfirm(delegate { AngryProgress.UnlockAll(); ShowLevelSelect(); }); }
    void ConfirmResetProgress() { ShowConfirm(delegate { AngryProgress.Reset(); ShowLevelSelect(); }); }
    void ConfirmResetSettings() { ShowConfirm(delegate { AngryGameSettings.ResetDefaults(); SetBrightness(AngryGameSettings.Data.brightness); RefreshSettingLabels(); ShowSettings(); }); }

    void ShowConfirm(Action action)
    {
        confirmAction = action;
        confirmPanel.SetActive(true);
        Select(confirmPanel.GetComponentInChildren<Button>());
    }

    void ConfirmYes()
    {
        Action action = confirmAction;
        confirmAction = null;
        confirmPanel.SetActive(false);
        if (action != null) action();
    }

    void CloseConfirm()
    {
        confirmAction = null;
        confirmPanel.SetActive(false);
    }

    void RestartLevel() { ReloadAndStart(controller.CurrentLevel); }
    void NextLevel() { ReloadAndStart(Mathf.Min(controller.CurrentLevel + 1, AngryProgress.LevelCount - 1)); }
    void ReloadToLevelSelect() { PlayerPrefs.SetInt(AutoStartKey, -2); SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    void ReturnToMenu() { PlayerPrefs.SetInt(AutoStartKey, -1); SceneManager.LoadScene(SceneManager.GetActiveScene().name); }

    void ReloadAndStart(int level)
    {
        PlayerPrefs.SetInt(AutoStartKey, level);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Quit()
    {
        AngryGameSettings.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void HideAll()
    {
        background.SetActive(false);
        mainPanel.SetActive(false);
        levelPanel.SetActive(false);
        settingsPanel.SetActive(false);
        pausePanel.SetActive(false);
        resultPanel.SetActive(false);
        confirmPanel.SetActive(false);
        hud.SetActive(false);
    }

    GameObject Panel(string name, Transform parent, Vector2 size)
    {
        GameObject panel = UiObject(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        panel.GetComponent<Image>().color = PanelColor;
        return panel;
    }

    Button ButtonAt(string label, Transform parent, float y, UnityAction action)
    {
        GameObject obj = UiObject(label + " Button", parent, typeof(Image), typeof(Button));
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(440f, 50f);
        rect.anchoredPosition = new Vector2(0f, y);
        Image image = obj.GetComponent<Image>();
        image.color = ButtonColor;
        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        TextAt(label, obj.transform, 0f, 0f, 420f, 48f, 19);
        return button;
    }

    void SliderAt(string label, Transform parent, float y, float value, UnityAction<float> action)
    {
        TextAt(label, parent, -220f, y, 180f, 40f, 17);
        GameObject sliderObject = UiObject(label + " Slider", parent, typeof(Slider));
        RectTransform rect = sliderObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(360f, 34f);
        rect.anchoredPosition = new Vector2(90f, y);
        GameObject backgroundObject = UiObject("Background", sliderObject.transform, typeof(Image));
        Stretch(backgroundObject.GetComponent<RectTransform>());
        backgroundObject.GetComponent<Image>().color = new Color(0.12f, 0.07f, 0.02f, 1f);
        GameObject fill = UiObject("Fill", sliderObject.transform, typeof(Image));
        Stretch(fill.GetComponent<RectTransform>());
        fill.GetComponent<Image>().color = new Color(1f, 0.65f, 0.12f, 1f);
        GameObject handle = UiObject("Handle", sliderObject.transform, typeof(Image));
        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(24f, 38f);
        handle.GetComponent<Image>().color = Color.white;
        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = label == "BRIGHTNESS" ? 0.35f : 0f;
        slider.maxValue = 1f;
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handleRect;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.value = value;
        slider.onValueChanged.AddListener(action);
    }

    Text TextAt(string value, Transform parent, float x, float y, float width, float height, int size)
    {
        GameObject obj = UiObject(value + " Text", parent, typeof(Text));
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
        Text text = obj.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 12;
        text.resizeTextMaxSize = size;
        return text;
    }

    static GameObject UiObject(string name, Transform parent, params Type[] components)
    {
        Type[] types = new Type[components.Length + 1];
        types[0] = typeof(RectTransform);
        for (int i = 0; i < components.Length; i++) types[i + 1] = components[i];
        GameObject result = new GameObject(name, types);
        result.transform.SetParent(parent, false);
        return result;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }

    void OnDestroy()
    {
        if (controller != null)
        {
            controller.LevelFinished -= ShowResult;
            controller.HudChanged -= RefreshHud;
        }
        Time.timeScale = 1f;
    }
}
