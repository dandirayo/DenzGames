using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    const int DefaultMaximumActiveEnemies = 40;

    public PlayerHealth playerHealth;
    public GameObject enemy;
    public float spawnTime = 3f;
    public Transform[] spawnPoints;
    public int maximumActiveEnemies = DefaultMaximumActiveEnemies;
    float spawnTimer;


    void Start()
    {
        if (maximumActiveEnemies <= 0)
            maximumActiveEnemies = DefaultMaximumActiveEnemies;
        if (spawnTime <= 0f)
            spawnTime = 3f;

    }

    void Update()
    {
        if (!SurvivalSession.CanSpawn) return;
        spawnTimer += Time.deltaTime;
        float interval = spawnTime / Mathf.Max(0.1f, SurvivalSession.SpawnMultiplier);
        if (spawnTimer >= interval)
        {
            spawnTimer = 0f;
            Spawn();
        }
    }


    void Spawn()
    {
        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth == null || playerHealth.currentHealth <= 0 ||
            enemy == null || spawnPoints == null || spawnPoints.Length == 0 ||
            EnemyHealth.ActiveCount >= maximumActiveEnemies)
            return;

        int spawnPointIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[spawnPointIndex];
        if (spawnPoint == null)
            return;

        GameObject spawnedEnemy = Instantiate(enemy, spawnPoint.position, spawnPoint.rotation);
        EnemyRuntimeBootstrap.EnsureEnemy(spawnedEnemy);
    }
}
