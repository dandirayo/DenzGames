using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SideWall : MonoBehaviour
{
    // Pemain yang akan bertambah skornya jika bola menyentuh dinding ini.
    public PlayerControl player;

    // Skrip GameManager untuk mengakses skor maksimal
    [SerializeField]
    private GameManager gameManager;

    //============================================================================
    void Start()
    {
        // Referensi ini kosong di scene, jadi cari otomatis
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    //============================================================================
    // Akan dipanggil ketika objek lain ber-collider (bola) bersentuhan dengan dinding.
    void OnTriggerEnter2D(Collider2D anotherCollider)
    {
        // Jika objek tersebut bernama "Ball":
        if (anotherCollider.name == "Ball")
        {
            // Tambahkan skor ke pemain
            player.IncrementScore();

            // Skor maksimal diambil dari GameManager (bukan angka tetap)
            int maxScore = gameManager != null ? gameManager.maxScore : 5;

            // Jika skor pemain belum mencapai skor maksimal...
            if (player.Score < maxScore)
            {
                // ...restart game setelah bola mengenai dinding.
                anotherCollider.gameObject.SendMessage("RestartGame", 2.0f, SendMessageOptions.RequireReceiver);
            }
        }
    }

}
