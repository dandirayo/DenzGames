using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public int damagePerShot = 20;
    public float timeBetweenBullets = 0.15f;
    public float range = 100f;

    float timer;
    int shootableMask;
    ParticleSystem gunParticles;
    LineRenderer gunLine;
    AudioSource gunAudio;
    Light gunLight;
    const float effectsDisplayTime = 0.2f;

    void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");
        if (shootableMask == 0)
        {
            // Layer "Shootable" belum ada -> tembak apa saja yang punya collider
            shootableMask = Physics.DefaultRaycastLayers;
        }

        gunParticles = GetComponent<ParticleSystem>();
        gunAudio = GetComponent<AudioSource>();
        gunLight = GetComponent<Light>();

        if (gunLight == null)
        {
            gunLight = gameObject.AddComponent<Light>();
            gunLight.type = LightType.Point;
            gunLight.color = new Color(1f, 0.75f, 0.25f);
            gunLight.range = 3f;
            gunLight.intensity = 2f;
        }

        gunLine = GetComponent<LineRenderer>();
        if (gunLine == null)
        {
            gunLine = gameObject.AddComponent<LineRenderer>();
            gunLine.material = new Material(Shader.Find("Sprites/Default"));
            gunLine.startColor = Color.yellow;
            gunLine.endColor = new Color(1f, 0.35f, 0f, 0.15f);
            gunLine.startWidth = 0.045f;
            gunLine.endWidth = 0.015f;
            gunLine.positionCount = 2;
            gunLine.useWorldSpace = true;
        }

        DisableEffects();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (Time.timeScale > 0f && timer >= timeBetweenBullets && IsFirePressed())
            Shoot();

        if (timer >= timeBetweenBullets * effectsDisplayTime)
            DisableEffects();
    }

    static bool IsFirePressed()
    {
#if DENZGAMES_SURVIVAL_STANDALONE
        // The shipped player's Input Manager only contains Fire1.
        return Input.GetButton("Fire1");
#else
        return Input.GetButton("Fire1") || Input.GetButton("FireGamepad");
#endif
    }

    public void DisableEffects()
    {
        if (gunLine != null)
            gunLine.enabled = false;
        if (gunLight != null)
            gunLight.enabled = false;
    }

    void Shoot()
    {
        timer = 0f;

        if (gunAudio != null && gunAudio.clip != null)
            gunAudio.Play();
        if (gunLight != null)
            gunLight.enabled = true;
        if (gunParticles != null)
        {
            gunParticles.Stop();
            gunParticles.Play();
        }

        gunLine.enabled = true;
        gunLine.SetPosition(0, transform.position);

        Ray shootRay = new Ray(transform.position, transform.forward);
        RaycastHit shootHit;
        int mask = shootableMask == 0 ? Physics.DefaultRaycastLayers : shootableMask;

        if (Physics.Raycast(shootRay, out shootHit, range, mask, QueryTriggerInteraction.Ignore))
        {
            EnemyHealth enemyHealth = shootHit.collider.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damagePerShot, shootHit.point);
            gunLine.SetPosition(1, shootHit.point);
        }
        else
        {
            gunLine.SetPosition(1, shootRay.origin + shootRay.direction * range);
        }
    }

    void OnDisable()
    {
        DisableEffects();
    }
}
