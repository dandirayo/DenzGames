using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerDefenseUI : MonoBehaviour
{
    LevelManager manager;
    Font font;
    GameObject mainPanel;
    GameObject settingsPanel;
    GameObject hudPanel;
    GameObject resultPanel;
    GameObject towerPanel;
    Image brightnessOverlay;
    Text coinsText;
    Text livesText;
    Text waveText;
    Text levelText;
    Text speedText;
    Text pauseText;
    Text resultTitle;
    Text resultDetail;
    Text towerTitle;
    Text towerDetail;
    Text targetText;
    Text upgradeText;
    Text qualityText;
    Text fullscreenText;
    Text difficultyText;
    Text resolutionText;
    Text frameRateText;
    Text previewText;
    GameObject menuBackground;
    Button startWaveButton;
    Button nextButton;
    Button mainFirst;
    Button settingsFirst;
    Button resultFirst;
    Tower selectedTower;
    readonly List<Button> levelButtons = new List<Button>();
    readonly List<Text> levelButtonTexts = new List<Text>();

    public void Initialize(LevelManager levelManager)
    {
        manager = levelManager;
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        EnsureEventSystem();
        BuildInterface();
        ApplySettings();
        ShowMainMenu();
    }

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel")) && (manager.State == GameFlowState.PreparingWave || manager.State == GameFlowState.WaveActive || manager.State == GameFlowState.Paused))
            manager.TogglePause();
    }

    void BuildInterface()
    {
        GameObject canvasObject = new GameObject("Tower Defense Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        menuBackground = CreateUiObject("Original Menu Art", canvasObject.transform, typeof(RawImage));
        Stretch(menuBackground.GetComponent<RectTransform>());
        menuBackground.GetComponent<RawImage>().texture = Resources.Load<Texture2D>("DenzGamesUI/TowerMenuBackground");

        GameObject brightnessObject = CreateUiObject("Brightness Overlay", canvasObject.transform, typeof(Image));
        Stretch(brightnessObject.GetComponent<RectTransform>());
        brightnessOverlay = brightnessObject.GetComponent<Image>();
        brightnessOverlay.raycastTarget = false;

        BuildMainPanel(canvasObject.transform);
        BuildSettingsPanel(canvasObject.transform);
        BuildHud(canvasObject.transform);
        BuildTowerPanel(canvasObject.transform);
        BuildResultPanel(canvasObject.transform);
    }

    void BuildMainPanel(Transform parent)
    {
        mainPanel = CreatePanel("Main Menu", parent, new Vector2(720f, 720f));
        CreateText("TOWER DEFENSE 2.0", mainPanel.transform, new Vector2(0f, 285f), new Vector2(650f, 58f), 38, TextAnchor.MiddleCenter);
        CreateText("Pilih level dan pertahankan markas", mainPanel.transform, new Vector2(0f, 242f), new Vector2(620f, 35f), 18, TextAnchor.MiddleCenter);

        for (int i = 0; i < TowerDefenseData.CampaignLevelCount; i++)
        {
            int capturedIndex = i;
            Button button = CreateButton("", mainPanel.transform, 178f - i * 68f, delegate { manager.StartLevel(capturedIndex, false); });
            if (i == 0) mainFirst = button;
            levelButtons.Add(button);
            levelButtonTexts.Add(button.GetComponentInChildren<Text>());
        }

        Button endlessButton = CreateButton("PERTAHANAN TANPA AKHIR", mainPanel.transform, -176f, delegate
        {
            if (SaveService.IsEndlessUnlocked())
                manager.StartLevel(TowerDefenseData.CampaignLevelCount - 1, true);
        });
        levelButtons.Add(endlessButton);
        levelButtonTexts.Add(endlessButton.GetComponentInChildren<Text>());

        Button difficultyButton = CreateButton("", mainPanel.transform, -238f, CycleDifficulty);
        difficultyText = difficultyButton.GetComponentInChildren<Text>();
        CreateButton("PENGATURAN", mainPanel.transform, -296f, ShowSettings);
        CreateButton("KELUAR", mainPanel.transform, -342f, QuitGame, new Vector2(220f, 40f));
    }

    void BuildSettingsPanel(Transform parent)
    {
        settingsPanel = CreatePanel("Settings", parent, new Vector2(660f, 700f));
        CreateText("PENGATURAN", settingsPanel.transform, new Vector2(0f, 300f), new Vector2(520f, 55f), 34, TextAnchor.MiddleCenter);

        Button qualityButton = CreateButton("", settingsPanel.transform, 225f, CycleQuality);
        settingsFirst = qualityButton;
        qualityText = qualityButton.GetComponentInChildren<Text>();
        Button fullscreenButton = CreateButton("", settingsPanel.transform, 168f, ToggleFullscreen);
        fullscreenText = fullscreenButton.GetComponentInChildren<Text>();
        Button resolutionButton = CreateButton("", settingsPanel.transform, 111f, CycleResolution);
        resolutionText = resolutionButton.GetComponentInChildren<Text>();
        Button fpsButton = CreateButton("", settingsPanel.transform, 54f, CycleFrameRate);
        frameRateText = fpsButton.GetComponentInChildren<Text>();
        CreateSlider("MASTER", settingsPanel.transform, -15f, 0f, 1f, SaveService.Data.volume, SetVolume);
        CreateSlider("MUSIK", settingsPanel.transform, -70f, 0f, 1f, SaveService.Data.musicVolume, SetMusicVolume);
        CreateSlider("EFEK", settingsPanel.transform, -125f, 0f, 1f, SaveService.Data.sfxVolume, SetSfxVolume);
        CreateSlider("KECERAHAN", settingsPanel.transform, -180f, 0.35f, 1f, SaveService.Data.brightness, SetBrightness);
        CreateButton("BUKA SEMUA LEVEL", settingsPanel.transform, -245f, UnlockAllLevels);
        CreateButton("RESET PROGRESS", settingsPanel.transform, -300f, ResetProgress);
        CreateButton("KEMBALI", settingsPanel.transform, -345f, ShowMainMenu, new Vector2(220f, 40f));
        settingsPanel.SetActive(false);
        UpdateQualityText();
        UpdateFullscreenText();
        UpdateResolutionText();
        UpdateFrameRateText();
        UpdateDifficultyText();
    }

    void BuildHud(Transform parent)
    {
        hudPanel = CreateUiObject("HUD", parent, typeof(Image));
        RectTransform rect = hudPanel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, 78f);
        rect.anchoredPosition = Vector2.zero;
        hudPanel.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.08f, 0.92f);

        levelText = CreateText("", hudPanel.transform, new Vector2(-505f, -19f), new Vector2(250f, 30f), 20, TextAnchor.MiddleLeft);
        coinsText = CreateText("", hudPanel.transform, new Vector2(-500f, -51f), new Vector2(150f, 30f), 18, TextAnchor.MiddleLeft);
        livesText = CreateText("", hudPanel.transform, new Vector2(-335f, -51f), new Vector2(150f, 30f), 18, TextAnchor.MiddleLeft);
        waveText = CreateText("", hudPanel.transform, new Vector2(-170f, -51f), new Vector2(180f, 30f), 18, TextAnchor.MiddleLeft);
        previewText = CreateText("", hudPanel.transform, new Vector2(20f, -19f), new Vector2(500f, 28f), 14, TextAnchor.MiddleCenter);

        startWaveButton = CreateButton("MULAI GELOMBANG", hudPanel.transform, -39f, manager.StartNextWave, new Vector2(180f, 48f), new Vector2(185f, 0f));
        Button speedButton = CreateButton("", hudPanel.transform, -39f, manager.ToggleSpeed, new Vector2(105f, 48f), new Vector2(345f, 0f));
        speedText = speedButton.GetComponentInChildren<Text>();
        Button pauseButton = CreateButton("", hudPanel.transform, -39f, manager.TogglePause, new Vector2(105f, 48f), new Vector2(465f, 0f));
        pauseText = pauseButton.GetComponentInChildren<Text>();
        CreateButton("MENU", hudPanel.transform, -39f, manager.ExitToMenu, new Vector2(95f, 48f), new Vector2(570f, 0f));
        hudPanel.SetActive(false);
    }

    void BuildTowerPanel(Transform parent)
    {
        towerPanel = CreatePanel("Tower Details", parent, new Vector2(320f, 280f));
        RectTransform rect = towerPanel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-18f, 18f);
        towerTitle = CreateText("Menara", towerPanel.transform, new Vector2(0f, 100f), new Vector2(280f, 42f), 26, TextAnchor.MiddleCenter);
        towerDetail = CreateText("", towerPanel.transform, new Vector2(0f, 52f), new Vector2(270f, 50f), 17, TextAnchor.MiddleCenter);
        Button targetButton = CreateButton("", towerPanel.transform, 2f, CycleSelectedTarget, new Vector2(260f, 42f));
        targetText = targetButton.GetComponentInChildren<Text>();
        Button upgradeButton = CreateButton("", towerPanel.transform, -52f, UpgradeSelected, new Vector2(260f, 42f));
        upgradeText = upgradeButton.GetComponentInChildren<Text>();
        CreateButton("JUAL", towerPanel.transform, -106f, SellSelected, new Vector2(260f, 42f));
        towerPanel.SetActive(false);
    }

    void BuildResultPanel(Transform parent)
    {
        resultPanel = CreatePanel("Result", parent, new Vector2(520f, 450f));
        resultTitle = CreateText("", resultPanel.transform, new Vector2(0f, 135f), new Vector2(450f, 70f), 40, TextAnchor.MiddleCenter);
        resultDetail = CreateText("", resultPanel.transform, new Vector2(0f, 55f), new Vector2(440f, 80f), 24, TextAnchor.MiddleCenter);
        resultFirst = CreateButton("COBA LAGI", resultPanel.transform, -35f, manager.RetryLevel);
        nextButton = CreateButton("LEVEL BERIKUTNYA", resultPanel.transform, -100f, StartNextLevel);
        CreateButton("MENU UTAMA", resultPanel.transform, -165f, manager.ExitToMenu);
        resultPanel.SetActive(false);
    }

    public void ShowMainMenu()
    {
        mainPanel.SetActive(true);
        menuBackground.SetActive(true);
        settingsPanel.SetActive(false);
        hudPanel.SetActive(false);
        resultPanel.SetActive(false);
        towerPanel.SetActive(false);
        RefreshLevelButtons();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Select(mainFirst);
    }

    void ShowSettings()
    {
        mainPanel.SetActive(false);
        menuBackground.SetActive(true);
        settingsPanel.SetActive(true);
        Select(settingsFirst);
    }

    public void ShowGameplay()
    {
        mainPanel.SetActive(false);
        menuBackground.SetActive(false);
        settingsPanel.SetActive(false);
        resultPanel.SetActive(false);
        towerPanel.SetActive(false);
        hudPanel.SetActive(true);
    }

    public void ShowResult(bool victory, int stars)
    {
        hudPanel.SetActive(false);
        towerPanel.SetActive(false);
        resultPanel.SetActive(true);
        menuBackground.SetActive(true);
        resultTitle.text = victory ? "MENANG" : "KALAH";
        resultTitle.color = victory ? new Color(0.35f, 1f, 0.45f) : new Color(1f, 0.3f, 0.25f);
        resultDetail.text = victory ? new string('★', stars) + new string('☆', 3 - stars) + "\nMarkas berhasil dipertahankan" : "Markas telah dihancurkan";
        nextButton.gameObject.SetActive(victory && !manager.IsEndless && manager.LevelIndex + 1 < TowerDefenseData.CampaignLevelCount);
        Select(resultFirst);
    }

    public void RefreshHUD()
    {
        if (coinsText == null)
            return;
        coinsText.text = "KOIN  $" + manager.Coins;
        livesText.text = "MARKAS  " + manager.BaseHealth;
        waveText.text = manager.IsEndless ? "GELOMBANG  " + (manager.CurrentWave + 1) + " / ∞" : "GELOMBANG  " + (manager.CurrentWave + 1) + " / " + manager.WaveCount;
        levelText.text = manager.LevelName;
        startWaveButton.gameObject.SetActive(manager.State == GameFlowState.PreparingWave);
        speedText.text = manager.GameSpeed > 1f ? "CEPAT 2×" : "CEPAT 1×";
        pauseText.text = manager.State == GameFlowState.Paused ? "LANJUT" : "JEDA";
        previewText.text = manager.State == GameFlowState.PreparingWave ? manager.NextWavePreview : "";
    }

    public void ShowTowerDetails(Tower tower)
    {
        if (selectedTower != null && selectedTower != tower)
            selectedTower.SetRangeVisible(false);
        selectedTower = tower;
        if (tower == null)
        {
            HideTowerDetails();
            return;
        }
        towerPanel.SetActive(true);
        tower.SetRangeVisible(true);
        towerTitle.text = tower.DisplayName + "  Lv." + tower.UpgradeTier;
        towerDetail.text = "Harga jual $" + tower.SellValue;
        targetText.text = "TARGET: " + GetTargetModeName(tower.TargetMode);
        upgradeText.text = tower.UpgradeCost > 0 ? "TINGKATKAN  $" + tower.UpgradeCost : "LEVEL MAKSIMAL";
    }

    public void HideTowerDetails()
    {
        if (selectedTower != null)
            selectedTower.SetRangeVisible(false);
        selectedTower = null;
        if (towerPanel != null)
            towerPanel.SetActive(false);
    }

    void UpgradeSelected()
    {
        manager.TryUpgradeTower(selectedTower);
    }

    void SellSelected()
    {
        manager.SellTower(selectedTower);
    }

    void CycleSelectedTarget()
    {
        manager.CycleTowerTarget(selectedTower);
    }

    void StartNextLevel()
    {
        manager.StartLevel(manager.LevelIndex + 1, false);
    }

    void RefreshLevelButtons()
    {
        for (int i = 0; i < TowerDefenseData.CampaignLevelCount; i++)
        {
            bool unlocked = SaveService.IsLevelUnlocked(i);
            levelButtons[i].interactable = unlocked;
            int stars = SaveService.Data.levelStars[i];
            levelButtonTexts[i].text = unlocked ? (i + 1) + ". " + TowerDefenseData.GetLevel(i).name.ToUpperInvariant() + "   " + new string('★', stars) + new string('☆', 3 - stars) : (i + 1) + ". TERKUNCI";
        }
        int endlessIndex = levelButtons.Count - 1;
        levelButtons[endlessIndex].interactable = SaveService.IsEndlessUnlocked();
        levelButtonTexts[endlessIndex].text = SaveService.IsEndlessUnlocked() ? "PERTAHANAN TANPA AKHIR" : "TANPA AKHIR — TAMATKAN KAMPANYE";
    }

    static string GetTargetModeName(TowerTargetMode mode)
    {
        if (mode == TowerTargetMode.Closest) return "TERDEKAT";
        if (mode == TowerTargetMode.Strongest) return "TERKUAT";
        return "TERDEPAN";
    }

    void ApplySettings()
    {
        AudioListener.volume = SaveService.Data.volume;
        Screen.fullScreen = SaveService.Data.fullscreen;
        if (SaveService.Data.qualityLevel >= 0 && SaveService.Data.qualityLevel < QualitySettings.names.Length)
            QualitySettings.SetQualityLevel(SaveService.Data.qualityLevel, true);
        SetBrightness(SaveService.Data.brightness);
        Screen.SetResolution(SaveService.Data.resolutionWidth, SaveService.Data.resolutionHeight, SaveService.Data.fullscreen);
        ApplyFrameRate();
        UpdateQualityText();
        UpdateFullscreenText();
        UpdateResolutionText();
        UpdateFrameRateText();
        UpdateDifficultyText();
    }

    void SetVolume(float value)
    {
        AudioListener.volume = value;
        SaveService.Data.volume = value;
        SaveService.Save();
    }

    void SetBrightness(float value)
    {
        float normalized = Mathf.InverseLerp(0.35f, 1f, value);
        if (brightnessOverlay != null)
            brightnessOverlay.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.65f, 0f, normalized));
        SaveService.Data.brightness = value;
        SaveService.Save();
    }

    void SetMusicVolume(float value) { SaveService.Data.musicVolume = value; SaveService.Save(); }
    void SetSfxVolume(float value) { SaveService.Data.sfxVolume = value; SaveService.Save(); }

    void CycleQuality()
    {
        string[] names = QualitySettings.names;
        if (names.Length == 0)
            return;
        int next = (QualitySettings.GetQualityLevel() + 1) % names.Length;
        QualitySettings.SetQualityLevel(next, true);
        SaveService.Data.qualityLevel = next;
        SaveService.Save();
        UpdateQualityText();
    }

    void UpdateQualityText()
    {
        if (qualityText == null)
            return;
        string[] names = QualitySettings.names;
        int index = QualitySettings.GetQualityLevel();
        qualityText.text = index >= 0 && index < names.Length ? "GRAFIK: " + names[index].ToUpperInvariant() : "GRAFIK";
    }

    void ToggleFullscreen()
    {
        Screen.fullScreen = !Screen.fullScreen;
        SaveService.Data.fullscreen = Screen.fullScreen;
        SaveService.Save();
        UpdateFullscreenText();
    }

    void UpdateFullscreenText()
    {
        if (fullscreenText != null)
            fullscreenText.text = "FULLSCREEN: " + (Screen.fullScreen ? "ON" : "OFF");
    }

    void CycleDifficulty()
    {
        SaveService.Data.difficulty = (SaveService.Data.difficulty + 1) % 3;
        SaveService.Save();
        UpdateDifficultyText();
    }

    void UpdateDifficultyText()
    {
        if (difficultyText != null) difficultyText.text = "KESULITAN: " + ((TowerDifficulty)Mathf.Clamp(SaveService.Data.difficulty, 0, 2)).ToString().ToUpperInvariant();
    }

    void CycleResolution()
    {
        Resolution[] list = Screen.resolutions;
        if (list.Length == 0) return;
        int index = 0;
        for (int i = 0; i < list.Length; i++) if (list[i].width == SaveService.Data.resolutionWidth && list[i].height == SaveService.Data.resolutionHeight) index = i;
        Resolution next = list[(index + 1) % list.Length];
        SaveService.Data.resolutionWidth = next.width; SaveService.Data.resolutionHeight = next.height;
        Screen.SetResolution(next.width, next.height, SaveService.Data.fullscreen); SaveService.Save(); UpdateResolutionText();
    }

    void UpdateResolutionText() { if (resolutionText != null) resolutionText.text = "RESOLUSI: " + SaveService.Data.resolutionWidth + " × " + SaveService.Data.resolutionHeight; }
    void CycleFrameRate() { SaveService.Data.frameRateMode = (SaveService.Data.frameRateMode + 1) % 4; ApplyFrameRate(); SaveService.Save(); UpdateFrameRateText(); }
    void ApplyFrameRate() { int[] rates = { 30, 60, 120, -1 }; int rate = rates[Mathf.Clamp(SaveService.Data.frameRateMode, 0, 3)]; QualitySettings.vSyncCount = rate < 0 ? 1 : 0; Application.targetFrameRate = rate; }
    void UpdateFrameRateText() { int[] rates = { 30, 60, 120, -1 }; int rate = rates[Mathf.Clamp(SaveService.Data.frameRateMode, 0, 3)]; if (frameRateText != null) frameRateText.text = "TARGET FPS: " + (rate < 0 ? "VSYNC" : rate + " FPS"); }
    void UnlockAllLevels() { SaveService.UnlockAll(); RefreshLevelButtons(); }
    void ResetProgress() { SaveService.ResetProgress(); RefreshLevelButtons(); }

    void QuitGame()
    {
        SaveService.Save();
        Application.Quit();
    }

    GameObject CreatePanel(string name, Transform parent, Vector2 size)
    {
        GameObject panel = CreateUiObject(name, parent, typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.075f, 0.96f);
        return panel;
    }

    Button CreateButton(string label, Transform parent, float y, UnityAction action)
    {
        return CreateButton(label, parent, y, action, new Vector2(440f, 52f), Vector2.zero);
    }

    Button CreateButton(string label, Transform parent, float y, UnityAction action, Vector2 size)
    {
        return CreateButton(label, parent, y, action, size, Vector2.zero);
    }

    Button CreateButton(string label, Transform parent, float y, UnityAction action, Vector2 size, Vector2 xOffset)
    {
        GameObject buttonObject = CreateUiObject(label + " Button", parent, typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = new Vector2(xOffset.x, y + xOffset.y);
        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.1f, 0.45f, 0.62f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        CreateText(label, buttonObject.transform, Vector2.zero, size, 19, TextAnchor.MiddleCenter);
        return button;
    }

    void CreateSlider(string label, Transform parent, float y, float minimum, float maximum, float value, UnityAction<float> action)
    {
        CreateText(label, parent, new Vector2(-155f, y), new Vector2(160f, 42f), 18, TextAnchor.MiddleLeft);
        GameObject sliderObject = CreateUiObject(label + " Slider", parent, typeof(Slider));
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(280f, 36f);
        sliderRect.anchoredPosition = new Vector2(85f, y);

        GameObject background = CreateUiObject("Background", sliderObject.transform, typeof(Image));
        RectTransform backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.anchorMin = new Vector2(0f, 0.35f);
        backgroundRect.anchorMax = new Vector2(1f, 0.65f);
        backgroundRect.offsetMin = backgroundRect.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = new Color(0.15f, 0.18f, 0.22f, 1f);

        GameObject fillArea = CreateUiObject("Fill Area", sliderObject.transform);
        Stretch(fillArea.GetComponent<RectTransform>());
        fillArea.GetComponent<RectTransform>().offsetMin = new Vector2(5f, 12f);
        fillArea.GetComponent<RectTransform>().offsetMax = new Vector2(-5f, -12f);
        GameObject fillObject = CreateUiObject("Fill", fillArea.transform, typeof(Image));
        Stretch(fillObject.GetComponent<RectTransform>());
        fillObject.GetComponent<Image>().color = new Color(0.2f, 0.8f, 0.95f, 1f);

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
        System.Type[] all = new System.Type[components.Length + 1];
        all[0] = typeof(RectTransform);
        for (int i = 0; i < components.Length; i++)
            all[i + 1] = components[i];
        GameObject result = new GameObject(name, all);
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
}
