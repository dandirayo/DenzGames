using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public SlingShooter SlingShooter;
    public TrailController TrailController;
    public List<Bird> Birds;
    public List<Enemy> Enemies;
    public BoxCollider2D TapCollider;

    static readonly int[] BirdCounts = { 3, 3, 4, 3, 4 };
    static readonly int[] EnemyCounts = { 1, 1, 2, 2, 3 };

    readonly List<Bird> sceneBirds = new List<Bird>();
    readonly List<Enemy> sceneEnemies = new List<Enemy>();
    bool gameEnded;
    bool playing;
    Bird shotBird;

    public event Action<bool, int, int> LevelFinished = delegate { };
    public event Action HudChanged = delegate { };

    public int CurrentLevel { get; private set; }
    public int Score { get; private set; }
    public bool IsPlaying { get { return playing && !gameEnded; } }
    public int BirdsRemaining { get { return CountUnusedBirds(); } }
    public int EnemiesRemaining { get { return Enemies == null ? 0 : Enemies.Count; } }

    void Awake()
    {
        if (Birds != null) sceneBirds.AddRange(Birds);
        if (Enemies != null) sceneEnemies.AddRange(Enemies);
    }

    void Start()
    {
        PrepareForMenu();
    }

    public void PrepareForMenu()
    {
        playing = false;
        gameEnded = false;
        Time.timeScale = 0f;
        if (TapCollider != null) TapCollider.enabled = false;
        if (SlingShooter != null) SlingShooter.SetInputEnabled(false);
        SetObjectsActive(sceneBirds, false);
        SetObjectsActive(sceneEnemies, false);
    }

    public void BeginLevel(int levelIndex)
    {
        CurrentLevel = Mathf.Clamp(levelIndex, 0, AngryProgress.LevelCount - 1);
        AngryProgress.LastSelected = CurrentLevel;
        Score = 0;
        shotBird = null;
        gameEnded = false;
        playing = true;

        Birds = new List<Bird>();
        int birdCount = Mathf.Min(BirdCounts[CurrentLevel], sceneBirds.Count);
        for (int i = 0; i < sceneBirds.Count; i++)
        {
            bool active = i < birdCount;
            sceneBirds[i].gameObject.SetActive(active);
            if (active)
            {
                sceneBirds[i].ResetForLevel();
                sceneBirds[i].OnBirdDestroyed += ChangeBird;
                sceneBirds[i].OnBirdShot += AssignTrail;
                Birds.Add(sceneBirds[i]);
            }
        }

        Enemies = new List<Enemy>();
        Enemy template = sceneEnemies.Count > 0 ? sceneEnemies[0] : null;
        if (template != null)
        {
            template.gameObject.SetActive(true);
            Vector3 origin = template.transform.position;
            float baseHealth = template.Health;
            int count = EnemyCounts[CurrentLevel];
            for (int i = 0; i < count; i++)
            {
                Enemy enemy = i == 0 ? template : Instantiate(template, template.transform.parent);
                enemy.transform.position = origin + EnemyOffset(CurrentLevel, i);
                enemy.ResetForLevel(1f + CurrentLevel * 0.35f, baseHealth);
                enemy.OnEnemyDestroyed += CheckGameEnd;
                Enemies.Add(enemy);
            }
        }

        for (int i = 1; i < sceneEnemies.Count; i++)
            sceneEnemies[i].gameObject.SetActive(false);

        if (TapCollider != null) TapCollider.enabled = false;
        if (SlingShooter != null)
        {
            SlingShooter.ResetShooter();
            SlingShooter.SetInputEnabled(true);
        }

        Time.timeScale = 1f;
        if (Birds.Count > 0 && SlingShooter != null)
            SlingShooter.InitiateBird(Birds[0]);
        else
            FinishLevel(false);
        HudChanged();
    }

    static Vector3 EnemyOffset(int level, int index)
    {
        if (index == 0) return Vector3.zero;
        float side = index % 2 == 0 ? 1f : -1f;
        float x = side * (1.25f + 0.25f * level);
        float y = index == 1 && level >= 2 ? 1.15f : 0f;
        return new Vector3(x, y, 0f);
    }

    public void AssignTrail(Bird bird)
    {
        shotBird = bird;
        if (TrailController != null)
        {
            TrailController.SetBird(bird);
            StartCoroutine(TrailController.SpawnTrail());
        }
        if (TapCollider != null) TapCollider.enabled = true;
        HudChanged();
    }

    void OnMouseUp()
    {
        if (IsPlaying && shotBird != null)
            shotBird.OnTap();
    }

    public void ChangeBird()
    {
        if (TapCollider != null) TapCollider.enabled = false;
        shotBird = null;
        if (gameEnded || Birds.Count == 0) return;

        Birds.RemoveAt(0);
        if (Birds.Count > 0 && SlingShooter != null)
            SlingShooter.InitiateBird(Birds[0]);
        else if (Enemies.Count > 0)
            FinishLevel(false);
        HudChanged();
    }

    public void CheckGameEnd(GameObject destroyedEnemy)
    {
        for (int i = Enemies.Count - 1; i >= 0; i--)
        {
            if (Enemies[i] == null || Enemies[i].gameObject == destroyedEnemy)
            {
                Enemies.RemoveAt(i);
                Score += 1000;
                break;
            }
        }

        HudChanged();
        if (Enemies.Count == 0)
            FinishLevel(true);
    }

    void FinishLevel(bool victory)
    {
        if (gameEnded) return;
        gameEnded = true;
        playing = false;
        if (TapCollider != null) TapCollider.enabled = false;
        if (SlingShooter != null) SlingShooter.SetInputEnabled(false);

        int unusedBirds = CountUnusedBirds();
        int stars = victory ? 1 + (unusedBirds >= 1 ? 1 : 0) + (unusedBirds >= 2 ? 1 : 0) : 0;
        if (victory)
        {
            Score += unusedBirds * 500;
            AngryProgress.CompleteLevel(CurrentLevel, stars, Score);
        }

        Time.timeScale = 0f;
        LevelFinished(victory, stars, Score);
    }

    int CountUnusedBirds()
    {
        if (Birds == null) return 0;
        int count = 0;
        for (int i = 0; i < Birds.Count; i++)
            if (Birds[i] != null && Birds[i].State == Bird.BirdState.Idle) count++;
        return count;
    }

    public void SetPaused(bool paused)
    {
        if (gameEnded || !playing) return;
        Time.timeScale = paused ? 0f : 1f;
        if (SlingShooter != null) SlingShooter.SetInputEnabled(!paused);
    }

    static void SetObjectsActive<T>(List<T> objects, bool active) where T : Component
    {
        for (int i = 0; i < objects.Count; i++)
            if (objects[i] != null) objects[i].gameObject.SetActive(active);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
