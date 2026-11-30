using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    Transform player;
    PlayerHealth playerHealth;
    EnemyHealth enemyHealth;
    NavMeshAgent nav;
    Rigidbody body;
    float fallbackSpeed;
    float nextPlayerSearchTime;

    void Awake()
    {
        DisableLegacyGameplayComponents();

        FindPlayer();

        int shootableLayer = LayerMask.NameToLayer("Shootable");
        if (shootableLayer >= 0)
            SetLayerRecursively(transform, shootableLayer);

        nav = GetComponent<NavMeshAgent>();
        if (nav == null)
        {
            foreach (NavMeshAgent childAgent in GetComponentsInChildren<NavMeshAgent>(true))
                childAgent.enabled = false;

            nav = gameObject.AddComponent<NavMeshAgent>();
            nav.speed = name.ToLowerInvariant().Contains("hellephant") ? 2f : 3f;
            nav.angularSpeed = 120f;
            nav.acceleration = 8f;
            nav.stoppingDistance = 1.1f;
            nav.radius = 0.3f;
            nav.height = 1.5f;
        }
        fallbackSpeed = name.ToLowerInvariant().Contains("hellephant") ? 2f : 3f;
        if (nav.speed <= 0f)
            nav.speed = fallbackSpeed;
        else
            fallbackSpeed = nav.speed;

        CapsuleCollider bodyCollider = GetComponent<CapsuleCollider>();
        if (bodyCollider == null)
        {
            bodyCollider = gameObject.AddComponent<CapsuleCollider>();
            bodyCollider.radius = 0.5f;
            bodyCollider.height = 1.5f;
            bodyCollider.center = new Vector3(0f, 0.75f, 0f);
        }

        enemyHealth = GetComponent<EnemyHealth>();
        if (enemyHealth == null)
            enemyHealth = gameObject.AddComponent<EnemyHealth>();

        SphereCollider attackTrigger = GetComponent<SphereCollider>();
        if (attackTrigger == null)
        {
            attackTrigger = gameObject.AddComponent<SphereCollider>();
            attackTrigger.radius = 1.35f;
            attackTrigger.center = new Vector3(0f, 0.75f, 0f);
        }
        attackTrigger.isTrigger = true;

        body = GetComponent<Rigidbody>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        if (GetComponent<EnemyAttack>() == null)
            gameObject.AddComponent<EnemyAttack>();
    }

    void Update()
    {
        if ((player == null || playerHealth == null) && Time.unscaledTime >= nextPlayerSearchTime)
        {
            nextPlayerSearchTime = Time.unscaledTime + 0.5f;
            FindPlayer();
        }

        if (player == null || playerHealth == null || enemyHealth == null)
            return;

        if (enemyHealth.currentHealth > 0 && playerHealth.currentHealth > 0)
        {
            if (nav != null && nav.enabled && nav.isOnNavMesh)
            {
                nav.SetDestination(player.position);
            }
            else
            {
                if (nav != null && nav.enabled)
                    nav.enabled = false;
                MoveWithoutNavMesh();
            }
        }
        else if (nav != null && nav.enabled)
        {
            nav.enabled = false;
        }
    }

    void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
            return;

        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<PlayerHealth>();
    }

    void MoveWithoutNavMesh()
    {
        Vector3 difference = player.position - transform.position;
        difference.y = 0f;
        if (difference.sqrMagnitude <= 1.25f * 1.25f)
            return;

        Vector3 direction = difference.normalized;
        Vector3 nextPosition = transform.position + direction * fallbackSpeed * Time.deltaTime;
        if (body != null && body.isKinematic)
            body.position = nextPosition;
        else
            transform.position = nextPosition;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }

    static void SetLayerRecursively(Transform target, int layer)
    {
        target.gameObject.layer = layer;
        foreach (Transform child in target)
            SetLayerRecursively(child, layer);
    }

    void DisableLegacyGameplayComponents()
    {
        foreach (MonoBehaviour component in GetComponents<MonoBehaviour>())
        {
            if (component == null || component == this)
                continue;

            string typeName = component.GetType().FullName;
            if (typeName == "CompleteProject.EnemyMovement" ||
                typeName == "CompleteProject.EnemyAttack" ||
                typeName == "CompleteProject.EnemyHealth")
            {
                component.enabled = false;
            }
        }
    }
}
