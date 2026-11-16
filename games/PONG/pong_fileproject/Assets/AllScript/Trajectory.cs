using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trajectory : MonoBehaviour
{
    // Skrip, collider, dan rigidbody bola
    public BallControl ball;
    CircleCollider2D ballCollider;
    Rigidbody2D ballRigidbody;

    // Bola "bayangan" yang akan ditampilkan di titik tumbukan
    public GameObject ballAtCollision;

    // Inisialisasi rigidbody dan collider
    void Start()
    {
        ballRigidbody = ball.GetComponent<Rigidbody2D>();
        ballCollider = ball.GetComponent<CircleCollider2D>();
    }

    // Lintasan harus dihitung ulang setiap frame (bola bergerak terus),
    // bukan cuma sekali di Start().
    void Update()
    {
        // Status pantulan lintasan: hanya true jika lintasan bertumbukan dengan objek yang memantulkan bola
        bool drawBallAtCollision = false;

        // Titik tumbukan yang digeser sejauh jari-jari bola, untuk menggambar ballAtCollision
        Vector2 offsetHitPoint = new Vector2();

        // Bola diam (mis. saat menunggu didorong) -> tidak ada lintasan
        if (ballRigidbody.velocity.sqrMagnitude < 0.01f)
        {
            ballAtCollision.SetActive(false);
            return;
        }

        // Tentukan titik tumbukan dengan deteksi pergerakan lingkaran
        RaycastHit2D[] circleCastHit2DArray = Physics2D.CircleCastAll(
            ballRigidbody.position, ballCollider.radius, ballRigidbody.velocity.normalized);

        // Untuk setiap titik tumbukan, ...
        foreach (RaycastHit2D circleCastHit2D in circleCastHit2DArray)
        {
            // Lewati bola itu sendiri dan bola bayangan (garis lintasan digambar dari titik tengah bola)
            if (circleCastHit2D.collider == null ||
                circleCastHit2D.collider.GetComponent<BallControl>() != null)
            {
                continue;
            }

            // Tentukan titik tumbukan dan normalnya
            Vector2 hitPoint = circleCastHit2D.point;
            Vector2 hitNormal = circleCastHit2D.normal;

            // Titik tengah bola pada saat tumbukan = titik tumbukan digeser sejauh jari-jari bola
            offsetHitPoint = hitPoint + hitNormal * ballCollider.radius;

            // Gambar garis lintasan dari titik tengah bola saat ini ke titik tengah bola pada saat bertumbukan
            DottedLine.DottedLine.Instance.DrawDottedLine(ball.transform.position, offsetHitPoint);

            // Kalau bukan sidewall, gambar pantulannya
            if (circleCastHit2D.collider.GetComponent<SideWall>() == null)
            {
                // Hitung vektor datang
                Vector2 inVector = (offsetHitPoint - ball.TrajectoryOrigin).normalized;

                // Hitung vektor keluar
                Vector2 outVector = Vector2.Reflect(inVector, hitNormal);

                // Hitung dot product dari outVector dan hitNormal. Digunakan supaya garis lintasan ketika
                // terjadi tumbukan tegak lurus tidak digambar.
                float outDot = Vector2.Dot(outVector, hitNormal);

                if (outDot > -1.0f && outDot < 1.0f)
                {
                    // Gambar lintasan pantulannya
                    DottedLine.DottedLine.Instance.DrawDottedLine(
                        offsetHitPoint,
                        offsetHitPoint + outVector * 10.0f);

                    // Untuk menggambar bola "bayangan" di prediksi titik tumbukan
                    drawBallAtCollision = true;
                }
            }

            // Hanya gambar lintasan untuk satu titik tumbukan, jadi keluar dari loop
            break;
        }

        // Jika true, gambar bola "bayangan" di prediksi titik tumbukan. Jika tidak, sembunyikan.
        if (drawBallAtCollision)
        {
            ballAtCollision.transform.position = offsetHitPoint;
            ballAtCollision.SetActive(true);
        }
        else
        {
            ballAtCollision.SetActive(false);
        }
    }

    // Saat lintasan dimatikan (tombol debug), sembunyikan bola bayangan juga
    void OnDisable()
    {
        if (ballAtCollision != null)
        {
            ballAtCollision.SetActive(false);
        }
    }
}
