using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject enemy;
    public float spawnTime = 3f;
    public Transform[] spawnPoints;


    void Start()
    {
        //Mengeksekusi fungs Spawn setiap beberapa detik sesui dengan nilai spawnTime
        InvokeRepeating("Spawn", spawnTime, spawnTime);
    }


    void Spawn()
    {
        //Jika player telah mati maka tidak membuat enemy baru
        if (playerHealth.currentHealth <= 0f)
        {
            return;
        }

        //Mendapatkan nilai random
        int spawnPointIndex = Random.Range(0, spawnPoints.Length);

        //Memduplikasi enemy
        GameObject newEnemy = Instantiate(enemy, spawnPoints[spawnPointIndex].position, spawnPoints[spawnPointIndex].rotation);

        //Pastikan setiap musuh punya darah dan bisa menyerang (prefab Zombunny hanya punya EnemyMovement)
        if (newEnemy.GetComponent<EnemyHealth>() == null)
        {
            newEnemy.AddComponent<EnemyHealth>();
        }
        if (newEnemy.GetComponent<EnemyAttack>() == null)
        {
            newEnemy.AddComponent<EnemyAttack>();
        }
    }
}