using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallControl : MonoBehaviour
{
    // Rigidbody 2D bola
    private Rigidbody2D rigidBody2D;

    // Besarnya gaya awal yang diberikan untuk mendorong bola
    public float xInitialForce;
    public float yInitialForce;

    void ResetBall()
    {
        if (rigidBody2D == null) return;

        // Reset posisi menjadi (0,0)
        transform.position = Vector2.zero;

        // Reset kecepatan menjadi (0,0)
        rigidBody2D.velocity = Vector2.zero;
    }
    //============================================================================
    void PushBall()
    {
        // Tentukan nilai komponen y dari gaya dorong antara -yInitialForce dan yInitialForce
        float yRandomInitialForce = Random.Range(-yInitialForce, yInitialForce);

        // Tentukan nilai acak antara 0 (inklusif) dan 2 (eksklusif)
        float randomDirection = Random.Range(0, 2);

        // Jika nilainya di bawah 1, bola bergerak ke kiri. 
        // Jika tidak, bola bergerak ke kanan.
        if (randomDirection < 1.0f)
        {
            // Gunakan gaya untuk menggerakkan bola ini.
            rigidBody2D.AddForce(new Vector2(-xInitialForce, yRandomInitialForce));
        }
        else
        {
            rigidBody2D.AddForce(new Vector2(xInitialForce, yRandomInitialForce));
        }
    }
    //============================================================================
    void RestartGame()
    {
        // Batalkan dorongan yang masih menunggu, supaya klik RESTART berulang
        // atau gol beruntun tidak mendorong bola dua kali.
        CancelInvoke("PushBall");

        // Kembalikan bola ke posisi semula
        ResetBall();

        // Setelah 2 detik, berikan gaya ke bola
        Invoke("PushBall", 1);
    }

    //============================================================================
    // Titik asal lintasan bola saat ini
    private Vector2 trajectoryOrigin;

    //============================================================================
    void Start()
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
        // Mulai game
        RestartGame();
    }

    //============================================================================
    // Ketika bola beranjak dari sebuah tumbukan, rekam titik tumbukan tersebut
    private void OnCollisionExit2D(Collision2D collision)
    {
        trajectoryOrigin = transform.position;
    }

    //============================================================================
    // Untuk mengakses informasi titik asal lintasan
    public Vector2 TrajectoryOrigin
    {
        get { return trajectoryOrigin; }
    }
}
