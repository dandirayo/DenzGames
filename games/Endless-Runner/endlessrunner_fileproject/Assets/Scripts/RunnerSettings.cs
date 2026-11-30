using UnityEngine;

public static class RunnerSettings
{
    const string Prefix = "DenzGames.Runner.v2.Settings.";
    static readonly int[] Rates = { 30, 60, 120, -1 };

    public static float Master { get { return PlayerPrefs.GetFloat(Prefix + "Master", 0.8f); } set { PlayerPrefs.SetFloat(Prefix + "Master", Mathf.Clamp01(value)); Apply(false); } }
    public static float Music { get { return PlayerPrefs.GetFloat(Prefix + "Music", 0.7f); } set { PlayerPrefs.SetFloat(Prefix + "Music", Mathf.Clamp01(value)); PlayerPrefs.Save(); } }
    public static float Sfx { get { return PlayerPrefs.GetFloat(Prefix + "Sfx", 0.85f); } set { PlayerPrefs.SetFloat(Prefix + "Sfx", Mathf.Clamp01(value)); PlayerPrefs.Save(); } }
    public static float Brightness { get { return PlayerPrefs.GetFloat(Prefix + "Brightness", 1f); } set { PlayerPrefs.SetFloat(Prefix + "Brightness", Mathf.Clamp(value, 0.35f, 1f)); PlayerPrefs.Save(); } }
    public static int Quality { get { return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()), 0, Mathf.Max(0, QualitySettings.names.Length - 1)); } set { PlayerPrefs.SetInt(Prefix + "Quality", value); Apply(false); } }
    public static bool Fullscreen { get { return PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) == 1; } set { PlayerPrefs.SetInt(Prefix + "Fullscreen", value ? 1 : 0); Apply(true); } }
    public static int FrameRateMode { get { return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Fps", 1), 0, Rates.Length - 1); } set { PlayerPrefs.SetInt(Prefix + "Fps", Mathf.Clamp(value, 0, Rates.Length - 1)); Apply(false); } }
    public static int Width { get { return PlayerPrefs.GetInt(Prefix + "Width", Screen.currentResolution.width); } set { PlayerPrefs.SetInt(Prefix + "Width", value); } }
    public static int Height { get { return PlayerPrefs.GetInt(Prefix + "Height", Screen.currentResolution.height); } set { PlayerPrefs.SetInt(Prefix + "Height", value); } }
    public static string FpsLabel { get { int value = Rates[FrameRateMode]; return value < 0 ? "VSYNC" : value + " FPS"; } }

    public static void Apply(bool resolution)
    {
        AudioListener.volume = Master;
        if (QualitySettings.names.Length > 0) QualitySettings.SetQualityLevel(Quality, true);
        int rate = Rates[FrameRateMode];
        QualitySettings.vSyncCount = rate < 0 ? 1 : 0;
        Application.targetFrameRate = rate;
        if (resolution) Screen.SetResolution(Mathf.Max(640, Width), Mathf.Max(360, Height), Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        foreach (string key in new[] { "Master", "Music", "Sfx", "Brightness", "Quality", "Fullscreen", "Fps", "Width", "Height" }) PlayerPrefs.DeleteKey(Prefix + key);
        PlayerPrefs.Save();
        Apply(true);
    }
}
