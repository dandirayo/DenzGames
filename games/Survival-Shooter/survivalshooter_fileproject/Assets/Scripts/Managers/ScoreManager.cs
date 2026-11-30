using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static int score;
    static ScoreManager instance;

    Text text;
    Color baseColor;
    int baseFontSize;
    float pulseTimer;


    void Awake ()
    {
        instance = this;
        text = GetComponent <Text> ();
        score = 0;
        EnemyHealth.ResetActiveCount();

        if (FindObjectOfType<SurvivalSession>() == null)
            gameObject.AddComponent<SurvivalSession>();

        if (text != null)
        {
            baseColor = text.color;
            baseFontSize = text.fontSize;
        }

        // RuntimeInitializeOnLoadMethod entries added after a Unity player was
        // built are not registered in that existing player. ScoreManager is
        // already serialized in Level_01, so it is the reliable bootstrap for
        // the menu and enemy compatibility layer in both source and standalone.
        if (FindObjectOfType<MainMenuController>() == null)
            gameObject.AddComponent<MainMenuController>();
        if (FindObjectOfType<EnemyRuntimeBootstrap>() == null)
            gameObject.AddComponent<EnemyRuntimeBootstrap>();
    }


    void Update ()
    {
        if (text == null)
            return;

        text.text = "Score: " + score;
        if (pulseTimer > 0f)
        {
            pulseTimer -= Time.unscaledDeltaTime;
            text.color = Color.Lerp(baseColor, new Color(1f, 0.82f, 0.18f), pulseTimer / 0.35f);
            text.fontSize = baseFontSize + 4;
        }
        else
        {
            text.color = baseColor;
            text.fontSize = baseFontSize;
        }
    }

    public static void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        score += Mathf.Max(1, Mathf.RoundToInt(amount * SurvivalSession.ScoreMultiplier));
        if (instance != null)
            instance.pulseTimer = 0.35f;
    }
}
