using UnityEngine;

public static class RunnerProgress
{
    const string Prefix = "DenzGames.Runner.v2.";
    public const int RouteCount = 3;
    public static readonly string[] RouteNames = { "Jalur Santai", "Kota Padat", "Kejar Malam" };
    public static readonly float[] SpeedMultipliers = { 0.85f, 1f, 1.2f };
    public static readonly float[] DifficultyMultipliers = { 0.8f, 1.15f, 1.45f };

    public static int SelectedRoute
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "SelectedRoute", 0), 0, RouteCount - 1); }
        set { PlayerPrefs.SetInt(Prefix + "SelectedRoute", Mathf.Clamp(value, 0, RouteCount - 1)); PlayerPrefs.Save(); }
    }

    public static int HighestUnlocked
    {
        get
        {
            if (PlayerPrefs.GetInt(Prefix + "UnlockAll", 0) == 1) return RouteCount - 1;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "HighestUnlocked", 0), 0, RouteCount - 1);
        }
    }

    public static int BestScore(int route)
    {
        return PlayerPrefs.GetInt(Prefix + "Best." + Mathf.Clamp(route, 0, RouteCount - 1), 0);
    }

    public static int TotalCoins { get { return PlayerPrefs.GetInt(Prefix + "Coins", 0); } }

    public static void AddCoin()
    {
        PlayerPrefs.SetInt(Prefix + "Coins", TotalCoins + 1);
        PlayerPrefs.Save();
    }

    public static void FinishRun(int route, int score)
    {
        route = Mathf.Clamp(route, 0, RouteCount - 1);
        PlayerPrefs.SetInt(Prefix + "Best." + route, Mathf.Max(BestScore(route), score));
        int highest = HighestUnlocked;
        if (route == 0 && score >= 500) highest = Mathf.Max(highest, 1);
        if (route == 1 && score >= 1500) highest = Mathf.Max(highest, 2);
        PlayerPrefs.SetInt(Prefix + "HighestUnlocked", highest);
        PlayerPrefs.Save();
    }

    public static bool IsUnlocked(int route) { return route >= 0 && route <= HighestUnlocked; }
    public static void UnlockAll() { PlayerPrefs.SetInt(Prefix + "UnlockAll", 1); PlayerPrefs.SetInt(Prefix + "HighestUnlocked", 2); PlayerPrefs.Save(); }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(Prefix + "UnlockAll");
        PlayerPrefs.DeleteKey(Prefix + "HighestUnlocked");
        PlayerPrefs.DeleteKey(Prefix + "SelectedRoute");
        PlayerPrefs.DeleteKey(Prefix + "Coins");
        for (int i = 0; i < RouteCount; i++) PlayerPrefs.DeleteKey(Prefix + "Best." + i);
        PlayerPrefs.Save();
    }
}
