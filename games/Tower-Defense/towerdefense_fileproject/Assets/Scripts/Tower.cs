using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] SpriteRenderer _towerPlace;
    [SerializeField] SpriteRenderer _towerHead;
    [SerializeField] int _shootPower = 1;
    [SerializeField] float _shootDistance = 1f;
    [SerializeField] float _shootDelay = 5f;
    [SerializeField] float _bulletSpeed = 1f;
    [SerializeField] float _bulletSplashRadius;
    [SerializeField] Bullet _bulletPrefab;

    float _runningShootDelay;
    float _slowPercent;
    float _slowDuration;
    float _supportBonus;
    float _supportMultiplier = 1f;
    int _baseCost;
    int _totalSpent;
    int _upgradeTier = 1;
    Enemy _targetEnemy;
    Quaternion _targetRotation;
    TowerPlacement _placement;
    bool _placementLocked;
    LineRenderer _rangeIndicator;

    public Vector2? PlacePosition { get; private set; }
    public TowerKind Kind { get; private set; }
    public TowerTargetMode TargetMode { get; private set; }
    public string DisplayName { get; private set; }
    public int Cost { get { return _baseCost; } }
    public int UpgradeTier { get { return _upgradeTier; } }
    public int UpgradeCost { get { return _upgradeTier >= 3 ? 0 : Mathf.RoundToInt(_baseCost * (_upgradeTier == 1 ? 0.8f : 1.3f)); } }
    public int SellValue { get { return Mathf.RoundToInt(_totalSpent * 0.7f); } }
    public bool IsPlaced { get { return _placementLocked; } }

    public void Configure(TowerStats stats)
    {
        Kind = stats.kind;
        DisplayName = stats.displayName;
        _baseCost = stats.cost;
        _totalSpent = stats.cost;
        _shootPower = stats.damage;
        _shootDistance = stats.range;
        _shootDelay = stats.cooldown;
        _bulletSpeed = stats.bulletSpeed;
        _bulletSplashRadius = stats.splashRadius;
        _slowPercent = stats.slowPercent;
        _slowDuration = stats.slowDuration;
        _supportBonus = stats.supportBonus;
        if (_towerHead != null)
            _towerHead.color = stats.tint;
    }

    public void SetPlacePosition(Vector2? newPosition, TowerPlacement placement)
    {
        PlacePosition = newPosition;
        _placement = placement;
    }

    public void LockPlacement()
    {
        if (PlacePosition == null)
            return;
        transform.position = (Vector2)PlacePosition;
        _placementLocked = true;
    }

    public void CheckNearestEnemy(List<Enemy> enemies)
    {
        if (Kind == TowerKind.Support)
            return;

        if (_targetEnemy != null && (!_targetEnemy.gameObject.activeSelf || Vector3.Distance(transform.position, _targetEnemy.transform.position) > _shootDistance))
            _targetEnemy = null;

        if (_targetEnemy != null)
            return;

        float bestScore = Mathf.Infinity;
        Enemy best = null;
        foreach (Enemy enemy in enemies)
        {
            if (!enemy.gameObject.activeSelf)
                continue;
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance > _shootDistance)
                continue;

            float score = distance;
            if (TargetMode == TowerTargetMode.First)
                score = -enemy.CurrentPathIndex * 1000f + distance;
            else if (TargetMode == TowerTargetMode.Strongest)
                score = -enemy.CurrentHealth;

            if (score < bestScore)
            {
                bestScore = score;
                best = enemy;
            }
        }
        _targetEnemy = best;
    }

    public void ShootTarget()
    {
        if (_targetEnemy == null || Kind == TowerKind.Support)
            return;

        _runningShootDelay -= Time.deltaTime * _supportMultiplier;
        if (_runningShootDelay > 0f)
            return;

        bool aimed = Mathf.Abs(Mathf.DeltaAngle(_towerHead.transform.rotation.eulerAngles.z, _targetRotation.eulerAngles.z)) < 10f;
        if (!aimed)
            return;

        Bullet bullet = LevelManager.Instance.GetBulletFromPool(_bulletPrefab);
        bullet.transform.position = transform.position;
        bullet.SetProperties(_shootPower, _bulletSpeed, _bulletSplashRadius, _slowPercent, _slowDuration);
        bullet.SetTargetEnemy(_targetEnemy);
        bullet.gameObject.SetActive(true);
        _runningShootDelay = _shootDelay;
    }

    public void SeekTarget()
    {
        if (_targetEnemy == null || Kind == TowerKind.Support)
            return;
        Vector3 direction = _targetEnemy.transform.position - transform.position;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _targetRotation = Quaternion.Euler(0f, 0f, targetAngle - 90f);
        _towerHead.transform.rotation = Quaternion.RotateTowards(_towerHead.transform.rotation, _targetRotation, Time.deltaTime * 240f);
    }

    public void ResetSupportMultiplier()
    {
        _supportMultiplier = 1f;
    }

    public void ApplySupport(List<Tower> towers)
    {
        if (Kind != TowerKind.Support)
            return;
        foreach (Tower tower in towers)
        {
            if (tower != this && tower.Kind != TowerKind.Support && Vector2.Distance(transform.position, tower.transform.position) <= _shootDistance)
                tower._supportMultiplier = Mathf.Max(tower._supportMultiplier, 1f + _supportBonus);
        }
    }

    public bool Upgrade()
    {
        if (_upgradeTier >= 3)
            return false;
        int cost = UpgradeCost;
        _totalSpent += cost;
        _upgradeTier++;
        _shootPower = Mathf.Max(1, Mathf.RoundToInt(_shootPower * 1.35f));
        _shootDelay *= 0.85f;
        if (_upgradeTier == 3)
        {
            _shootDistance *= 1.25f;
            _slowPercent = Mathf.Min(0.6f, _slowPercent * 1.25f);
            _supportBonus *= 1.3f;
        }
        transform.localScale *= 1.08f;
        return true;
    }

    public void CycleTargetMode()
    {
        TargetMode = (TowerTargetMode)(((int)TargetMode + 1) % 3);
        _targetEnemy = null;
    }

    public void ToggleOrderInLayer(bool toFront)
    {
        int order = toFront ? 20 : 0;
        if (_towerPlace != null) _towerPlace.sortingOrder = order;
        if (_towerHead != null) _towerHead.sortingOrder = order;
    }

    public void SetRangeVisible(bool visible)
    {
        if (_rangeIndicator == null && visible)
        {
            GameObject rangeObject = new GameObject("Range Indicator");
            rangeObject.transform.SetParent(transform, false);
            _rangeIndicator = rangeObject.AddComponent<LineRenderer>();
            _rangeIndicator.material = new Material(Shader.Find("Sprites/Default"));
            _rangeIndicator.startColor = new Color(0.2f, 0.85f, 1f, 0.55f);
            _rangeIndicator.endColor = _rangeIndicator.startColor;
            _rangeIndicator.startWidth = 0.045f;
            _rangeIndicator.endWidth = 0.045f;
            _rangeIndicator.useWorldSpace = false;
            _rangeIndicator.loop = true;
            _rangeIndicator.positionCount = 65;
            for (int i = 0; i < 65; i++)
            {
                float angle = Mathf.PI * 2f * i / 64f;
                _rangeIndicator.SetPosition(i, new Vector3(Mathf.Cos(angle) * _shootDistance, Mathf.Sin(angle) * _shootDistance, 0f));
            }
        }
        if (_rangeIndicator != null)
            _rangeIndicator.enabled = visible;
    }

    public Sprite GetTowerHeadIcon()
    {
        return _towerHead != null ? _towerHead.sprite : null;
    }

    public void ReleasePlacement()
    {
        if (_placement != null)
            _placement.Release(this);
    }

    void OnMouseDown()
    {
        if (_placementLocked && LevelManager.Instance != null)
            LevelManager.Instance.SelectTower(this);
    }
}
