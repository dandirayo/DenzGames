using UnityEngine;

public static class AngryProgress
{
    const string Prefix = "DenzGames.Angry.v2.";
    public const int LevelCount = 5;

    public static readonly string[] LevelNames =
    {
        "Bukit Hijau",
        "Tembok Kayu",
        "Menara Kembar",
        "Benteng Babi",
        "Serangan Terakhir"
    };

    public static int HighestUnlocked
    {
        get
        {
            if (PlayerPrefs.GetInt(Prefix + "UnlockAll", 0) == 1) return LevelCount - 1;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "HighestUnlocked", 0), 0, LevelCount - 1);
        }
    }

    public static int LastSelected
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "LastSelected", 0), 0, LevelCount - 1); }
        set { PlayerPrefs.SetInt(Prefix + "LastSelected", Mathf.Clamp(value, 0, LevelCount - 1)); }
    }

    public static int GetStars(int level)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Stars." + level, 0), 0, 3);
    }

    public static int GetBestScore(int level)
    {
        return Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "Score." + level, 0));
    }

    public static void CompleteLevel(int level, int stars, int score)
    {
        level = Mathf.Clamp(level, 0, LevelCount - 1);
        PlayerPrefs.SetInt(Prefix + "Stars." + level, Mathf.Max(GetStars(level), Mathf.Clamp(stars, 1, 3)));
        PlayerPrefs.SetInt(Prefix + "Score." + level, Mathf.Max(GetBestScore(level), score));
        if (level + 1 < LevelCount)
            PlayerPrefs.SetInt(Prefix + "HighestUnlocked", Mathf.Max(HighestUnlocked, level + 1));
        LastSelected = Mathf.Min(level + 1, LevelCount - 1);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(int level)
    {
        return level >= 0 && level <= HighestUnlocked;
    }

    public static void UnlockAll()
    {
        PlayerPrefs.SetInt(Prefix + "UnlockAll", 1);
        PlayerPrefs.SetInt(Prefix + "HighestUnlocked", LevelCount - 1);
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        PlayerPrefs.DeleteKey(Prefix + "UnlockAll");
        PlayerPrefs.DeleteKey(Prefix + "HighestUnlocked");
        PlayerPrefs.DeleteKey(Prefix + "LastSelected");
        for (int i = 0; i < LevelCount; i++)
        {
            PlayerPrefs.DeleteKey(Prefix + "Stars." + i);
            PlayerPrefs.DeleteKey(Prefix + "Score." + i);
        }
        PlayerPrefs.Save();
    }
}
