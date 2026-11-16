using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    public float timeBetweenAttacks = 0.5f;
    public int attackDamage = 10;

    Animator anim;
    GameObject player;
    PlayerHealth playerHealth;
    EnemyHealth enemyHealth;
    bool playerInRange;
    float timer;


    void Awake()
    {
        //Mencari game object dengan tag "Player"
        player = GameObject.FindGameObjectWithTag("Player");

        //mendapatkan komponen player health
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        //mendapatkan komponen Animator
        anim = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
    }


    //Callback jika ada suatu object masuk kedalam trigger
    void OnTriggerEnter(Collider other)
    {
        //Set player in range
        if (other.gameObject == player)
        {
            playerInRange = true;
        }
    }

    //Callback jika ada object yang keluar dari trigger
    void OnTriggerExit(Collider other)
    {
        //Set player not in range
        if (other.gameObject == player)
        {
            playerInRange = false;
        }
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

        bool enemyAlive = enemyHealth == null || enemyHealth.currentHealth > 0;

        if (timer >= timeBetweenAttacks && playerInRange && enemyAlive)
        {
            Attack();
        }

        //mentrigger animasi PlayerDead jika darah player kurang dari sama dengan 0
        if (playerHealth.currentHealth <= 0 && anim != null)
        {
            anim.SetTrigger("PlayerDead");
        }
    }


    void Attack()
    {
        //Reset timer
        timer = 0f;

        //Taking Damage
        if (playerHealth.currentHealth > 0)
        {
            playerHealth.TakeDamage(attackDamage);
        }
    }
}
