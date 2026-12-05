using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    const string VolumeKey = "DenzGames.Volume";
    const string BrightnessKey = "DenzGames.Brightness";
    const string QualityKey = "DenzGames.Quality";
    const string FullscreenKey = "DenzGames.Fullscreen";
    const string FpsKey = "DenzGames.TargetFps";
    const string WidthKey = "DenzGames.ResolutionWidth";
    const string HeightKey = "DenzGames.ResolutionHeight";
    const string AutoStartKey = "DenzGames.Survival.v2.AutoStart";
    const int TargetWidth = 1280;
    const int TargetHeight = 720;

    Font font;
    GameObject mainPanel;
    GameObject settingsPanel;
    GameObject modePanel;
    GameObject resultPanel;
    GameObject menuBackground;
    Canvas gameplayHud;
    Image brightnessOverlay;
    Text qualityText;
    Text fullscreenText;
    Text playButtonText;
    Text resolutionText;
    Text fpsText;
    Text resultText;
    Text waveText;
    SurvivalSession session;
    Button mainFirst;
    Button modeFirst;
    Button settingsFirst;
    Button resultFirst;
    bool menuOpen;
    bool hasStarted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    internal static void CreateMenu()
    {
        if (FindObjectOfType<MainMenuController>() != null)
            return;

        // A Screen Space - Overlay canvas must be separate from the scene HUD.
        GameObject menuObject = new GameObject("DenzGames Main Menu", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        menuObject.AddComponent<MainMenuController>();
    }

    void Awake()
    {
        Application.targetFrameRate = 60;
#if UNITY_2022_3_OR_NEWER
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        EnsureEventSystem();
        BuildInterface();
        ApplySavedSettings();
    }

    void Start()
    {
        PlayerHealth player = FindObjectOfType<PlayerHealth>();
        if (player != null && player.healthSlider != null)
            gameplayHud = player.healthSlider.GetComponentInParent<Canvas>();

        BindSession();
        ShowMainMenu();
        int autoStart = PlayerPrefs.GetInt(AutoStartKey, 0);
        PlayerPrefs.SetInt(AutoStartKey, 0);
        if (autoStart == 1)
        {
            ResumeGame();
        }
        else if (autoStart == -1)
            ShowModes();
    }

    void OnDisable()
    {
        UnbindSession();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel"))
        {
            if (resultPanel != null && resultPanel.activeSelf)
                return;
            if (menuOpen)
            {
                if ((settingsPanel != null && settingsPanel.activeSelf) || (modePanel != null && modePanel.activeSelf))
                    ShowMainMenu();
                else
                    ResumeGame();
            }
            else
                ShowMainMenu();
        }
    }

    void BuildInterface()
    {
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        menuBackground = CreateUiObject("Menu Background", transform, typeof(RawImage));
        Stretch(menuBackground.GetComponent<RectTransform>());
        RawImage background = menuBackground.GetComponent<RawImage>();
        background.texture = Resources.Load<Texture2D>("DenzGamesUI/SurvivalMenuBackground");
        if (background.texture == null)
            background.color = new Color(0.035f, 0.05f, 0.075f, 1f);

        GameObject brightnessObject = CreateUiObject("Brightness Overlay", transform, typeof(Image));
        Stretch(brightnessObject.GetComponent<RectTransform>());
        brightnessOverlay = brightnessObject.GetComponent<Image>();
        brightnessOverlay.raycastTarget = false;

        mainPanel = CreatePanel("Main Panel", transform, new Vector2(520f, 520f));
        CreateText("SURVIVAL SHOOTER", mainPanel.transform, new Vector2(0f, 170f), new Vector2(440f, 70f), 38, TextAnchor.MiddleCenter);
        Button playButton = CreateButton("MULAI BERMAIN", mainPanel.transform, 105f, ResumeGame);
        mainFirst = playButton;
        playButtonText = playButton.GetComponentInChildren<Text>();
        CreateButton("PILIH MODE", mainPanel.transform, 35f, ShowModes);
        CreateButton("PENGATURAN", mainPanel.transform, -35f, ShowSettings);
        CreateButton("KELUAR", mainPanel.transform, -105f, QuitGame);
        CreateText("WASD: bergerak  |  Mouse: arah  |  Klik kiri: menembak", mainPanel.transform, new Vector2(0f, -175f), new Vector2(460f, 55f), 16, TextAnchor.MiddleCenter);

        modePanel = CreatePanel("Mode Panel", transform, new Vector2(620f, 650f));
        CreateText("PILIH MODE", modePanel.transform, new Vector2(0f, 265f), new Vector2(500f, 60f), 34, TextAnchor.MiddleCenter);
        for (int i = 0; i < SurvivalProgress.ModeCount; i++)
        {
            int mode = i;
            Button modeButton = CreateButton("", modePanel.transform, 165f - i * 70f, delegate { SelectMode(mode); });
            if (i == 0) modeFirst = modeButton;
        }
        CreateButton("BUKA SEMUA", modePanel.transform, -145f, UnlockAllModes);
        CreateButton("RESET PROGRESS", modePanel.transform, -215f, ResetProgress);
        CreateButton("KEMBALI", modePanel.transform, -285f, ShowMainMenu);
        modePanel.SetActive(false);

        settingsPanel = CreatePanel("Settings Panel", transform, new Vector2(620f, 690f));
        CreateText("PENGATURAN", settingsPanel.transform, new Vector2(0f, 300f), new Vector2(500f, 60f), 34, TextAnchor.MiddleCenter);

        Button qualityButton = CreateButton("", settingsPanel.transform, 205f, CycleQuality);
        settingsFirst = qualityButton;
        qualityText = qualityButton.GetComponentInChildren<Text>();
        UpdateQualityText();

        Button fullscreenButton = CreateButton("", settingsPanel.transform, 145f, ToggleFullscreen);
        fullscreenText = fullscreenButton.GetComponentInChildren<Text>();
        UpdateFullscreenText();

        Button resolutionButton = CreateButton("", settingsPanel.transform, 85f, CycleResolution);
        resolutionText = resolutionButton.GetComponentInChildren<Text>();
        Button fpsButton = CreateButton("", settingsPanel.transform, 25f, CycleFps);
        fpsText = fpsButton.GetComponentInChildren<Text>();
        CreateSlider("VOLUME", settingsPanel.transform, -55f, 0f, 1f, PlayerPrefs.GetFloat(VolumeKey, 0.8f), SetVolume);
        CreateSlider("BRIGHTNESS", settingsPanel.transform, -125f, 0.35f, 1f, PlayerPrefs.GetFloat(BrightnessKey, 1f), SetBrightness);
        CreateButton("RESET DEFAULT", settingsPanel.transform, -215f, ResetSettings);
        CreateButton("KEMBALI", settingsPanel.transform, -285f, ShowMainMenu);
        settingsPanel.SetActive(false);

        resultPanel = CreatePanel("Result Panel", transform, new Vector2(540f, 440f));
        CreateText("HASIL PERMAINAN", resultPanel.transform, new Vector2(0f, 155f), new Vector2(450f, 60f), 34, TextAnchor.MiddleCenter);
        resultText = CreateText("", resultPanel.transform, new Vector2(0f, 65f), new Vector2(460f, 100f), 21, TextAnchor.MiddleCenter);
        resultFirst = CreateButton("COBA LAGI", resultPanel.transform, -35f, RestartSelectedMode);
        CreateButton("PILIH MODE", resultPanel.transform, -105f, ReloadToModes);
        CreateButton("MENU UTAMA", resultPanel.transform, -175f, ReloadToMenu);
        resultPanel.SetActive(false);

        waveText = CreateText("", transform, new Vector2(0f, 315f), new Vector2(500f, 55f), 22, TextAnchor.MiddleCenter);
        waveText.gameObject.SetActive(false);
    }

    GameObject CreatePanel(string name, Transform parent, Vector2 size)
    {
        GameObject panel = CreateUiObject(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.035f, 0.05f, 0.075f, 0.96f);
        return panel;
    }

    Button CreateButton(string label, Transform parent, float y, UnityAction action)
    {
        GameObject buttonObject = CreateUiObject(label + " Button", parent, typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(360f, 56f);
        rect.anchoredPosition = new Vector2(0f, y);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.42f, 0.58f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        CreateText(label, buttonObject.transform, Vector2.zero, rect.sizeDelta, 21, TextAnchor.MiddleCenter);
        return button;
    }

    void CreateSlider(string label, Transform parent, float y, float minimum, float maximum, float value, UnityAction<float> action)
    {
        CreateText(label, parent, new Vector2(-145f, y), new Vector2(150f, 45f), 18, TextAnchor.MiddleLeft);

        GameObject sliderObject = CreateUiObject(label + " Slider", parent, typeof(Slider));
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(270f, 36f);
        sliderRect.anchoredPosition = new Vector2(80f, y);

        GameObject background = CreateUiObject("Background", sliderObject.transform, typeof(Image));
        RectTransform backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 0.35f);
        backgroundRect.anchorMax = new Vector2(1f, 0.65f);
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = new Color(0.15f, 0.17f, 0.2f, 1f);

        GameObject fillArea = CreateUiObject("Fill Area", sliderObject.transform);
        Stretch(fillArea.GetComponent<RectTransform>());
        fillArea.GetComponent<RectTransform>().offsetMin = new Vector2(5f, 12f);
        fillArea.GetComponent<RectTransform>().offsetMax = new Vector2(-5f, -12f);
        GameObject fillObject = CreateUiObject("Fill", fillArea.transform, typeof(Image));
        Stretch(fillObject.GetComponent<RectTransform>());
        fillObject.GetComponent<Image>().color = new Color(0.15f, 0.75f, 0.92f, 1f);

        GameObject handleArea = CreateUiObject("Handle Slide Area", sliderObject.transform);
        Stretch(handleArea.GetComponent<RectTransform>());
        handleArea.GetComponent<RectTransform>().offsetMin = new Vector2(10f, 0f);
        handleArea.GetComponent<RectTransform>().offsetMax = new Vector2(-10f, 0f);
        GameObject handleObject = CreateUiObject("Handle", handleArea.transform, typeof(Image));
        RectTransform handleRect = handleObject.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(22f, 36f);
        handleObject.GetComponent<Image>().color = Color.white;

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fillObject.GetComponent<RectTransform>();
        slider.handleRect = handleRect;
        slider.targetGraphic = handleObject.GetComponent<Image>();
        slider.minValue = minimum;
        slider.maxValue = maximum;
        slider.value = value;
        slider.onValueChanged.AddListener(action);
    }

    Text CreateText(string value, Transform parent, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = CreateUiObject(value + " Text", parent, typeof(Text));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        return text;
    }

    static GameObject CreateUiObject(string name, Transform parent, params System.Type[] components)
    {
        System.Type[] allComponents = new System.Type[components.Length + 1];
        allComponents[0] = typeof(RectTransform);
        for (int i = 0; i < components.Length; i++)
            allComponents[i + 1] = components[i];

        GameObject result = new GameObject(name, allComponents);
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

    void ApplySavedSettings()
    {
        string[] qualityNames = QualitySettings.names;
        int defaultQuality = qualityNames.Length == 0 ? 0 : Mathf.Min(2, qualityNames.Length - 1);
        int quality = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, defaultQuality), 0, Mathf.Max(0, qualityNames.Length - 1));
        if (qualityNames.Length > 0)
            QualitySettings.SetQualityLevel(quality, true);

        bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, 0) == 1;
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        int width = PlayerPrefs.GetInt(WidthKey, TargetWidth);
        int height = PlayerPrefs.GetInt(HeightKey, TargetHeight);
        Screen.SetResolution(width, height, fullscreen);
        SetVolume(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        SetBrightness(PlayerPrefs.GetFloat(BrightnessKey, 1f));
        ApplyFps();
        UpdateQualityText();
        UpdateFullscreenText();
        UpdateAdvancedLabels();
    }

    void ShowMainMenu()
    {
        mainPanel.SetActive(true);
        menuBackground.SetActive(true);
        settingsPanel.SetActive(false);
        modePanel.SetActive(false);
        resultPanel.SetActive(false);
        SetGameplayHudVisible(false);
        if (playButtonText != null)
            playButtonText.text = hasStarted ? "LANJUTKAN" : "MULAI BERMAIN";
        menuOpen = true;
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        PlayerPrefs.Save();
        Select(mainFirst);
    }

    void ShowSettings()
    {
        mainPanel.SetActive(false);
        menuBackground.SetActive(true);
        modePanel.SetActive(false);
        resultPanel.SetActive(false);
        settingsPanel.SetActive(true);
        menuOpen = true;
        Select(settingsFirst);
    }

    void ResumeGame()
    {
        hasStarted = true;
        mainPanel.SetActive(false);
        menuBackground.SetActive(false);
        settingsPanel.SetActive(false);
        modePanel.SetActive(false);
        resultPanel.SetActive(false);
        SetGameplayHudVisible(true);
        menuOpen = false;
        Time.timeScale = 1f;
        if (session != null && !SurvivalSession.IsRunning) session.StartSession();
        PlayerPrefs.Save();
    }

    void SetGameplayHudVisible(bool visible)
    {
        // Keep the HUD scripts active for score and session management.
        if (gameplayHud != null)
            gameplayHud.enabled = visible;
        waveText.gameObject.SetActive(visible);
    }

    void CycleQuality()
    {
        string[] names = QualitySettings.names;
        if (names.Length == 0)
            return;
        int next = (QualitySettings.GetQualityLevel() + 1) % names.Length;
        QualitySettings.SetQualityLevel(next, true);
        PlayerPrefs.SetInt(QualityKey, next);
        PlayerPrefs.Save();
        UpdateQualityText();
    }

    void UpdateQualityText()
    {
        if (qualityText == null)
            return;
        string[] names = QualitySettings.names;
        int index = QualitySettings.GetQualityLevel();
        qualityText.text = names.Length > index ? "GRAFIK: " + names[index].ToUpperInvariant() : "GRAFIK";
    }

    void ToggleFullscreen()
    {
        bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 0;
        Screen.SetResolution(PlayerPrefs.GetInt(WidthKey, Screen.width), PlayerPrefs.GetInt(HeightKey, Screen.height), fullscreen);
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        UpdateFullscreenText();
    }

    void UpdateFullscreenText()
    {
        if (fullscreenText != null)
        {
            bool fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            fullscreenText.text = "FULLSCREEN: " + (fullscreen ? "ON" : "OFF");
        }
    }

    void ShowModes()
    {
        menuBackground.SetActive(true);
        mainPanel.SetActive(false);
        settingsPanel.SetActive(false);
        resultPanel.SetActive(false);
        modePanel.SetActive(true);
        menuOpen = true;
        RefreshModes();
        Select(modeFirst);
    }

    void RefreshModes()
    {
        Button[] buttons = modePanel.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < SurvivalProgress.ModeCount && i < buttons.Length; i++)
        {
            bool unlocked = SurvivalProgress.IsUnlocked(i);
            buttons[i].interactable = unlocked;
            buttons[i].GetComponentInChildren<Text>().text = unlocked
                ? SurvivalProgress.ModeNames[i].ToUpperInvariant() + "   GELOMBANG " + SurvivalProgress.BestWave(i) + "   SKOR " + SurvivalProgress.BestScore(i)
                : SurvivalProgress.ModeNames[i].ToUpperInvariant() + " — TERKUNCI";
        }
    }

    void SelectMode(int mode)
    {
        if (!SurvivalProgress.IsUnlocked(mode)) return;
        SurvivalProgress.SelectedMode = mode;
        PlayerPrefs.SetInt(AutoStartKey, 1);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UnlockAllModes() { SurvivalProgress.UnlockAll(); RefreshModes(); }
    void ResetProgress() { SurvivalProgress.ResetProgress(); RefreshModes(); }

    void BindSession()
    {
        UnbindSession();
        session = SurvivalSession.Instance != null ? SurvivalSession.Instance : FindObjectOfType<SurvivalSession>();
        if (session == null) return;
        session.WaveChanged += OnWaveChanged;
        session.Finished += OnSessionFinished;
    }

    void UnbindSession()
    {
        if (session == null) return;
        session.WaveChanged -= OnWaveChanged;
        session.Finished -= OnSessionFinished;
        session = null;
    }

    void OnWaveChanged(int wave)
    {
        if (waveText != null) waveText.text = SurvivalProgress.ModeNames[SurvivalProgress.SelectedMode].ToUpperInvariant() + "  |  GELOMBANG " + wave;
    }

    void OnSessionFinished(bool victory, int wave, int score)
    {
        Time.timeScale = 0f;
        menuBackground.SetActive(true);
        menuOpen = true;
        mainPanel.SetActive(false); modePanel.SetActive(false); settingsPanel.SetActive(false); resultPanel.SetActive(true);
        SetGameplayHudVisible(false);
        resultText.text = (victory ? "MODE SELESAI" : "ANDA TUMBANG") + "\nGELOMBANG " + wave + "  |  SKOR " + score;
        Select(resultFirst);
    }

    void RestartSelectedMode() { PlayerPrefs.SetInt(AutoStartKey, 1); PlayerPrefs.Save(); Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    void ReloadToModes() { PlayerPrefs.SetInt(AutoStartKey, -1); PlayerPrefs.Save(); Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    void ReloadToMenu() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }

    void CycleResolution()
    {
        Resolution[] list = Screen.resolutions;
        if (list.Length == 0) return;
        int width = PlayerPrefs.GetInt(WidthKey, Screen.width);
        int height = PlayerPrefs.GetInt(HeightKey, Screen.height);
        int index = 0;
        for (int i = 0; i < list.Length; i++) if (list[i].width == width && list[i].height == height) index = i;
        Resolution next = list[(index + 1) % list.Length];
        PlayerPrefs.SetInt(WidthKey, next.width); PlayerPrefs.SetInt(HeightKey, next.height);
        Screen.SetResolution(next.width, next.height, Screen.fullScreen);
        UpdateAdvancedLabels();
    }

    void CycleFps()
    {
        int mode = (PlayerPrefs.GetInt(FpsKey, 1) + 1) % 4;
        PlayerPrefs.SetInt(FpsKey, mode);
        ApplyFps(); UpdateAdvancedLabels();
    }

    void ApplyFps()
    {
        int[] rates = { 30, 60, 120, -1 };
        int value = rates[Mathf.Clamp(PlayerPrefs.GetInt(FpsKey, 1), 0, rates.Length - 1)];
        QualitySettings.vSyncCount = value < 0 ? 1 : 0;
        Application.targetFrameRate = value;
    }

    void UpdateAdvancedLabels()
    {
        int[] rates = { 30, 60, 120, -1 };
        int value = rates[Mathf.Clamp(PlayerPrefs.GetInt(FpsKey, 1), 0, rates.Length - 1)];
        if (resolutionText != null) resolutionText.text = "RESOLUSI: " + PlayerPrefs.GetInt(WidthKey, Screen.width) + " × " + PlayerPrefs.GetInt(HeightKey, Screen.height);
        if (fpsText != null) fpsText.text = "TARGET FPS: " + (value < 0 ? "VSYNC" : value + " FPS");
    }

    void ResetSettings()
    {
        PlayerPrefs.DeleteKey(VolumeKey); PlayerPrefs.DeleteKey(BrightnessKey); PlayerPrefs.DeleteKey(QualityKey); PlayerPrefs.DeleteKey(FullscreenKey); PlayerPrefs.DeleteKey(FpsKey); PlayerPrefs.DeleteKey(WidthKey); PlayerPrefs.DeleteKey(HeightKey);
        ApplySavedSettings(); UpdateAdvancedLabels();
    }

    void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    void SetBrightness(float value)
    {
        float normalized = Mathf.InverseLerp(0.35f, 1f, value);
        if (brightnessOverlay != null)
            brightnessOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.65f, 0f, normalized));
        PlayerPrefs.SetFloat(BrightnessKey, value);
    }

    void QuitGame()
    {
        PlayerPrefs.Save();
        Application.Quit();
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    static void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null)
            return;
        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        DontDestroyOnLoad(eventSystem);
    }

    static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
