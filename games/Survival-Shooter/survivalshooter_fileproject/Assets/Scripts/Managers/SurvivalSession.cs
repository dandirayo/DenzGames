using System;
using UnityEngine;

public sealed class SurvivalSession : MonoBehaviour
{
    public static SurvivalSession Instance { get; private set; }
    public static bool IsRunning { get { return Instance != null && Instance.running; } }
    public static bool CanSpawn { get { return Instance != null && Instance.running && !Instance.waitingForClear; } }
    public static float SpawnMultiplier { get { return SurvivalProgress.SpawnMultipliers[SurvivalProgress.SelectedMode]; } }
    public static float HealthMultiplier { get { return SurvivalProgress.HealthMultipliers[SurvivalProgress.SelectedMode]; } }
    public static float DamageMultiplier { get { return SurvivalProgress.DamageMultipliers[SurvivalProgress.SelectedMode]; } }
    public static float ScoreMultiplier { get { return SurvivalProgress.ScoreMultipliers[SurvivalProgress.SelectedMode]; } }

    public event Action<int> WaveChanged = delegate { };
    public event Action<bool, int, int> Finished = delegate { };

    public int CurrentWave { get; private set; }
    public float waveDuration = 25f;
    float waveTimer;
    bool running;
    bool waitingForClear;
    bool finished;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        CurrentWave = 1;
    }

    public void StartSession()
    {
        CurrentWave = 1; waveTimer = 0f; waitingForClear = false; finished = false; running = true;
        WaveChanged(CurrentWave);
    }

    void Update()
    {
        if (!running || finished) return;
        int limit = SurvivalProgress.WaveLimits[SurvivalProgress.SelectedMode];
        if (waitingForClear)
        {
            if (EnemyHealth.ActiveCount == 0) Complete(true);
            return;
        }
        waveTimer += Time.deltaTime;
        if (waveTimer < waveDuration) return;
        waveTimer = 0f;
        if (limit > 0 && CurrentWave >= limit)
        {
            waitingForClear = true;
            return;
        }
        CurrentWave++;
        WaveChanged(CurrentWave);
    }

    public void PlayerDied()
    {
        if (!running || finished) return;
        Complete(false);
    }

    void Complete(bool victory)
    {
        finished = true; running = false;
        int score = ScoreManager.score;
        SurvivalProgress.Finish(SurvivalProgress.SelectedMode, CurrentWave, score, victory);
        Finished(victory, CurrentWave, score);
    }

    void OnDestroy() { if (Instance == this) Instance = null; }
}
