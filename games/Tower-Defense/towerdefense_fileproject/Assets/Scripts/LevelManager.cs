using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    static LevelManager _instance;

    [SerializeField] Transform _towerUIParent;
    [SerializeField] GameObject _towerUIPrefab;
    [SerializeField] Tower[] _towerPrefabs;
    [SerializeField] Enemy[] _enemyPrefabs;
    [SerializeField] Transform[] _enemyPaths;
    [SerializeField] float _spawnDelay = 0.8f;

    readonly List<Tower> _spawnedTowers = new List<Tower>();
    readonly List<Enemy> _spawnedEnemies = new List<Enemy>();
    readonly List<Bullet> _spawnedBullets = new List<Bullet>();
    readonly List<TowerUI> _towerButtons = new List<TowerUI>();
    readonly List<EnemyArchetype> _pendingEnemies = new List<EnemyArchetype>();

    TowerDefenseUI _ui;
    LevelSpec _level;
    GameFlowState _stateBeforePause;
    int _levelIndex;
    int _currentWave = -1;
    int _spawnIndex;
    int _coins;
    int _baseHealth;
    int _startingBaseHealth;
    float _spawnTimer;
    float _speed = 1f;
    bool _endless;

    public static LevelManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<LevelManager>();
            return _instance;
        }
    }

    public GameFlowState State { get; private set; }
    public int Coins { get { return _coins; } }
    public int BaseHealth { get { return _baseHealth; } }
    public int CurrentWave { get { return _currentWave; } }
    public int LevelIndex { get { return _levelIndex; } }
    public int WaveCount { get { return _endless ? 0 : (_level != null ? _level.waveCount : 0); } }
    public bool IsEndless { get { return _endless; } }
    public string LevelName { get { return _endless ? "Pertahanan Tanpa Akhir" : (_level != null ? _level.name : string.Empty); } }
    public float GameSpeed { get { return _speed; } }

    public string NextWavePreview
    {
        get
        {
            int nextWave = Mathf.Max(0, _currentWave + 1);
            List<EnemyArchetype> enemies = TowerDefenseData.BuildWave(_levelIndex, nextWave, _endless);
            int runners = enemies.FindAll(item => item == EnemyArchetype.Runner).Count;
            int tanks = enemies.FindAll(item => item == EnemyArchetype.Tank).Count;
            int swarms = enemies.FindAll(item => item == EnemyArchetype.Swarm).Count;
            int bosses = enemies.FindAll(item => item == EnemyArchetype.Boss).Count;
            return "MUSUH " + enemies.Count + "  •  CEPAT " + runners + "  •  TANK " + tanks + "  •  SWARM " + swarms + (bosses > 0 ? "  •  BOSS" : "");
        }
    }

    void Awake()
    {
        _instance = this;
    }

    void Start()
    {
        SaveService.Load();
        PrepareTowerTemplates();
        InstantiateAllTowerUI();

        GameObject uiObject = new GameObject("Tower Defense UI");
        _ui = uiObject.AddComponent<TowerDefenseUI>();
        _ui.Initialize(this);

        SetTowerSelectionVisible(false);
        State = GameFlowState.MainMenu;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (State != GameFlowState.WaveActive)
            return;

        UpdateSpawning();
        UpdateTowers();
        UpdateEnemies();

        if (_spawnIndex >= _pendingEnemies.Count && ActiveEnemyCount() == 0)
            CompleteWave();
    }

    void PrepareTowerTemplates()
    {
        if (_towerPrefabs == null || _towerPrefabs.Length == 0)
            return;

        List<Tower> templates = new List<Tower>();
        TowerKind[] baseKinds = { TowerKind.Rapid, TowerKind.Sniper, TowerKind.Bomb };
        for (int i = 0; i < _towerPrefabs.Length && i < baseKinds.Length; i++)
        {
            _towerPrefabs[i].Configure(TowerDefenseData.GetTower(baseKinds[i]));
            templates.Add(_towerPrefabs[i]);
        }

        Tower frostSource = templates.Count > 1 ? templates[1] : templates[0];
        Tower supportSource = templates[0];
        templates.Add(CreateRuntimeTowerTemplate(frostSource, TowerKind.Frost));
        templates.Add(CreateRuntimeTowerTemplate(supportSource, TowerKind.Support));
        _towerPrefabs = templates.ToArray();
    }

    Tower CreateRuntimeTowerTemplate(Tower source, TowerKind kind)
    {
        GameObject templateObject = Instantiate(source.gameObject, transform);
        templateObject.name = kind + " Template";
        Tower template = templateObject.GetComponent<Tower>();
        template.Configure(TowerDefenseData.GetTower(kind));
        templateObject.SetActive(false);
        return template;
    }

    void InstantiateAllTowerUI()
    {
        if (_towerUIParent == null || _towerUIPrefab == null)
            return;

        foreach (Tower tower in _towerPrefabs)
        {
            GameObject uiObject = Instantiate(_towerUIPrefab, _towerUIParent);
            TowerUI towerUI = uiObject.GetComponent<TowerUI>();
            towerUI.SetTowerPrefab(tower);
            uiObject.name = tower.DisplayName;
            _towerButtons.Add(towerUI);
        }
    }

    public void StartLevel(int levelIndex, bool endless)
    {
        ResetRuntimeObjects();
        _endless = endless;
        _levelIndex = Mathf.Clamp(levelIndex, 0, TowerDefenseData.CampaignLevelCount - 1);
        _level = TowerDefenseData.GetLevel(_levelIndex);
        TowerDifficulty difficulty = (TowerDifficulty)Mathf.Clamp(SaveService.Data.difficulty, 0, 2);
        int coinAdjustment = difficulty == TowerDifficulty.Santai ? 50 : difficulty == TowerDifficulty.Sulit ? -25 : 0;
        int healthAdjustment = difficulty == TowerDifficulty.Santai ? 5 : difficulty == TowerDifficulty.Sulit ? -5 : 0;
        _coins = Mathf.Max(100, _level.startingCoins + coinAdjustment + (SaveService.TotalStars() >= 12 ? 25 : 0));
        _baseHealth = Mathf.Max(5, _level.baseHealth + healthAdjustment);
        _startingBaseHealth = _baseHealth;
        _currentWave = -1;
        _speed = 1f;
        State = GameFlowState.PreparingWave;
        Time.timeScale = 1f;
        SetTowerSelectionVisible(true);
        RefreshTowerButtons();
        _ui.ShowGameplay();
        RefreshUI();
    }

    public void StartNextWave()
    {
        if (State != GameFlowState.PreparingWave)
            return;

        _currentWave++;
        _pendingEnemies.Clear();
        _pendingEnemies.AddRange(TowerDefenseData.BuildWave(_levelIndex, _currentWave, _endless));
        _spawnIndex = 0;
        _spawnTimer = 0f;
        State = GameFlowState.WaveActive;
        RefreshUI();
    }

    void UpdateSpawning()
    {
        if (_spawnIndex >= _pendingEnemies.Count)
            return;
        _spawnTimer -= Time.deltaTime;
        if (_spawnTimer > 0f)
            return;

        SpawnEnemy(_pendingEnemies[_spawnIndex]);
        _spawnIndex++;
        _spawnTimer = Mathf.Max(0.25f, _spawnDelay - _currentWave * 0.015f);
    }

    void SpawnEnemy(EnemyArchetype archetype)
    {
        Enemy enemy = _spawnedEnemies.Find(item => !item.gameObject.activeSelf && item.Archetype == archetype);
        if (enemy == null)
        {
            Enemy prefab = SelectEnemyPrefab(archetype);
            enemy = Instantiate(prefab.gameObject).GetComponent<Enemy>();
            enemy.gameObject.SetActive(false);
            _spawnedEnemies.Add(enemy);
        }

        EnemyStats stats = TowerDefenseData.GetEnemy(archetype, _levelIndex, _currentWave, _endless);
        enemy.Configure(stats);
        enemy.transform.position = _enemyPaths[0].position;
        enemy.SetCurrentPathIndex(1);
        enemy.SetTargetPosition(_enemyPaths[1].position);
        enemy.gameObject.SetActive(true);
    }

    Enemy SelectEnemyPrefab(EnemyArchetype archetype)
    {
        if (_enemyPrefabs == null || _enemyPrefabs.Length == 0)
            return null;
        if (_enemyPrefabs.Length == 1)
            return _enemyPrefabs[0];
        return archetype == EnemyArchetype.Runner || archetype == EnemyArchetype.Swarm ? _enemyPrefabs[0] : _enemyPrefabs[1];
    }

    void UpdateTowers()
    {
        foreach (Tower tower in _spawnedTowers)
            tower.ResetSupportMultiplier();
        foreach (Tower tower in _spawnedTowers)
            tower.ApplySupport(_spawnedTowers);
        foreach (Tower tower in _spawnedTowers)
        {
            tower.CheckNearestEnemy(_spawnedEnemies);
            tower.SeekTarget();
            tower.ShootTarget();
        }
    }

    void UpdateEnemies()
    {
        foreach (Enemy enemy in _spawnedEnemies)
        {
            if (!enemy.gameObject.activeSelf)
                continue;
            if (Vector2.Distance(enemy.transform.position, enemy.TargetPosition) < 0.1f)
            {
                int nextPath = enemy.CurrentPathIndex + 1;
                enemy.SetCurrentPathIndex(nextPath);
                if (nextPath < _enemyPaths.Length)
                    enemy.SetTargetPosition(_enemyPaths[nextPath].position);
                else
                {
                    NotifyEnemyLeaked(enemy);
                    enemy.gameObject.SetActive(false);
                }
            }
            else
            {
                enemy.MoveToTarget();
            }
        }
    }

    void CompleteWave()
    {
        bool campaignComplete = !_endless && _currentWave + 1 >= _level.waveCount;
        if (campaignComplete)
        {
            State = GameFlowState.Victory;
            int stars = 1;
            if (_baseHealth >= Mathf.CeilToInt(_startingBaseHealth * 0.5f)) stars++;
            if (_baseHealth == _startingBaseHealth) stars++;
            SaveService.RecordStars(_levelIndex, stars);
            SetTowerSelectionVisible(false);
            Time.timeScale = 0f;
            _ui.ShowResult(true, stars);
        }
        else
        {
            State = GameFlowState.PreparingWave;
            _coins += 10 + Mathf.Max(0, _currentWave);
            RefreshUI();
        }
    }

    public void NotifyEnemyKilled(Enemy enemy, int reward)
    {
        _coins += reward;
        RefreshUI();
    }

    void NotifyEnemyLeaked(Enemy enemy)
    {
        _baseHealth = Mathf.Max(0, _baseHealth - enemy.LeakDamage);
        RefreshUI();
        if (_baseHealth <= 0)
        {
            State = GameFlowState.Defeat;
            SetTowerSelectionVisible(false);
            Time.timeScale = 0f;
            _ui.ShowResult(false, 0);
        }
    }

    public void SpawnBossReinforcements()
    {
        int insertIndex = Mathf.Clamp(_spawnIndex, 0, _pendingEnemies.Count);
        _pendingEnemies.Insert(insertIndex, EnemyArchetype.Swarm);
        _pendingEnemies.Insert(insertIndex, EnemyArchetype.Swarm);
        _pendingEnemies.Insert(insertIndex, EnemyArchetype.Swarm);
    }

    public bool CanBeginPlacement(Tower tower)
    {
        return (State == GameFlowState.PreparingWave || State == GameFlowState.WaveActive) &&
               SaveService.TotalStars() >= TowerDefenseData.RequiredStars(tower.Kind) &&
               _coins >= tower.Cost;
    }

    public bool TryPurchaseTower(Tower tower)
    {
        if (!CanBeginPlacement(tower))
            return false;
        _coins -= tower.Cost;
        RefreshUI();
        return true;
    }

    public void RegisterSpawnedTower(Tower tower)
    {
        if (!_spawnedTowers.Contains(tower))
            _spawnedTowers.Add(tower);
    }

    public void SelectTower(Tower tower)
    {
        if (State == GameFlowState.PreparingWave || State == GameFlowState.WaveActive)
            _ui.ShowTowerDetails(tower);
    }

    public bool TryUpgradeTower(Tower tower)
    {
        if (tower == null || tower.UpgradeCost <= 0 || _coins < tower.UpgradeCost)
            return false;
        int cost = tower.UpgradeCost;
        if (!tower.Upgrade())
            return false;
        _coins -= cost;
        RefreshUI();
        _ui.ShowTowerDetails(tower);
        return true;
    }

    public void SellTower(Tower tower)
    {
        if (tower == null)
            return;
        _coins += tower.SellValue;
        tower.ReleasePlacement();
        _spawnedTowers.Remove(tower);
        Destroy(tower.gameObject);
        _ui.HideTowerDetails();
        RefreshUI();
    }

    public void CycleTowerTarget(Tower tower)
    {
        if (tower == null)
            return;
        tower.CycleTargetMode();
        _ui.ShowTowerDetails(tower);
    }

    public Bullet GetBulletFromPool(Bullet prefab)
    {
        Bullet bullet = _spawnedBullets.Find(item => !item.gameObject.activeSelf && item.name.Contains(prefab.name));
        if (bullet == null)
        {
            bullet = Instantiate(prefab.gameObject).GetComponent<Bullet>();
            _spawnedBullets.Add(bullet);
        }
        return bullet;
    }

    public void ExplodeAt(Vector2 point, float radius, int damage, float slowPercent, float slowDuration)
    {
        foreach (Enemy enemy in _spawnedEnemies)
        {
            if (enemy.gameObject.activeSelf && Vector2.Distance(enemy.transform.position, point) <= radius)
            {
                enemy.ReduceEnemyHealth(damage);
                if (slowPercent > 0f)
                    enemy.ApplySlow(slowPercent, slowDuration);
            }
        }
    }

    public void TogglePause()
    {
        if (State == GameFlowState.Paused)
        {
            State = _stateBeforePause;
            Time.timeScale = _speed;
        }
        else if (State == GameFlowState.PreparingWave || State == GameFlowState.WaveActive)
        {
            _stateBeforePause = State;
            State = GameFlowState.Paused;
            Time.timeScale = 0f;
        }
        RefreshUI();
    }

    public void ToggleSpeed()
    {
        _speed = _speed > 1f ? 1f : 2f;
        if (State != GameFlowState.Paused)
            Time.timeScale = _speed;
        RefreshUI();
    }

    public void RetryLevel()
    {
        StartLevel(_levelIndex, _endless);
    }

    public void ExitToMenu()
    {
        ResetRuntimeObjects();
        State = GameFlowState.MainMenu;
        Time.timeScale = 0f;
        SetTowerSelectionVisible(false);
        _ui.ShowMainMenu();
    }

    void ResetRuntimeObjects()
    {
        foreach (Tower tower in _spawnedTowers)
        {
            if (tower != null)
            {
                tower.ReleasePlacement();
                Destroy(tower.gameObject);
            }
        }
        _spawnedTowers.Clear();
        foreach (Enemy enemy in _spawnedEnemies)
            if (enemy != null) enemy.gameObject.SetActive(false);
        foreach (Bullet bullet in _spawnedBullets)
            if (bullet != null) bullet.gameObject.SetActive(false);
        _pendingEnemies.Clear();
        _ui.HideTowerDetails();
    }

    int ActiveEnemyCount()
    {
        int count = 0;
        foreach (Enemy enemy in _spawnedEnemies)
            if (enemy.gameObject.activeSelf) count++;
        return count;
    }

    void SetTowerSelectionVisible(bool visible)
    {
        if (_towerUIParent != null)
            _towerUIParent.gameObject.SetActive(visible);
    }

    void RefreshTowerButtons()
    {
        foreach (TowerUI button in _towerButtons)
            button.RefreshAvailability();
    }

    void RefreshUI()
    {
        if (_ui != null)
            _ui.RefreshHUD();
    }

    void OnDrawGizmos()
    {
        if (_enemyPaths == null)
            return;
        for (int i = 0; i < _enemyPaths.Length - 1; i++)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(_enemyPaths[i].position, _enemyPaths[i + 1].position);
        }
    }
}
