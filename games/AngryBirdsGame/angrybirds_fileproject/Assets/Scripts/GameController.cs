using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameController : MonoBehaviour
{
    public SlingShooter SlingShooter;
    public TrailController TrailController;
    public List<Bird> Birds;
    public List<Enemy> Enemies;
    private bool _isGameEnded = false;   // menang: semua musuh kalah
    private bool _isOutOfBirds = false;  // burung habis

    private Bird _shotBird;
    public BoxCollider2D TapCollider;


    void Start()
    {
        for (int i = 0; i < Birds.Count; i++)
        {
            Birds[i].OnBirdDestroyed += ChangeBird;
            Birds[i].OnBirdShot += AssignTrail;
        }

        for (int i = 0; i < Enemies.Count; i++)
        {
            Enemies[i].OnEnemyDestroyed += CheckGameEnd;
        }
        TapCollider.enabled = false;
        SlingShooter.InitiateBird(Birds[0]);
    }
    public void AssignTrail(Bird bird)
    {
        // Simpan burung yang sedang terbang supaya tap layar bisa mengaktifkan
        // kemampuan khususnya (mis. boost Yellow Bird). Sebelumnya tidak pernah diisi.
        _shotBird = bird;

        TrailController.SetBird(bird);
        StartCoroutine(TrailController.SpawnTrail());
        TapCollider.enabled = true;
    }
    void OnMouseUp()
    {
        if (_shotBird != null)
        {
            _shotBird.OnTap();
        }
    }

    public void ChangeBird()
    {
        TapCollider.enabled = false;
        _shotBird = null;

        if (_isGameEnded)
        {
            return;
        }
        Birds.RemoveAt(0);

        if (Birds.Count > 0)
        {
            SlingShooter.InitiateBird(Birds[0]);
        }
        else
        {
            // Burung habis dan musuh masih ada -> kalah
            _isOutOfBirds = true;
        }
    }



    public void CheckGameEnd(GameObject destroyedEnemy)
    {
        for (int i = 0; i < Enemies.Count; i++)
        {
            if (Enemies[i].gameObject == destroyedEnemy)
            {
                Enemies.RemoveAt(i);
                break;
            }
        }

        if (Enemies.Count == 0)
        {
            _isGameEnded = true;
        }
    }

    // Pesan menang / kalah dan tombol restart (tidak butuh Canvas di scene)
    void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 90, 30), "RESTART"))
        {
            Restart();
        }

        string message = null;
        if (_isGameEnded)
        {
            message = "YOU WIN!";
        }
        else if (_isOutOfBirds && Enemies.Count > 0)
        {
            message = "GAME OVER";
        }

        if (message != null)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 48;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 80), message, style);

            if (GUI.Button(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 30, 140, 40), "PLAY AGAIN"))
            {
                Restart();
            }
        }
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
