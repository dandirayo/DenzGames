using UnityEngine;

public class EnemyRuntimeBootstrap : MonoBehaviour
{
    const float ScanInterval = 2f;
    float nextScanTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateBootstrap()
    {
        if (FindObjectOfType<EnemyRuntimeBootstrap>() != null)
            return;

        GameObject bootstrap = new GameObject("Enemy Runtime Bootstrap");
        DontDestroyOnLoad(bootstrap);
        bootstrap.AddComponent<EnemyRuntimeBootstrap>();
    }

    void Update()
    {
        if (Time.unscaledTime < nextScanTime)
            return;

        nextScanTime = Time.unscaledTime + ScanInterval;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
            EnsureEnemy(enemy);
    }

    public static EnemyMovement EnsureEnemy(GameObject enemy)
    {
        if (enemy == null)
            return null;

        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement == null)
            movement = enemy.AddComponent<EnemyMovement>();
        return movement;
    }
}
