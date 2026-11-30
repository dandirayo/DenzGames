using UnityEngine;

public class BallControl : MonoBehaviour
{
    private Rigidbody2D rigidBody2D;
    private GameManager gameManager;
    private PongBallVisuals visuals;
    private float currentSpeed;

    // Kept for compatibility with the existing scene serialization.
    public float xInitialForce;
    public float yInitialForce;
    public float baseSpeed = 10f;
    public float maximumSpeed = 18f;
    public float speedIncreasePerPaddleHit = 0.45f;

    public Vector2 Velocity
    {
        get { return rigidBody2D == null ? Vector2.zero : rigidBody2D.velocity; }
    }

    private Vector2 trajectoryOrigin;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();

        // "BallAtCollision" (bola bayangan lintasan) memakai skrip ini tanpa Rigidbody2D
        // sebagai penanda agar diabaikan Trajectory; jangan dijalankan sebagai bola asli.
        if (rigidBody2D == null)
        {
            enabled = false;
            return;
        }

        trajectoryOrigin = transform.position;
        currentSpeed = baseSpeed;
    }

    private void Start()
    {
        ResetBall();
    }

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
        if (rigidBody2D == null)
        {
            rigidBody2D = GetComponent<Rigidbody2D>();
        }

        if (baseSpeed <= 0f) baseSpeed = 10f;
        if (maximumSpeed < baseSpeed) maximumSpeed = 18f;
        if (speedIncreasePerPaddleHit <= 0f) speedIncreasePerPaddleHit = 0.45f;

        visuals = GetComponent<PongBallVisuals>();
        if (visuals == null)
        {
            visuals = gameObject.AddComponent<PongBallVisuals>();
        }
    }

    public void ResetBall()
    {
        CancelInvoke();
        transform.position = Vector2.zero;
        rigidBody2D.velocity = Vector2.zero;
        rigidBody2D.angularVelocity = 0f;
        currentSpeed = Mathf.Max(1f, baseSpeed);
        trajectoryOrigin = transform.position;
        if (visuals != null)
        {
            visuals.ResetVisuals();
        }
    }

    public void Serve(int horizontalDirection)
    {
        currentSpeed = Mathf.Max(1f, baseSpeed);
        var direction = horizontalDirection == 0
            ? (Random.value < 0.5f ? -1 : 1)
            : (horizontalDirection < 0 ? -1 : 1);
        var vertical = Random.Range(-0.55f, 0.55f);
        if (Mathf.Abs(vertical) < 0.18f)
        {
            vertical = vertical < 0f ? -0.18f : 0.18f;
        }

        rigidBody2D.velocity = new Vector2(direction, vertical).normalized * currentSpeed;
    }

    // Compatibility entry points for the original scene and older messages.
    public void PushBall()
    {
        Serve(0);
    }

    public void RestartGame()
    {
        ResetBall();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameManager == null || gameManager.MatchState != PongMatchState.Playing)
        {
            return;
        }

        var paddle = collision.collider.GetComponentInParent<PlayerControl>();
        if (paddle != null)
        {
            currentSpeed = Mathf.Min(
                maximumSpeed,
                Mathf.Max(baseSpeed, rigidBody2D.velocity.magnitude) + speedIncreasePerPaddleHit);
            var extent = Mathf.Max(0.1f, collision.collider.bounds.extents.y);
            var offset = Mathf.Clamp((transform.position.y - paddle.transform.position.y) / extent, -1f, 1f);
            var awayFromPaddle = paddle.transform.position.x < transform.position.x ? 1f : -1f;
            var angle = offset * 60f * Mathf.Deg2Rad;
            var direction = new Vector2(awayFromPaddle * Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
            rigidBody2D.velocity = direction * currentSpeed;
            gameManager.OnPaddleHit();
        }
        else
        {
            var velocity = rigidBody2D.velocity;
            var speed = Mathf.Clamp(velocity.magnitude, baseSpeed, maximumSpeed);
            if (Mathf.Abs(velocity.x) < speed * 0.28f)
            {
                var sign = velocity.x == 0f ? (Random.value < 0.5f ? -1f : 1f) : Mathf.Sign(velocity.x);
                velocity.x = sign * speed * 0.28f;
            }

            rigidBody2D.velocity = velocity.normalized * speed;
            gameManager.OnWallHit();
        }

        if (visuals != null)
        {
            visuals.PlayImpact();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        trajectoryOrigin = transform.position;
    }

    public Vector2 TrajectoryOrigin
    {
        get { return trajectoryOrigin; }
    }
}
