using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainTemplateController : MonoBehaviour
{
    private const float debugLineHeight = 10.0f;

    // Koin yang sudah diambil dinonaktifkan oleh CoinController. Karena terrain
    // dipakai ulang lewat object pool (SetActive false/true), koin harus
    // diaktifkan lagi setiap terrain muncul kembali, kalau tidak koin hilang selamanya.
    private CoinController[] coins;

    private void Awake()
    {
        coins = GetComponentsInChildren<CoinController>(true);
    }

    private void OnEnable()
    {
        if (coins == null) return;

        foreach (CoinController coin in coins)
        {
            if (coin != null) coin.gameObject.SetActive(true);
        }
    }

    private void OnDrawGizmos()
    {
        Debug.DrawLine
            (transform.position + Vector3.up * debugLineHeight / 2,
            transform.position + Vector3.down * debugLineHeight / 2,
            Color.green);
    }
}
