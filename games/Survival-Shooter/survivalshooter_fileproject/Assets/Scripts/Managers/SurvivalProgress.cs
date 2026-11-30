using UnityEngine;

public static class SurvivalProgress
{
    const string Prefix = "DenzGames.Survival.v2.";
    public const int ModeCount = 4;
    public static readonly string[] ModeNames = { "Latihan", "Bertahan", "Serbuan", "Tanpa Akhir" };
    public static readonly int[] WaveLimits = { 3, 10, 20, -1 };
    public static readonly float[] SpawnMultipliers = { 0.65f, 1f, 1.25f, 1.45f };
    public static readonly float[] HealthMultipliers = { 0.75f, 1f, 1.25f, 1.5f };
    public static readonly float[] DamageMultipliers = { 0.5f, 1f, 1.2f, 1.4f };
    public static readonly float[] ScoreMultipliers = { 1f, 1f, 1.5f, 2f };

    public static int SelectedMode
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "SelectedMode", 0), 0, ModeCount - 1); }
        set { PlayerPrefs.SetInt(Prefix + "SelectedMode", Mathf.Clamp(value, 0, ModeCount - 1)); PlayerPrefs.Save(); }
    }

    public static int HighestUnlocked
    {
        get
        {
            if (PlayerPrefs.GetInt(Prefix + "UnlockAll", 0) == 1) return ModeCount - 1;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "HighestUnlocked", 0), 0, ModeCount - 1);
        }
    }

    public static bool IsUnlocked(int mode) { return mode >= 0 && mode <= HighestUnlocked; }
    public static int BestScore(int mode) { return PlayerPrefs.GetInt(Prefix + "BestScore." + mode, 0); }
    public static int BestWave(int mode) { return PlayerPrefs.GetInt(Prefix + "BestWave." + mode, 0); }

    public static void Finish(int mode, int wave, int score, bool completed)
    {
        PlayerPrefs.SetInt(Prefix + "BestScore." + mode, Mathf.Max(BestScore(mode), score));
        PlayerPrefs.SetInt(Prefix + "BestWave." + mode, Mathf.Max(BestWave(mode), wave));
        if (completed && mode + 1 < ModeCount)
            PlayerPrefs.SetInt(Prefix + "HighestUnlocked", Mathf.Max(HighestUnlocked, mode + 1));
        PlayerPrefs.Save();
    }

    public static void UnlockAll() { PlayerPrefs.SetInt(Prefix + "UnlockAll", 1); PlayerPrefs.SetInt(Prefix + "HighestUnlocked", ModeCount - 1); PlayerPrefs.Save(); }
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(Prefix + "UnlockAll"); PlayerPrefs.DeleteKey(Prefix + "HighestUnlocked"); PlayerPrefs.DeleteKey(Prefix + "SelectedMode");
        for (int i = 0; i < ModeCount; i++) { PlayerPrefs.DeleteKey(Prefix + "BestScore." + i); PlayerPrefs.DeleteKey(Prefix + "BestWave." + i); }
        PlayerPrefs.Save();
    }
}
