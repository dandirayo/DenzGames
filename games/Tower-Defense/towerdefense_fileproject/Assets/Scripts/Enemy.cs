using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] int _maxHealth = 1;
    [SerializeField] float _moveSpeed = 1f;
    [SerializeField] SpriteRenderer _healthBar;
    [SerializeField] SpriteRenderer _healthFill;

    int _currentHealth;
    int _armor;
    int _reward;
    int _leakDamage;
    float _baseMoveSpeed;
    float _slowMultiplier = 1f;
    float _slowTimer;
    bool _phaseTwoTriggered;

    public Vector3 TargetPosition { get; private set; }
    public int CurrentPathIndex { get; private set; }
    public int CurrentHealth { get { return _currentHealth; } }
    public EnemyArchetype Archetype { get; private set; }
    public int LeakDamage { get { return _leakDamage; } }

    void OnEnable()
    {
        _currentHealth = _maxHealth;
        _slowMultiplier = 1f;
        _slowTimer = 0f;
        _phaseTwoTriggered = false;
        UpdateHealthBar();
    }

    void Update()
    {
        if (_slowTimer > 0f)
        {
            _slowTimer -= Time.deltaTime;
            if (_slowTimer <= 0f)
                _slowMultiplier = 1f;
        }
    }

    public void Configure(EnemyStats stats)
    {
        Archetype = stats.archetype;
        _maxHealth = stats.health;
        _baseMoveSpeed = stats.speed;
        _moveSpeed = stats.speed;
        _armor = stats.armor;
        _reward = stats.reward;
        _leakDamage = stats.leakDamage;
        transform.localScale = Vector3.one * stats.scale;

        SpriteRenderer body = GetComponent<SpriteRenderer>();
        if (body != null)
            body.color = stats.tint;
    }

    public void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, TargetPosition, _baseMoveSpeed * _slowMultiplier * Time.deltaTime);
    }

    public void SetTargetPosition(Vector3 targetPosition)
    {
        TargetPosition = targetPosition;
        if (_healthBar != null)
            _healthBar.transform.parent = null;

        Vector3 distance = TargetPosition - transform.position;
        if (Mathf.Abs(distance.y) > Mathf.Abs(distance.x))
            transform.rotation = Quaternion.Euler(0f, 0f, distance.y > 0f ? 90f : -90f);
        else
            transform.rotation = Quaternion.Euler(0f, 0f, distance.x > 0f ? 0f : 180f);

        if (_healthBar != null)
            _healthBar.transform.parent = transform;
    }

    public void ReduceEnemyHealth(int damage)
    {
        int appliedDamage = Mathf.Max(1, damage - _armor);
        _currentHealth = Mathf.Max(0, _currentHealth - appliedDamage);
        UpdateHealthBar();

        if (AudioPlayer.Instance != null)
            AudioPlayer.Instance.PlaySFX("hit-enemy");

        if (Archetype == EnemyArchetype.Boss && !_phaseTwoTriggered && _currentHealth <= _maxHealth / 2)
        {
            _phaseTwoTriggered = true;
            _baseMoveSpeed *= 1.5f;
            if (LevelManager.Instance != null)
                LevelManager.Instance.SpawnBossReinforcements();
        }

        if (_currentHealth <= 0)
        {
            if (LevelManager.Instance != null)
                LevelManager.Instance.NotifyEnemyKilled(this, _reward);
            gameObject.SetActive(false);
            if (AudioPlayer.Instance != null)
                AudioPlayer.Instance.PlaySFX("enemy-die");
        }
    }

    public void ApplySlow(float percent, float duration)
    {
        if (Archetype == EnemyArchetype.Boss)
            percent *= 0.5f;
        _slowMultiplier = Mathf.Min(_slowMultiplier, Mathf.Clamp01(1f - percent));
        _slowTimer = Mathf.Max(_slowTimer, duration);
    }

    void UpdateHealthBar()
    {
        if (_healthBar == null || _healthFill == null)
            return;
        float ratio = _maxHealth > 0 ? Mathf.Clamp01((float)_currentHealth / _maxHealth) : 0f;
        Vector2 size = _healthBar.size;
        size.x *= ratio;
        _healthFill.size = size;
        _healthFill.color = Color.Lerp(Color.red, Color.green, ratio);
    }

    public void SetCurrentPathIndex(int currentIndex)
    {
        CurrentPathIndex = currentIndex;
    }
}
