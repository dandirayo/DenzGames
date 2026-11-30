using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class RunnerRuntimeUI : MonoBehaviour
{
    const string AutoStartKey = "DenzGames.Runner.v2.AutoStart";
    static readonly Color PanelColor = new Color(0.035f, 0.08f, 0.16f, 0.94f);
    static readonly Color ButtonColor = new Color(0.92f, 0.32f, 0.28f, 1f);

    CharacterMoveController character;
    Font font;
    GameObject background;
    GameObject mainPanel;
    GameObject routesPanel;
    GameObject settingsPanel;
    GameObject pausePanel;
    GameObject resultPanel;
    Image brightness;
    Text resultText;
    Text qualityText;
    Text resolutionText;
    Text fullscreenText;
    Text fpsText;
    Button mainFirst;
    Button routeFirst;
    Button settingsFirst;
    bool running;
    bool paused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        CharacterMoveController player = FindObjectOfType<CharacterMoveController>();
        if (player != null && FindObjectOfType<RunnerRuntimeUI>() == null)
            player.gameObject.AddComponent<RunnerRuntimeUI>();
    }

    void Awake()
    {
        character = GetComponent<CharacterMoveController>();
        character.GameEnded += ShowResult;
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        EnsureEventSystem();
        RunnerSettings.Apply(false);
        Build();
        Time.timeScale = 0f;
    }

    void Start()
    {
        int autoStart = PlayerPrefs.GetInt(AutoStartKey, 0);
        PlayerPrefs.SetInt(AutoStartKey, 0);
        if (autoStart == 1) StartRun(); else ShowMain();
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetButtonDown("Cancel")) return;
        if (settingsPanel.activeSelf)
        {
            if (paused) ShowPause(); else ShowMain();
        }
        else if (routesPanel.activeSelf) ShowMain();
        else if (running)
        {
            if (paused) Resume(); else ShowPause();
        }
    }

    void Build()
    {
        GameObject canvasObject = Obj("Runner UI", transform, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 220;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);

        background = Obj("Background", canvasObject.transform, typeof(RawImage));
        Stretch(background.GetComponent<RectTransform>());
        background.GetComponent<RawImage>().texture = Resources.Load<Texture2D>("DenzGamesUI/RunnerMenuBackground");

        mainPanel = Panel("Menu Utama", canvasObject.transform, new Vector2(520f, 570f));
        TextAt("LARI KOTA", mainPanel.transform, 220f, 42);
        TextAt("Lewati rintangan, kumpulkan koin, pecahkan rekor.", mainPanel.transform, 160f, 17);
        mainFirst = ButtonAt("MULAI", mainPanel.transform, 70f, StartRun);
        ButtonAt("PILIH RUTE", mainPanel.transform, 5f, ShowRoutes);
        ButtonAt("PENGATURAN", mainPanel.transform, -60f, ShowSettings);
        ButtonAt("KELUAR", mainPanel.transform, -125f, Quit);
        TextAt("Panah/stick: bergerak  |  Space/A: lompat  |  Esc/Start: jeda", mainPanel.transform, -215f, 15);

        routesPanel = Panel("Rute", canvasObject.transform, new Vector2(620f, 590f));
        TextAt("PILIH RUTE", routesPanel.transform, 230f, 34);
        for (int i = 0; i < RunnerProgress.RouteCount; i++)
        {
            int route = i;
            Button button = ButtonAt("", routesPanel.transform, 130f - i * 75f, delegate { SelectRoute(route); });
            if (i == 0) routeFirst = button;
        }
        ButtonAt("BUKA SEMUA", routesPanel.transform, -120f, delegate { RunnerProgress.UnlockAll(); RefreshRoutes(); });
        ButtonAt("RESET PROGRESS", routesPanel.transform, -185f, delegate { RunnerProgress.ResetProgress(); RefreshRoutes(); });
        ButtonAt("KEMBALI", routesPanel.transform, -250f, ShowMain);

        settingsPanel = Panel("Pengaturan", canvasObject.transform, new Vector2(720f, 690f));
        TextAt("PENGATURAN", settingsPanel.transform, 295f, 34);
        SliderAt("MASTER", settingsPanel.transform, 220f, RunnerSettings.Master, delegate(float v) { RunnerSettings.Master = v; });
        SliderAt("MUSIK", settingsPanel.transform, 165f, RunnerSettings.Music, delegate(float v) { RunnerSettings.Music = v; });
        SliderAt("EFEK", settingsPanel.transform, 110f, RunnerSettings.Sfx, delegate(float v) { RunnerSettings.Sfx = v; });
        SliderAt("BRIGHTNESS", settingsPanel.transform, 55f, RunnerSettings.Brightness, SetBrightness);
        settingsFirst = ButtonAt("", settingsPanel.transform, -20f, CycleQuality); qualityText = settingsFirst.GetComponentInChildren<Text>();
        Button b = ButtonAt("", settingsPanel.transform, -80f, CycleResolution); resolutionText = b.GetComponentInChildren<Text>();
        b = ButtonAt("", settingsPanel.transform, -140f, ToggleFullscreen); fullscreenText = b.GetComponentInChildren<Text>();
        b = ButtonAt("", settingsPanel.transform, -200f, CycleFps); fpsText = b.GetComponentInChildren<Text>();
        ButtonAt("RESET DEFAULT", settingsPanel.transform, -260f, ResetSettings);
        ButtonAt("KEMBALI", settingsPanel.transform, -320f, delegate { if (paused) ShowPause(); else ShowMain(); });

        pausePanel = Panel("Jeda", canvasObject.transform, new Vector2(480f, 420f));
        TextAt("PERMAINAN DIJEDA", pausePanel.transform, 150f, 32);
        ButtonAt("LANJUTKAN", pausePanel.transform, 60f, Resume);
        ButtonAt("ULANGI", pausePanel.transform, -5f, Restart);
        ButtonAt("PENGATURAN", pausePanel.transform, -70f, ShowSettings);
        ButtonAt("MENU UTAMA", pausePanel.transform, -135f, ReloadMenu);

        resultPanel = Panel("Hasil", canvasObject.transform, new Vector2(520f, 450f));
        TextAt("LARI SELESAI", resultPanel.transform, 155f, 36);
        resultText = TextAt("", resultPanel.transform, 80f, 22);
        ButtonAt("COBA LAGI", resultPanel.transform, -20f, Restart);
        ButtonAt("PILIH RUTE", resultPanel.transform, -85f, ReloadMenu);
        ButtonAt("MENU UTAMA", resultPanel.transform, -150f, ReloadMenu);

        GameObject overlay = Obj("Brightness", canvasObject.transform, typeof(Image));
        Stretch(overlay.GetComponent<RectTransform>());
        brightness = overlay.GetComponent<Image>();
        brightness.raycastTarget = false;
        overlay.transform.SetAsLastSibling();
        SetBrightness(RunnerSettings.Brightness);
        HidePanels();
        RefreshSettings();
    }

    void ShowMain()
    {
        running = false; paused = false; Time.timeScale = 0f;
        HidePanels(); background.SetActive(true); mainPanel.SetActive(true); Select(mainFirst);
    }

    void ShowRoutes()
    {
        HidePanels(); background.SetActive(true); routesPanel.SetActive(true); RefreshRoutes(); Select(routeFirst);
    }

    void ShowSettings()
    {
        HidePanels(); background.SetActive(true); settingsPanel.SetActive(true); RefreshSettings(); Select(settingsFirst);
    }

    void ShowPause()
    {
        paused = true; GameManager.SetPaused(true); HidePanels(); pausePanel.SetActive(true);
        Select(pausePanel.GetComponentInChildren<Button>());
    }

    void StartRun()
    {
        running = true; paused = false; HidePanels(); GameManager.SetPaused(false); EventSystem.current.SetSelectedGameObject(null);
    }

    void Resume() { running = true; paused = false; HidePanels(); GameManager.SetPaused(false); }

    void ShowResult(int score)
    {
        running = false; paused = false; Time.timeScale = 0f; HidePanels(); background.SetActive(true); resultPanel.SetActive(true);
        resultText.text = RunnerProgress.RouteNames[RunnerProgress.SelectedRoute].ToUpperInvariant() + "\nSKOR " + score + "  |  REKOR " + RunnerProgress.BestScore(RunnerProgress.SelectedRoute) + "\nKOIN TOTAL " + RunnerProgress.TotalCoins;
        Select(resultPanel.GetComponentInChildren<Button>());
    }

    void SelectRoute(int route)
    {
        if (!RunnerProgress.IsUnlocked(route)) return;
        RunnerProgress.SelectedRoute = route;
        ReloadAndStart();
    }

    void RefreshRoutes()
    {
        Button[] buttons = routesPanel.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < RunnerProgress.RouteCount; i++)
        {
            bool unlocked = RunnerProgress.IsUnlocked(i);
            buttons[i].interactable = unlocked;
            int target = i == 0 ? 500 : i == 1 ? 1500 : 0;
            buttons[i].GetComponentInChildren<Text>().text = unlocked
                ? RunnerProgress.RouteNames[i].ToUpperInvariant() + "   REKOR " + RunnerProgress.BestScore(i)
                : "TERKUNCI — CAPAI " + target + " POIN";
        }
    }

    void CycleQuality() { if (QualitySettings.names.Length > 0) RunnerSettings.Quality = (RunnerSettings.Quality + 1) % QualitySettings.names.Length; RefreshSettings(); }
    void ToggleFullscreen() { RunnerSettings.Fullscreen = !RunnerSettings.Fullscreen; RefreshSettings(); }
    void CycleFps() { RunnerSettings.FrameRateMode = (RunnerSettings.FrameRateMode + 1) % 4; RefreshSettings(); }
    void CycleResolution()
    {
        Resolution[] list = Screen.resolutions;
        if (list.Length == 0) return;
        int current = 0;
        for (int i = 0; i < list.Length; i++) if (list[i].width == RunnerSettings.Width && list[i].height == RunnerSettings.Height) current = i;
        Resolution next = list[(current + 1) % list.Length]; RunnerSettings.Width = next.width; RunnerSettings.Height = next.height; RunnerSettings.Apply(true); RefreshSettings();
    }
    void ResetSettings() { RunnerSettings.Reset(); SetBrightness(RunnerSettings.Brightness); RefreshSettings(); }
    void SetBrightness(float value) { RunnerSettings.Brightness = value; float n = Mathf.InverseLerp(0.35f, 1f, value); if (brightness != null) brightness.color = new Color(0f, 0f, 0f, Mathf.Lerp(0.65f, 0f, n)); }

    void RefreshSettings()
    {
        if (qualityText != null) qualityText.text = QualitySettings.names.Length == 0 ? "GRAFIK" : "GRAFIK: " + QualitySettings.names[RunnerSettings.Quality].ToUpperInvariant();
        if (resolutionText != null) resolutionText.text = "RESOLUSI: " + RunnerSettings.Width + " × " + RunnerSettings.Height;
        if (fullscreenText != null) fullscreenText.text = "FULLSCREEN: " + (RunnerSettings.Fullscreen ? "ON" : "OFF");
        if (fpsText != null) fpsText.text = "TARGET FPS: " + RunnerSettings.FpsLabel;
    }

    void Restart() { ReloadAndStart(); }
    void ReloadMenu() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    void ReloadAndStart() { PlayerPrefs.SetInt(AutoStartKey, 1); PlayerPrefs.Save(); Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    void Quit() { Application.Quit(); }

    void HidePanels() { background.SetActive(false); mainPanel.SetActive(false); routesPanel.SetActive(false); settingsPanel.SetActive(false); pausePanel.SetActive(false); resultPanel.SetActive(false); }

    GameObject Panel(string name, Transform parent, Vector2 size)
    {
        GameObject obj = Obj(name, parent, typeof(Image)); RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = size; obj.GetComponent<Image>().color = PanelColor; return obj;
    }
    Button ButtonAt(string label, Transform parent, float y, UnityAction action)
    {
        GameObject obj = Obj(label + " Button", parent, typeof(Image), typeof(Button)); RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(430f, 50f); r.anchoredPosition = new Vector2(0f, y); Image image = obj.GetComponent<Image>(); image.color = ButtonColor; Button b = obj.GetComponent<Button>(); b.targetGraphic = image; b.onClick.AddListener(action); TextAt(label, obj.transform, 0f, 19); return b;
    }
    void SliderAt(string label, Transform parent, float y, float value, UnityAction<float> action)
    {
        Text text = TextAt(label, parent, y, 17); text.rectTransform.anchoredPosition = new Vector2(-220f, y); text.rectTransform.sizeDelta = new Vector2(160f, 40f);
        GameObject obj = Obj(label + " Slider", parent, typeof(Slider)); RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(360f, 34f); r.anchoredPosition = new Vector2(90f, y);
        GameObject bg = Obj("Background", obj.transform, typeof(Image)); Stretch(bg.GetComponent<RectTransform>()); bg.GetComponent<Image>().color = new Color(0.02f, 0.04f, 0.08f, 1f);
        GameObject fill = Obj("Fill", obj.transform, typeof(Image)); Stretch(fill.GetComponent<RectTransform>()); fill.GetComponent<Image>().color = new Color(1f, 0.45f, 0.3f, 1f);
        GameObject handle = Obj("Handle", obj.transform, typeof(Image)); handle.GetComponent<RectTransform>().sizeDelta = new Vector2(24f, 38f); handle.GetComponent<Image>().color = Color.white;
        Slider slider = obj.GetComponent<Slider>(); slider.minValue = label == "BRIGHTNESS" ? 0.35f : 0f; slider.maxValue = 1f; slider.fillRect = fill.GetComponent<RectTransform>(); slider.handleRect = handle.GetComponent<RectTransform>(); slider.targetGraphic = handle.GetComponent<Image>(); slider.value = value; slider.onValueChanged.AddListener(action);
    }
    Text TextAt(string value, Transform parent, float y, int size)
    {
        GameObject obj = Obj(value + " Text", parent, typeof(Text)); RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(500f, 55f); r.anchoredPosition = new Vector2(0f, y); Text t = obj.GetComponent<Text>(); t.font = font; t.text = value; t.fontSize = size; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; return t;
    }
    static GameObject Obj(string name, Transform parent, params Type[] components) { Type[] all = new Type[components.Length + 1]; all[0] = typeof(RectTransform); for (int i = 0; i < components.Length; i++) all[i + 1] = components[i]; GameObject obj = new GameObject(name, all); obj.transform.SetParent(parent, false); return obj; }
    static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    static void EnsureEventSystem() { if (FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); }
    static void Select(Selectable selectable) { if (EventSystem.current == null || selectable == null) return; EventSystem.current.SetSelectedGameObject(null); EventSystem.current.SetSelectedGameObject(selectable.gameObject); }
    void OnDestroy() { if (character != null) character.GameEnded -= ShowResult; Time.timeScale = 1f; }
}
