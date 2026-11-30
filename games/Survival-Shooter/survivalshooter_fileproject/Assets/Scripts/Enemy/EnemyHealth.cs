using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    static int activeCount;

    public int startingHealth = 100;
    public int currentHealth;
    public float sinkSpeed = 2.5f;
    public int scoreValue = 10;
    public AudioClip deathClip;

    Animator anim;
    AudioSource enemyAudio;
    ParticleSystem hitParticles;
    CapsuleCollider capsuleCollider;
    EnemyHealthBar healthBar;
    bool isDead;
    bool isSinking;
    bool scoreAwarded;
    bool countedAsActive;

    public static int ActiveCount { get { return activeCount; } }

    void Awake()
    {
        activeCount++;
        countedAsActive = true;
        anim = GetComponent<Animator>();
        enemyAudio = GetComponent<AudioSource>();
        hitParticles = GetComponentInChildren<ParticleSystem>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        startingHealth = Mathf.Max(1, Mathf.RoundToInt(startingHealth * SurvivalSession.HealthMultiplier));
        currentHealth = startingHealth;

        healthBar = GetComponent<EnemyHealthBar>();
        if (healthBar == null)
            healthBar = gameObject.AddComponent<EnemyHealthBar>();
        healthBar.SetHealth(currentHealth, startingHealth);
    }

    void OnDestroy()
    {
        if (!countedAsActive)
            return;

        activeCount = Mathf.Max(0, activeCount - 1);
        countedAsActive = false;
    }

    public static void ResetActiveCount()
    {
        activeCount = 0;
    }

    void Update()
    {
        if (isSinking)
            transform.Translate(-Vector3.up * sinkSpeed * Time.deltaTime, Space.World);
    }

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (enemyAudio != null)
            enemyAudio.Play();
        if (hitParticles != null)
        {
            hitParticles.transform.position = hitPoint;
            hitParticles.Play();
        }
        if (healthBar != null)
            healthBar.SetHealth(currentHealth, startingHealth);
        if (currentHealth <= 0)
            Death();
    }

    void Death()
    {
        isDead = true;
        if (!scoreAwarded)
        {
            scoreAwarded = true;
            ScoreManager.AddScore(scoreValue);
        }
        if (capsuleCollider != null)
            capsuleCollider.isTrigger = true;
        if (anim != null)
            anim.SetTrigger("Dead");
        if (enemyAudio != null && deathClip != null)
        {
            enemyAudio.clip = deathClip;
            enemyAudio.Play();
        }
        if (healthBar != null)
            healthBar.SetVisible(false);

        // Animation events normally call StartSinking. Keep a fallback so all
        // enemy variants are cleaned up even when their clip has no event.
        Invoke("StartSinking", 1.25f);
    }

    public void StartSinking()
    {
        if (isSinking)
            return;

        CancelInvoke("StartSinking");
        NavMeshAgent nav = GetComponent<NavMeshAgent>();
        if (nav != null)
            nav.enabled = false;
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
            body.isKinematic = true;
        isSinking = true;
        Destroy(gameObject, 2f);
    }
}
