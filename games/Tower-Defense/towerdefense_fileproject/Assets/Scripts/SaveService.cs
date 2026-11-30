using System;
using System.IO;
using UnityEngine;

[Serializable]
public class TowerDefenseSaveData
{
    public int version = 2;
    public int[] levelStars = new int[5];
    public float volume = 0.8f;
    public float brightness = 1f;
    public int qualityLevel = -1;
    public bool fullscreen = true;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.85f;
    public int resolutionWidth = 1280;
    public int resolutionHeight = 720;
    public int frameRateMode = 1;
    public int difficulty = 1;
    public bool unlockAll;
}

public static class SaveService
{
    static TowerDefenseSaveData data;
    static string SavePath { get { return Path.Combine(Application.persistentDataPath, "tower-defense-save.json"); } }

    public static TowerDefenseSaveData Data
    {
        get
        {
            if (data == null)
                Load();
            return data;
        }
    }

    public static void Load()
    {
        data = new TowerDefenseSaveData();
        if (!File.Exists(SavePath))
            return;

        try
        {
            TowerDefenseSaveData loaded = JsonUtility.FromJson<TowerDefenseSaveData>(File.ReadAllText(SavePath));
            if (loaded != null && (loaded.version == 1 || loaded.version == 2))
            {
                data = loaded;
                if (data.version == 1)
                {
                    data.version = 2;
                    data.musicVolume = 0.7f;
                    data.sfxVolume = 0.85f;
                    data.resolutionWidth = 1280;
                    data.resolutionHeight = 720;
                    data.frameRateMode = 1;
                    data.difficulty = 1;
                }
            }
            EnsureShape();
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Save Tower Defense rusak dan akan direset: " + exception.Message);
            try
            {
                File.Copy(SavePath, SavePath + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true);
            }
            catch (Exception backupException)
            {
                Debug.LogWarning("Backup save gagal: " + backupException.Message);
            }
            data = new TowerDefenseSaveData();
        }
    }

    static void EnsureShape()
    {
        if (data.resolutionWidth < 640) data.resolutionWidth = 1280;
        if (data.resolutionHeight < 360) data.resolutionHeight = 720;
        data.frameRateMode = Mathf.Clamp(data.frameRateMode, 0, 3);
        data.difficulty = Mathf.Clamp(data.difficulty, 0, 2);
        if (data.levelStars == null || data.levelStars.Length != TowerDefenseData.CampaignLevelCount)
        {
            int[] resized = new int[TowerDefenseData.CampaignLevelCount];
            if (data.levelStars != null)
                Array.Copy(data.levelStars, resized, Mathf.Min(data.levelStars.Length, resized.Length));
            data.levelStars = resized;
        }
    }

    public static void RecordStars(int levelIndex, int stars)
    {
        EnsureShape();
        if (levelIndex >= 0 && levelIndex < data.levelStars.Length)
            data.levelStars[levelIndex] = Mathf.Max(data.levelStars[levelIndex], Mathf.Clamp(stars, 0, 3));
        Save();
    }

    public static int TotalStars()
    {
        EnsureShape();
        int total = 0;
        foreach (int stars in data.levelStars)
            total += stars;
        return total;
    }

    public static bool IsLevelUnlocked(int index)
    {
        return data.unlockAll || index == 0 || (index > 0 && index <= data.levelStars.Length && data.levelStars[index - 1] > 0);
    }

    public static bool IsEndlessUnlocked()
    {
        EnsureShape();
        return data.unlockAll || data.levelStars[data.levelStars.Length - 1] > 0;
    }

    public static void UnlockAll() { Data.unlockAll = true; Save(); }

    public static void ResetProgress()
    {
        EnsureShape();
        for (int i = 0; i < data.levelStars.Length; i++) data.levelStars[i] = 0;
        data.unlockAll = false;
        Save();
    }

    public static void Save()
    {
        try
        {
            EnsureShape();
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Save Tower Defense gagal: " + exception.Message);
        }
    }
}
