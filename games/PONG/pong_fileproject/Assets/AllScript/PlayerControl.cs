using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public KeyCode upButton = KeyCode.W;
    public KeyCode downButton = KeyCode.S;
    public float speed = 10f;
    public float yBoundary = 9f;

    private Rigidbody2D rigidBody2D;
    private GameManager gameManager;
    private BallControl ball;
    private PongAiDifficulty aiDifficulty;
    private bool computerControlled;
    private int score;
    private float aiThinkTimer;
    private float aiTargetY;
    private ContactPoint2D lastContactPoint;
    private string gamepadAxis;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
    }

    public void Initialize(GameManager manager, BallControl matchBall)
    {
        gameManager = manager;
        ball = matchBall;
        gamepadAxis = manager.player1 == this ? "P1GamepadVertical" : "P2GamepadVertical";
        if (rigidBody2D == null)
        {
            rigidBody2D = GetComponent<Rigidbody2D>();
        }
    }

    public void ConfigureAsComputer(bool enabled, PongAiDifficulty difficulty)
    {
        computerControlled = enabled;
        aiDifficulty = difficulty;
        aiThinkTimer = 0f;
        aiTargetY = 0f;
    }

    private void Update()
    {
        if (rigidBody2D == null)
        {
            return;
        }

        if (gameManager == null || gameManager.MatchState != PongMatchState.Playing)
        {
            StopMoving();
            return;
        }

        if (computerControlled)
        {
            UpdateComputerMovement();
        }
        else
        {
            UpdateHumanMovement();
        }

        ClampPosition();
    }

    private void UpdateHumanMovement()
    {
        var vertical = 0f;
        if (Input.GetKey(upButton))
        {
            vertical = 1f;
        }
        else if (Input.GetKey(downButton))
        {
            vertical = -1f;
        }

        if (!string.IsNullOrEmpty(gamepadAxis))
        {
            float gamepad = Input.GetAxisRaw(gamepadAxis);
            if (Mathf.Abs(gamepad) > Mathf.Abs(vertical)) vertical = gamepad;
        }

        rigidBody2D.velocity = new Vector2(0f, vertical * speed);
    }

    private void UpdateComputerMovement()
    {
        float speedMultiplier;
        float reactionDelay;
        float predictionError;
        switch (aiDifficulty)
        {
            case PongAiDifficulty.Easy:
                speedMultiplier = 0.62f;
                reactionDelay = 0.28f;
                predictionError = 1.65f;
                break;
            case PongAiDifficulty.Hard:
                speedMultiplier = 1.05f;
                reactionDelay = 0.065f;
                predictionError = 0.22f;
                break;
            default:
                speedMultiplier = 0.82f;
                reactionDelay = 0.14f;
                predictionError = 0.72f;
                break;
        }

        aiThinkTimer -= Time.deltaTime;
        if (aiThinkTimer <= 0f)
        {
            aiThinkTimer = reactionDelay;
            aiTargetY = CalculateAiTarget(predictionError);
        }

        // The original paddles use kinematic Rigidbody2D components. Moving the
        // transform directly is reliable on that setup, while setting velocity
        // can be ignored on some older Unity 2018 player configurations.
        rigidBody2D.velocity = Vector2.zero;
        var position = transform.position;
        position.y = Mathf.MoveTowards(
            position.y,
            aiTargetY,
            speed * speedMultiplier * Time.deltaTime);
        position.y = Mathf.Clamp(position.y, -yBoundary, yBoundary);
        transform.position = position;
    }

    private float CalculateAiTarget(float predictionError)
    {
        if (ball == null)
        {
            return 0f;
        }

        var velocity = ball.Velocity;
        var movingTowardPaddle = velocity.x * Mathf.Sign(transform.position.x) > 0.01f;
        if (!movingTowardPaddle || Mathf.Abs(velocity.x) < 0.01f)
        {
            return 0f;
        }

        var timeToPaddle = Mathf.Abs((transform.position.x - ball.transform.position.x) / velocity.x);
        var rawTarget = ball.transform.position.y + velocity.y * timeToPaddle;
        var reflectedTarget = Mathf.PingPong(rawTarget + yBoundary, yBoundary * 2f) - yBoundary;
        return Mathf.Clamp(reflectedTarget + Random.Range(-predictionError, predictionError), -yBoundary, yBoundary);
    }

    private void ClampPosition()
    {
        var position = transform.position;
        position.y = Mathf.Clamp(position.y, -yBoundary, yBoundary);
        transform.position = position;
    }

    public void ResetPosition()
    {
        var position = transform.position;
        position.y = 0f;
        transform.position = position;
        StopMoving();
    }

    public void StopMoving()
    {
        if (rigidBody2D != null)
        {
            rigidBody2D.velocity = Vector2.zero;
        }
    }

    public void IncrementScore()
    {
        score++;
    }

    public void ResetScore()
    {
        score = 0;
    }

    public int Score
    {
        get { return score; }
    }

    public ContactPoint2D LastContactPoint
    {
        get { return lastContactPoint; }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<BallControl>() != null && collision.contactCount > 0)
        {
            lastContactPoint = collision.GetContact(0);
        }
    }
}
