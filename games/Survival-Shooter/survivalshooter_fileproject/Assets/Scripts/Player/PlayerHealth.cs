using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int startingHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public Image damageImage;
    public AudioClip deathClip;
    public float flashSpeed = 5f;
    public Color flashColour = new Color(1f, 0f, 0f, 0.1f);

    Animator anim;
    AudioSource playerAudio;
    PlayerMovement playerMovement;
    PlayerShooting playerShooting;
    bool isDead;
    bool damaged;

    public bool IsDead { get { return isDead; } }

    void Awake()
    {
        anim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        playerMovement = GetComponent<PlayerMovement>();
        playerShooting = GetComponentInChildren<PlayerShooting>();

        if (playerShooting == null)
        {
            Transform gunBarrel = FindChild(transform, "GunBarrelEnd");
            if (gunBarrel != null)
                playerShooting = gunBarrel.gameObject.AddComponent<PlayerShooting>();
        }

        currentHealth = startingHealth;
        if (healthSlider != null)
        {
            healthSlider.maxValue = startingHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (damageImage != null)
        {
            damageImage.color = damaged
                ? flashColour
                : Color.Lerp(damageImage.color, Color.clear, flashSpeed * Time.deltaTime);
        }
        damaged = false;
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        damaged = true;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        if (healthSlider != null)
            healthSlider.value = currentHealth;
        if (playerAudio != null)
            playerAudio.Play();
        if (currentHealth <= 0)
            Death();
    }

    void Death()
    {
        isDead = true;

        if (playerShooting != null)
        {
            playerShooting.DisableEffects();
            playerShooting.enabled = false;
        }
        if (anim != null)
            anim.SetTrigger("Die");
        if (playerAudio != null)
        {
            playerAudio.clip = deathClip;
            playerAudio.Play();
        }
        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    static Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;
            Transform result = FindChild(child, childName);
            if (result != null)
                return result;
        }
        return null;
    }
}
