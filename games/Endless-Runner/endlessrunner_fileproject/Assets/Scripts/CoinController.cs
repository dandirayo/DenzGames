using UnityEngine;

// FITUR: koin/collectible untuk skor bonus.
// Taruh di GameObject koin dengan Collider2D "Is Trigger" = true.
[RequireComponent(typeof(Collider2D))]
public class CoinController : MonoBehaviour
{
    public string playerTag = "Player";
    public int bonusScore = 10;

    [Header("Optional FX")]
    public AudioClip pickupSound;
    public GameObject pickupVfx;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        CharacterMoveController character = other.GetComponent<CharacterMoveController>();
        ScoreController scoreController = character != null ? character.score : null;
        if (scoreController != null)
        {
            scoreController.AddBonusScore(bonusScore);
            RunnerProgress.AddCoin();
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
        if (pickupVfx != null)
        {
            Instantiate(pickupVfx, transform.position, Quaternion.identity);
        }

        // Koin dinonaktifkan (bukan Destroy) karena terrain-nya di-pool.
        // TerrainTemplateController mengaktifkan lagi koin ini saat terrain dipakai ulang.
        gameObject.SetActive(false);
    }
}
