using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public float Health = 50f;

    public UnityAction<GameObject> OnEnemyDestroyed = delegate { };

    private bool _isHit = false;
    private float _baseHealth;

    void Awake()
    {
        _baseHealth = Health;
    }

    public void ResetForLevel(float healthMultiplier, float baseHealth = -1f)
    {
        if (baseHealth > 0f) _baseHealth = baseHealth;
        _isHit = false;
        Health = Mathf.Max(1f, _baseHealth * Mathf.Max(0.25f, healthMultiplier));
        OnEnemyDestroyed = delegate { };
    }

    // Dipanggil Destroyer saat musuh jatuh keluar layar: tetap dihitung sebagai
    // musuh yang kalah, kalau tidak game tidak bisa dimenangkan.
    public void MarkDefeated()
    {
        _isHit = true;
    }

    void OnDestroy()
    {
        if (_isHit)
        {
            OnEnemyDestroyed(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.GetComponent<Rigidbody2D>() == null) return;

        if (col.gameObject.tag == "Bird")
        {
            _isHit = true;
            Destroy(gameObject);
        }
        else if (col.gameObject.tag == "Obstacle")
        {
            //Hitung damage yang diperoleh
            float damage = col.gameObject.GetComponent<Rigidbody2D>().velocity.magnitude * 10;
            Health -= damage;

            if (Health <= 0)
            {
                _isHit = true;
                Destroy(gameObject);
            }
        }
    }
}
