using UnityEngine;

public class Destroyer : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        string tag = col.gameObject.tag;
        if (tag == "Enemy" || tag == "Bird" || tag == "Obstacle")
        {
            // Musuh yang jatuh keluar layar dihitung sebagai kalah
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.MarkDefeated();
            }

            Destroy(col.gameObject);
        }
    }
}
