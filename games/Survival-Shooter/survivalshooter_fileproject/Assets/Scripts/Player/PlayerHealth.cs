using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int startingHealth = 100;
    public int currentHealth;
    public Slider healthSlider;
    public Image damageImage;
    public AudioClip deathClip;
    public float flashSpeed = 5f;
    public Color flashColour = new Color(1f, 0f, 0f, 0.1f);

    [Header("Health Bar di atas karakter")]
    public bool showHealthBar = true;
    public float healthBarWidth = 1.4f;

    [Header("Restart")]
    public float restartDelay = 3f;


    Animator anim;
    AudioSource playerAudio;
    PlayerMovement playerMovement;
    PlayerShooting playerShooting;
    HealthBar3D healthBar;
    bool isDead;
    bool damaged;
    void Awake()
    {
        //Mendapatkan refernce komponen
        anim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        playerMovement = GetComponent<PlayerMovement>();
        playerShooting = GetComponentInChildren<PlayerShooting>();

        currentHealth = startingHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = startingHealth;
            healthSlider.value = currentHealth;
        }

        if (showHealthBar)
        {
            healthBar = HealthBar3D.Create(
                transform,
                healthBarWidth,
                new Color(0.2f, 0.9f, 0.3f, 1f),   // hijau saat penuh
                new Color(0.95f, 0.15f, 0.15f, 1f)); // merah saat hampir habis
        }
    }


    void Update()
    {
        if (damageImage == null)
        {
            damaged = false;
            return;
        }

        //Jika terkena damaage
        if (damaged)
        {
            //Merubah warna gambar menjadi value dari flashColour
            damageImage.color = flashColour;
        }
        else
        {
            //Fade out damage image
            damageImage.color = Color.Lerp(damageImage.color, Color.clear, flashSpeed * Time.deltaTime);
        }

        //Set damage to false
        damaged = false;
    }

    //fungsi untuk mendapatkan damage
    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        damaged = true;

        //mengurangi health
        currentHealth = Mathf.Max(0, currentHealth - amount);

        //Merubah tampilan dari health slider
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (healthBar != null)
            healthBar.SetRatio((float) currentHealth / startingHealth);

        //Memainkan suara ketika terkena damage
        if (playerAudio != null)
            playerAudio.Play();

        //Memanggil method Death() jika darahnya kurang dari sama dengan 0 dan belum mati
        if (currentHealth <= 0 && !isDead)
        {
            Death();
        }
    }


    void Death()
    {
        isDead = true;

        if (playerShooting != null)
        {
            playerShooting.DisableEffects();
            playerShooting.enabled = false;
        }

        if (healthBar != null)
            healthBar.Hide();

        //mentrigger animasi Die
        if (anim != null)
            anim.SetTrigger("Die");

        //Memainkan suara ketika mati
        if (playerAudio != null)
        {
            if (deathClip != null)
                playerAudio.clip = deathClip;
            playerAudio.Play();
        }

        //mematikan script player movement
        if (playerMovement != null)
            playerMovement.enabled = false;

        //main lagi otomatis setelah beberapa detik
        Invoke("RestartLevel", restartDelay);
    }


    public void RestartLevel()
    {
        //meload ulang scene yang sedang aktif (tidak bergantung pada Build Settings index 0)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
