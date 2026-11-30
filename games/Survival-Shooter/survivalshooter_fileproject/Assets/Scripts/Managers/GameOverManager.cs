using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public PlayerHealth playerHealth;       
    public float restartDelay = 5f;            


    Animator anim;                          
    bool reported;


    void Awake()
    {
        anim = GetComponent<Animator>();
    }


    void Update()
    {
        if (playerHealth.currentHealth <= 0)
        {
            anim.SetTrigger("GameOver");

            if (!reported)
            {
                reported = true;
                if (SurvivalSession.Instance != null) SurvivalSession.Instance.PlayerDied();
            }
        }
    }
}
