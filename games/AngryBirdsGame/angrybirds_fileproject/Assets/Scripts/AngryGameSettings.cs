using System;
using UnityEngine;

public enum DenzAudioChannel
{
    Music,
    Sfx
}

[Serializable]
public sealed class AngrySettingsData
{
    public float masterVolume = 0.8f;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.85f;
    public float brightness = 1f;
    public int qualityIndex;
    public int resolutionWidth;
    public int resolutionHeight;
    public bool fullscreen;
    public int frameRateMode = 1;
}

public static class AngryGameSettings
{
    const string Prefix = "DenzGames.Angry.v2.";
    static readonly int[] FrameRates = { 30, 60, 120, -1 };
    static AngrySettingsData data;

    public static event Action Changed = delegate { };

    public static AngrySettingsData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static void Load()
    {
        Resolution current = Screen.currentResolution;
        data = new AngrySettingsData
        {
            masterVolume = PlayerPrefs.GetFloat(Prefix + "Master", 0.8f),
            musicVolume = PlayerPrefs.GetFloat(Prefix + "Music", 0.7f),
            sfxVolume = PlayerPrefs.GetFloat(Prefix + "Sfx", 0.85f),
            brightness = PlayerPrefs.GetFloat(Prefix + "Brightness", 1f),
            qualityIndex = PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()),
            resolutionWidth = PlayerPrefs.GetInt(Prefix + "Width", current.width),
            resolutionHeight = PlayerPrefs.GetInt(Prefix + "Height", current.height),
            fullscreen = PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) == 1,
            frameRateMode = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "FrameRate", 1), 0, FrameRates.Length - 1)
        };
        Apply(false);
    }

    public static void Save()
    {
        PlayerPrefs.SetFloat(Prefix + "Master", Data.masterVolume);
        PlayerPrefs.SetFloat(Prefix + "Music", Data.musicVolume);
        PlayerPrefs.SetFloat(Prefix + "Sfx", Data.sfxVolume);
        PlayerPrefs.SetFloat(Prefix + "Brightness", Data.brightness);
        PlayerPrefs.SetInt(Prefix + "Quality", Data.qualityIndex);
        PlayerPrefs.SetInt(Prefix + "Width", Data.resolutionWidth);
        PlayerPrefs.SetInt(Prefix + "Height", Data.resolutionHeight);
        PlayerPrefs.SetInt(Prefix + "Fullscreen", Data.fullscreen ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "FrameRate", Data.frameRateMode);
        PlayerPrefs.Save();
    }

    public static void Apply(bool applyResolution)
    {
        AudioListener.volume = Mathf.Clamp01(Data.masterVolume);
        Data.qualityIndex = Mathf.Clamp(Data.qualityIndex, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(Data.qualityIndex, true);

        int rate = FrameRates[Mathf.Clamp(Data.frameRateMode, 0, FrameRates.Length - 1)];
        QualitySettings.vSyncCount = rate < 0 ? 1 : 0;
        Application.targetFrameRate = rate;

        if (applyResolution)
        {
            Screen.SetResolution(
                Mathf.Max(640, Data.resolutionWidth),
                Mathf.Max(360, Data.resolutionHeight),
                Data.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }
        Changed();
    }

    public static void ResetDefaults()
    {
        Resolution current = Screen.currentResolution;
        data = new AngrySettingsData
        {
            qualityIndex = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, QualitySettings.names.Length - 1)),
            resolutionWidth = current.width,
            resolutionHeight = current.height,
            fullscreen = Screen.fullScreen,
            frameRateMode = 1
        };
        Save();
        Apply(true);
    }

    public static int FrameRateValue
    {
        get { return FrameRates[Mathf.Clamp(Data.frameRateMode, 0, FrameRates.Length - 1)]; }
    }

    public static string FrameRateLabel
    {
        get { return FrameRateValue < 0 ? "VSYNC" : FrameRateValue + " FPS"; }
    }

    public static float ChannelVolume(DenzAudioChannel channel)
    {
        return channel == DenzAudioChannel.Music ? Data.musicVolume : Data.sfxVolume;
    }
}

public sealed class AngryAudioSource : MonoBehaviour
{
    public DenzAudioChannel channel = DenzAudioChannel.Sfx;
    AudioSource source;
    float baseVolume;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        baseVolume = source.volume;
        AngryGameSettings.Changed += Apply;
        Apply();
    }

    void OnDestroy()
    {
        AngryGameSettings.Changed -= Apply;
    }

    void Apply()
    {
        if (source != null) source.volume = baseVolume * AngryGameSettings.ChannelVolume(channel);
    }
}
