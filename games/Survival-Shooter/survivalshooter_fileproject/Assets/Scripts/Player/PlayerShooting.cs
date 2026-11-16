using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public int damagePerShot = 20;
    public float timeBetweenBullets = 0.15f;
    public float range = 100f;

    float timer;
    Ray shootRay;
    RaycastHit shootHit;
    int shootableMask;
    ParticleSystem gunParticles;   // opsional
    LineRenderer gunLine;
    AudioSource gunAudio;
    Light gunLight;
    float effectsDisplayTime = 0.2f;

    void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");
        if (shootableMask == 0)
        {
            // Layer "Shootable" belum ada -> tembak apa saja yang punya collider
            shootableMask = Physics.DefaultRaycastLayers;
        }

        gunParticles = GetComponent<ParticleSystem>();
        gunLine = GetComponent<LineRenderer>();
        gunAudio = GetComponent<AudioSource>();
        gunLight = GetComponent<Light>();

        // Efek tembakan dibuat otomatis kalau belum dipasang di Inspector
        if (gunLine == null)
        {
            gunLine = gameObject.AddComponent<LineRenderer>();
            gunLine.positionCount = 2;
            gunLine.useWorldSpace = true;
            gunLine.startWidth = 0.06f;
            gunLine.endWidth = 0.02f;
            gunLine.startColor = new Color(1f, 0.9f, 0.4f, 1f);
            gunLine.endColor = new Color(1f, 0.6f, 0.1f, 0.6f);
            gunLine.material = new Material(Shader.Find("Sprites/Default"));
            gunLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            gunLine.receiveShadows = false;
        }
        if (gunLight == null)
        {
            gunLight = gameObject.AddComponent<Light>();
            gunLight.type = LightType.Point;
            gunLight.color = new Color(1f, 0.85f, 0.3f);
            gunLight.range = 6f;
            gunLight.intensity = 2f;
            gunLight.shadows = LightShadows.None;
        }
        if (gunAudio == null)
        {
            gunAudio = gameObject.AddComponent<AudioSource>();
            gunAudio.playOnAwake = false;
        }

        gunLine.enabled = false;
        gunLight.enabled = false;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Time.timeScale > 0: tidak menembak saat game di-pause
        if (Input.GetButton("Fire1") && timer >= timeBetweenBullets && Time.timeScale > 0f)
        {
            Shoot();
        }

        if (timer >= timeBetweenBullets * effectsDisplayTime)
        {
            DisableEffects();
        }
    }

    public void DisableEffects()
    {
        if (gunLine != null) gunLine.enabled = false;
        if (gunLight != null) gunLight.enabled = false;
    }

    void Shoot()
    {
        timer = 0f;

        if (gunAudio != null && gunAudio.clip != null)
        {
            gunAudio.Play();
        }

        gunLight.enabled = true;

        if (gunParticles != null)
        {
            gunParticles.Stop();
            gunParticles.Play();
        }

        gunLine.enabled = true;
        gunLine.SetPosition(0, transform.position);

        shootRay.origin = transform.position;
        shootRay.direction = transform.forward;

        // Trigger collider (mis. area serang musuh, musuh yang sudah mati) diabaikan
        if (Physics.Raycast(shootRay, out shootHit, range, shootableMask, QueryTriggerInteraction.Ignore))
        {
            EnemyHealth enemyHealth = shootHit.collider.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damagePerShot, shootHit.point);
            }

            gunLine.SetPosition(1, shootHit.point);
        }
        else
        {
            gunLine.SetPosition(1, shootRay.origin + shootRay.direction * range);
        }
    }
}
