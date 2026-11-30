using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float timeBetweenAttacks = 0.5f;
    public int attackDamage = 10;
    public float attackRange = 1.6f;

    Animator anim;
    GameObject player;
    PlayerHealth playerHealth;
    EnemyHealth enemyHealth;
    bool playerInRange;
    float timer;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
        anim = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
        attackDamage = Mathf.Max(1, Mathf.RoundToInt(attackDamage * SurvivalSession.DamageMultiplier));
    }

    void OnTriggerEnter(Collider other)
    {
        if (player != null && (other.gameObject == player || other.transform.IsChildOf(player.transform)))
            playerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (player != null && (other.gameObject == player || other.transform.IsChildOf(player.transform)))
            playerInRange = false;
    }

    void Update()
    {
        if (playerHealth == null) return;

        // EnemyHealth bisa ditambahkan setelah Awake (lihat EnemyManager)
        if (enemyHealth == null)
        {
            enemyHealth = GetComponent<EnemyHealth>();
        }

        timer += Time.deltaTime;
        if (player == null || playerHealth == null)
            return;

        bool closeEnough = (player.transform.position - transform.position).sqrMagnitude <= attackRange * attackRange;
        bool canAttack = enemyHealth == null || enemyHealth.currentHealth > 0;
        if (timer >= timeBetweenAttacks && (playerInRange || closeEnough) && canAttack)
            Attack();
        if (playerHealth.currentHealth <= 0 && anim != null)
            anim.SetTrigger("PlayerDead");
    }

    void Attack()
    {
        timer = 0f;
        if (playerHealth.currentHealth > 0)
            playerHealth.TakeDamage(attackDamage);
    }
}
