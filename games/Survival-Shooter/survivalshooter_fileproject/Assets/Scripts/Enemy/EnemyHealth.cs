using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int startingHealth = 100;
    public int currentHealth;
    public float sinkSpeed = 2.5f;
    public int scoreValue = 10;
    public AudioClip deathClip;

    [Header("Health Bar")]
    public bool showHealthBar = true;
    public float healthBarWidth = 1.1f;

    Animator anim;
    AudioSource enemyAudio;
    ParticleSystem hitParticles;
    CapsuleCollider capsuleCollider;
    HealthBar3D healthBar;
    bool isDead;
    bool isSinking;


    void Awake ()
    {
        anim = GetComponent <Animator> ();
        enemyAudio = GetComponent <AudioSource> ();
        hitParticles = GetComponentInChildren <ParticleSystem> ();
        capsuleCollider = GetComponent <CapsuleCollider> ();

        currentHealth = startingHealth;

        // Musuh harus ada di layer "Shootable" supaya bisa terkena tembakan player
        int shootableLayer = LayerMask.NameToLayer ("Shootable");
        if (shootableLayer >= 0)
        {
            gameObject.layer = shootableLayer;
        }

        if (showHealthBar)
        {
            Color barColor = new Color (0.9f, 0.15f, 0.15f, 1f);
            healthBar = HealthBar3D.Create (transform, healthBarWidth, barColor, barColor);
        }
    }


    void Update ()
    {
        if (isSinking)
        {
            transform.Translate (-Vector3.up * sinkSpeed * Time.deltaTime);
        }
    }


    public void TakeDamage (int amount, Vector3 hitPoint)
    {
        if (isDead)
            return;

        if (enemyAudio != null && enemyAudio.clip != null)
            enemyAudio.Play ();

        currentHealth -= amount;

        if (healthBar != null)
            healthBar.SetRatio ((float) currentHealth / startingHealth);

        if (hitParticles != null)
        {
            hitParticles.transform.position = hitPoint;
            hitParticles.Play();
        }

        if (currentHealth <= 0)
        {
            Death ();
        }
    }


    void Death ()
    {
        isDead = true;

        if (capsuleCollider != null)
            capsuleCollider.isTrigger = true;

        if (healthBar != null)
            healthBar.Hide ();

        if (anim != null)
            anim.SetTrigger ("Dead");

        if (enemyAudio != null && deathClip != null)
        {
            enemyAudio.clip = deathClip;
            enemyAudio.Play ();
        }

        ScoreManager.score += scoreValue;

        // Cadangan kalau animasi tidak memanggil StartSinking lewat Animation Event
        Invoke ("StartSinking", 2f);
    }


    public void StartSinking ()
    {
        if (isSinking)
            return;

        UnityEngine.AI.NavMeshAgent nav = GetComponent<UnityEngine.AI.NavMeshAgent> ();
        if (nav != null)
            nav.enabled = false;

        Rigidbody body = GetComponent<Rigidbody> ();
        if (body != null)
            body.isKinematic = true;

        isSinking = true;
        Destroy (gameObject, 2f);
    }
}
