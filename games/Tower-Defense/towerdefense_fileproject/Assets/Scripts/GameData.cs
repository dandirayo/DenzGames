using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameFlowState
{
    MainMenu,
    PreparingWave,
    WaveActive,
    Paused,
    Victory,
    Defeat
}

public enum TowerDifficulty
{
    Santai,
    Normal,
    Sulit
}

public enum TowerKind
{
    Rapid,
    Sniper,
    Bomb,
    Frost,
    Support
}

public enum TowerTargetMode
{
    First,
    Closest,
    Strongest
}

public enum EnemyArchetype
{
    Grunt,
    Runner,
    Tank,
    Swarm,
    Boss
}

[Serializable]
public class TowerStats
{
    public TowerKind kind;
    public string displayName;
    public int cost;
    public int damage;
    public float range;
    public float cooldown;
    public float bulletSpeed;
    public float splashRadius;
    public float slowPercent;
    public float slowDuration;
    public float supportBonus;
    public Color tint = Color.white;
}

[Serializable]
public class EnemyStats
{
    public EnemyArchetype archetype;
    public int health;
    public float speed;
    public int armor;
    public int reward;
    public int leakDamage;
    public float scale = 1f;
    public Color tint = Color.white;
}

[Serializable]
public class LevelSpec
{
    public string name;
    public int waveCount;
    public int startingCoins;
    public int baseHealth;
    public float healthMultiplier;
    public float speedMultiplier;
}

public static class TowerDefenseData
{
    static readonly LevelSpec[] Levels =
    {
        new LevelSpec { name = "Gerbang Kebun", waveCount = 10, startingCoins = 250, baseHealth = 20, healthMultiplier = 1f, speedMultiplier = 1f },
        new LevelSpec { name = "Persimpangan", waveCount = 12, startingCoins = 275, baseHealth = 20, healthMultiplier = 1.2f, speedMultiplier = 1.03f },
        new LevelSpec { name = "Jalur Kembar", waveCount = 15, startingCoins = 300, baseHealth = 20, healthMultiplier = 1.45f, speedMultiplier = 1.07f },
        new LevelSpec { name = "Pengepungan Malam", waveCount = 18, startingCoins = 325, baseHealth = 20, healthMultiplier = 1.75f, speedMultiplier = 1.1f },
        new LevelSpec { name = "Benteng Terakhir", waveCount = 20, startingCoins = 350, baseHealth = 20, healthMultiplier = 2.1f, speedMultiplier = 1.13f }
    };

    public static int CampaignLevelCount { get { return Levels.Length; } }

    public static LevelSpec GetLevel(int index)
    {
        return Levels[Mathf.Clamp(index, 0, Levels.Length - 1)];
    }

    public static TowerStats GetTower(TowerKind kind)
    {
        switch (kind)
        {
            case TowerKind.Rapid:
                return new TowerStats { kind = kind, displayName = "Rapid", cost = 60, damage = 1, range = 5f, cooldown = 0.65f, bulletSpeed = 7f, tint = new Color(0.3f, 0.9f, 1f) };
            case TowerKind.Sniper:
                return new TowerStats { kind = kind, displayName = "Sniper", cost = 90, damage = 4, range = 8f, cooldown = 1.8f, bulletSpeed = 11f, tint = new Color(1f, 0.85f, 0.25f) };
            case TowerKind.Bomb:
                return new TowerStats { kind = kind, displayName = "Bomb", cost = 120, damage = 2, range = 4.5f, cooldown = 2f, bulletSpeed = 6f, splashRadius = 2f, tint = new Color(1f, 0.35f, 0.2f) };
            case TowerKind.Frost:
                return new TowerStats { kind = kind, displayName = "Frost", cost = 100, damage = 1, range = 5.5f, cooldown = 1.2f, bulletSpeed = 8f, slowPercent = 0.3f, slowDuration = 2f, tint = new Color(0.35f, 0.75f, 1f) };
            default:
                return new TowerStats { kind = TowerKind.Support, displayName = "Support", cost = 140, damage = 0, range = 5f, cooldown = 1f, bulletSpeed = 0f, supportBonus = 0.15f, tint = new Color(0.55f, 1f, 0.45f) };
        }
    }

    public static EnemyStats GetEnemy(EnemyArchetype archetype, int levelIndex, int waveIndex, bool endless)
    {
        float levelHealth = endless ? 1f + Mathf.Floor(waveIndex / 5f) * 0.1f : GetLevel(levelIndex).healthMultiplier;
        float levelSpeed = endless ? Mathf.Min(1.35f, 1f + waveIndex * 0.01f) : GetLevel(levelIndex).speedMultiplier;
        EnemyStats stats;

        switch (archetype)
        {
            case EnemyArchetype.Runner:
                stats = new EnemyStats { archetype = archetype, health = 3, speed = 2.8f, reward = 4, leakDamage = 1, scale = 0.85f, tint = new Color(1f, 0.85f, 0.3f) };
                break;
            case EnemyArchetype.Tank:
                stats = new EnemyStats { archetype = archetype, health = 16, speed = 0.85f, armor = 1, reward = 12, leakDamage = 3, scale = 1.2f, tint = new Color(0.65f, 0.7f, 0.75f) };
                break;
            case EnemyArchetype.Swarm:
                stats = new EnemyStats { archetype = archetype, health = 2, speed = 2.2f, reward = 2, leakDamage = 1, scale = 0.7f, tint = new Color(0.9f, 0.4f, 0.9f) };
                break;
            case EnemyArchetype.Boss:
                stats = new EnemyStats { archetype = archetype, health = 140, speed = 0.65f, armor = 1, reward = 75, leakDamage = 10, scale = 1.65f, tint = new Color(0.95f, 0.15f, 0.15f) };
                break;
            default:
                stats = new EnemyStats { archetype = EnemyArchetype.Grunt, health = 6, speed = 1.5f, reward = 6, leakDamage = 2, scale = 1f, tint = Color.white };
                break;
        }

        stats.health = Mathf.Max(1, Mathf.RoundToInt(stats.health * levelHealth));
        stats.speed *= levelSpeed;
        TowerDifficulty difficulty = (TowerDifficulty)Mathf.Clamp(SaveService.Data.difficulty, 0, 2);
        float healthDifficulty = difficulty == TowerDifficulty.Santai ? 0.8f : difficulty == TowerDifficulty.Sulit ? 1.3f : 1f;
        float speedDifficulty = difficulty == TowerDifficulty.Santai ? 0.92f : difficulty == TowerDifficulty.Sulit ? 1.08f : 1f;
        stats.health = Mathf.Max(1, Mathf.RoundToInt(stats.health * healthDifficulty));
        stats.speed *= speedDifficulty;
        return stats;
    }

    public static List<EnemyArchetype> BuildWave(int levelIndex, int waveIndex, bool endless)
    {
        List<EnemyArchetype> result = new List<EnemyArchetype>();
        int count = 5 + waveIndex * 2 + (endless ? Mathf.FloorToInt(waveIndex * 0.75f) : levelIndex);

        for (int i = 0; i < count; i++)
        {
            EnemyArchetype type = EnemyArchetype.Grunt;
            if (waveIndex >= 2 && i % 4 == 1)
                type = EnemyArchetype.Runner;
            if ((levelIndex >= 1 || endless) && waveIndex >= 4 && i % 6 == 0)
                type = EnemyArchetype.Tank;
            if ((levelIndex >= 2 || endless) && waveIndex >= 6 && i % 3 == 2)
                type = EnemyArchetype.Swarm;
            result.Add(type);
        }

        bool finalBoss = !endless && levelIndex == Levels.Length - 1 && waveIndex == Levels[levelIndex].waveCount - 1;
        bool endlessBoss = endless && waveIndex > 0 && (waveIndex + 1) % 10 == 0;
        if (finalBoss || endlessBoss)
            result.Add(EnemyArchetype.Boss);

        return result;
    }

    public static int RequiredStars(TowerKind kind)
    {
        switch (kind)
        {
            case TowerKind.Bomb: return 3;
            case TowerKind.Frost: return 6;
            case TowerKind.Support: return 9;
            default: return 0;
        }
    }
}
