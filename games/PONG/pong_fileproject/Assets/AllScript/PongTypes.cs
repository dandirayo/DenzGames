using UnityEngine;

public enum PongGameMode
{
    LocalVersus,
    VersusComputer
}

public enum PongAiDifficulty
{
    Easy,
    Normal,
    Hard
}

public enum PongBallEffect
{
    None,
    NeonTrail,
    Spark,
    Pulse
}

public enum PongUiTheme
{
    NeonArcade,
    RetroMonochrome,
    MinimalModern
}

public enum PongMatchState
{
    MainMenu,
    Countdown,
    Playing,
    Paused,
    MatchOver
}

public sealed class PongPreferences
{
    private const string Prefix = "DenzGames.Pong.v2.";

    public PongGameMode Mode;
    public PongAiDifficulty Difficulty;
    public PongBallEffect BallEffect;
    public PongUiTheme Theme;
    public int BallColorIndex;
    public int TargetScore;
    public float Volume;
    public float MusicVolume;
    public float SfxVolume;
    public float Brightness;
    public bool Fullscreen;
    public int QualityLevel;
    public int ResolutionWidth;
    public int ResolutionHeight;
    public int FrameRateMode;

    public static PongPreferences Load()
    {
        return new PongPreferences
        {
            Mode = (PongGameMode)Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Mode", 1), 0, 1),
            Difficulty = (PongAiDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Difficulty", 0), 0, HighestAiDifficulty),
            BallEffect = (PongBallEffect)Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "BallEffect", 1), 0, 3),
            Theme = (PongUiTheme)Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Theme", 0), 0, 2),
            BallColorIndex = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "BallColor", 1), 0, BallColors.Length - 1),
            TargetScore = NormalizeTargetScore(PlayerPrefs.GetInt(Prefix + "TargetScore", 5)),
            Volume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "Volume", 0.75f)),
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "MusicVolume", 0.7f)),
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(Prefix + "SfxVolume", 0.85f)),
            Brightness = Mathf.Clamp(PlayerPrefs.GetFloat(Prefix + "Brightness", 0.85f), 0.35f, 1f),
            Fullscreen = PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) == 1,
            QualityLevel = Mathf.Clamp(
                PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()),
                0,
                Mathf.Max(0, QualitySettings.names.Length - 1)),
            ResolutionWidth = PlayerPrefs.GetInt(Prefix + "ResolutionWidth", Screen.currentResolution.width),
            ResolutionHeight = PlayerPrefs.GetInt(Prefix + "ResolutionHeight", Screen.currentResolution.height),
            FrameRateMode = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "FrameRateMode", 1), 0, 3)
        };
    }

    public void Save()
    {
        PlayerPrefs.SetInt(Prefix + "Mode", (int)Mode);
        PlayerPrefs.SetInt(Prefix + "Difficulty", (int)Difficulty);
        PlayerPrefs.SetInt(Prefix + "BallEffect", (int)BallEffect);
        PlayerPrefs.SetInt(Prefix + "Theme", (int)Theme);
        PlayerPrefs.SetInt(Prefix + "BallColor", BallColorIndex);
        PlayerPrefs.SetInt(Prefix + "TargetScore", NormalizeTargetScore(TargetScore));
        PlayerPrefs.SetFloat(Prefix + "Volume", Mathf.Clamp01(Volume));
        PlayerPrefs.SetFloat(Prefix + "MusicVolume", Mathf.Clamp01(MusicVolume));
        PlayerPrefs.SetFloat(Prefix + "SfxVolume", Mathf.Clamp01(SfxVolume));
        PlayerPrefs.SetFloat(Prefix + "Brightness", Mathf.Clamp(Brightness, 0.35f, 1f));
        PlayerPrefs.SetInt(Prefix + "Fullscreen", Fullscreen ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "Quality", QualityLevel);
        PlayerPrefs.SetInt(Prefix + "ResolutionWidth", ResolutionWidth);
        PlayerPrefs.SetInt(Prefix + "ResolutionHeight", ResolutionHeight);
        PlayerPrefs.SetInt(Prefix + "FrameRateMode", FrameRateMode);
        PlayerPrefs.Save();
    }

    public static int TotalMatches { get { return PlayerPrefs.GetInt(Prefix + "Stats.TotalMatches", 0); } }
    public static int AiWins { get { return PlayerPrefs.GetInt(Prefix + "Stats.AiWins", 0); } }
    public static int AiLosses { get { return PlayerPrefs.GetInt(Prefix + "Stats.AiLosses", 0); } }
    public static int PlayerOneWins { get { return PlayerPrefs.GetInt(Prefix + "Stats.PlayerOneWins", 0); } }
    public static int PlayerTwoWins { get { return PlayerPrefs.GetInt(Prefix + "Stats.PlayerTwoWins", 0); } }
    public static int LongestRally { get { return PlayerPrefs.GetInt(Prefix + "Stats.LongestRally", 0); } }

    public static void RecordMatch(PongGameMode mode, PongAiDifficulty difficulty, bool playerOneWon, int longestRally)
    {
        PlayerPrefs.SetInt(Prefix + "Stats.TotalMatches", TotalMatches + 1);
        if (mode == PongGameMode.VersusComputer)
        {
            var key = playerOneWon ? "Stats.AiWins" : "Stats.AiLosses";
            var value = playerOneWon ? AiWins : AiLosses;
            PlayerPrefs.SetInt(Prefix + key, value + 1);
            if (playerOneWon)
            {
                string difficultyKey = Prefix + "Progress.AiWins." + (int)difficulty;
                PlayerPrefs.SetInt(difficultyKey, PlayerPrefs.GetInt(difficultyKey, 0) + 1);
                PlayerPrefs.SetInt(Prefix + "Progress.HighestAi", Mathf.Max(HighestAiDifficulty, Mathf.Min(2, (int)difficulty + 1)));
            }
        }
        else
        {
            var key = playerOneWon ? "Stats.PlayerOneWins" : "Stats.PlayerTwoWins";
            var value = playerOneWon ? PlayerOneWins : PlayerTwoWins;
            PlayerPrefs.SetInt(Prefix + key, value + 1);
        }

        if (longestRally > LongestRally)
        {
            PlayerPrefs.SetInt(Prefix + "Stats.LongestRally", longestRally);
        }

        PlayerPrefs.Save();
    }

    public static int HighestAiDifficulty
    {
        get
        {
            if (PlayerPrefs.GetInt(Prefix + "Progress.UnlockAll", 0) == 1) return 2;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Progress.HighestAi", 0), 0, 2);
        }
    }

    public static bool IsDifficultyUnlocked(PongAiDifficulty difficulty) { return (int)difficulty <= HighestAiDifficulty; }
    public static void UnlockAll() { PlayerPrefs.SetInt(Prefix + "Progress.UnlockAll", 1); PlayerPrefs.SetInt(Prefix + "Progress.HighestAi", 2); PlayerPrefs.Save(); }
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(Prefix + "Progress.UnlockAll"); PlayerPrefs.DeleteKey(Prefix + "Progress.HighestAi");
        for (int i = 0; i < 3; i++) PlayerPrefs.DeleteKey(Prefix + "Progress.AiWins." + i);
        PlayerPrefs.Save();
    }

    public static Color[] BallColors
    {
        get
        {
            return new Color[]
            {
                (Color)new Color32(245, 247, 255, 255),
                (Color)new Color32(63, 224, 255, 255),
                (Color)new Color32(117, 255, 129, 255),
                (Color)new Color32(255, 94, 229, 255),
                (Color)new Color32(255, 153, 72, 255),
                (Color)new Color32(255, 232, 76, 255)
            };
        }
    }

    public static string[] BallColorNames
    {
        get { return new[] { "Putih", "Sian", "Hijau Limau", "Magenta", "Jingga", "Kuning" }; }
    }

    private static int NormalizeTargetScore(int score)
    {
        if (score <= 3) return 3;
        if (score <= 5) return 5;
        if (score <= 7) return 7;
        return 10;
    }
}

public struct PongThemePalette
{
    public Color Background;
    public Color Panel;
    public Color PanelAlt;
    public Color Accent;
    public Color AccentAlt;
    public Color Text;
    public Color Muted;
    public Color PaddleOne;
    public Color PaddleTwo;

    public static PongThemePalette Get(PongUiTheme theme)
    {
        switch (theme)
        {
            case PongUiTheme.RetroMonochrome:
                return new PongThemePalette
                {
                    Background = new Color32(3, 3, 3, 255),
                    Panel = new Color32(20, 20, 20, 245),
                    PanelAlt = new Color32(38, 38, 38, 255),
                    Accent = new Color32(245, 245, 245, 255),
                    AccentAlt = new Color32(170, 170, 170, 255),
                    Text = Color.white,
                    Muted = new Color32(180, 180, 180, 255),
                    PaddleOne = Color.white,
                    PaddleTwo = Color.white
                };
            case PongUiTheme.MinimalModern:
                return new PongThemePalette
                {
                    Background = new Color32(20, 27, 38, 255),
                    Panel = new Color32(31, 42, 58, 245),
                    PanelAlt = new Color32(44, 58, 78, 255),
                    Accent = new Color32(73, 142, 255, 255),
                    AccentAlt = new Color32(92, 201, 176, 255),
                    Text = new Color32(246, 248, 252, 255),
                    Muted = new Color32(163, 176, 196, 255),
                    PaddleOne = new Color32(73, 142, 255, 255),
                    PaddleTwo = new Color32(92, 201, 176, 255)
                };
            default:
                return new PongThemePalette
                {
                    Background = new Color32(5, 8, 22, 255),
                    Panel = new Color32(12, 18, 42, 245),
                    PanelAlt = new Color32(24, 34, 70, 255),
                    Accent = new Color32(133, 86, 255, 255),
                    AccentAlt = new Color32(34, 221, 255, 255),
                    Text = new Color32(246, 247, 255, 255),
                    Muted = new Color32(157, 171, 207, 255),
                    PaddleOne = new Color32(34, 221, 255, 255),
                    PaddleTwo = new Color32(255, 78, 215, 255)
                };
        }
    }
}
