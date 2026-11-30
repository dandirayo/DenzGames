using UnityEngine;

public class SideWall : MonoBehaviour
{
    public PlayerControl player;

    [SerializeField]
    private GameManager gameManager;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D anotherCollider)
    {
        if (anotherCollider.GetComponent<BallControl>() == null || gameManager == null || player == null)
        {
            return;
        }

        gameManager.ScorePoint(player);
    }
}
