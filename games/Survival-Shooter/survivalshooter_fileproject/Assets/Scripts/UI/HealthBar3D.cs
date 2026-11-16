using UnityEngine;

// Bar HP yang melayang di atas karakter (world space) dan selalu menghadap kamera.
// Dibuat lewat kode (HealthBar3D.Create) supaya tidak perlu prefab / aset gambar.
public class HealthBar3D : MonoBehaviour
{
    const float BarHeight = 0.14f;
    const float Border = 0.03f;

    static Sprite whiteSprite;

    Transform fill;
    SpriteRenderer fillRenderer;
    Transform cam;
    float width;
    Color fullColor;
    Color lowColor;

    // target    : karakter yang HP-nya ditampilkan (bar jadi child-nya)
    // width     : lebar bar dalam unit dunia
    // fullColor : warna saat HP penuh, lowColor : warna saat HP hampir habis
    public static HealthBar3D Create(Transform target, float width, Color fullColor, Color lowColor)
    {
        GameObject root = new GameObject("HealthBar");
        root.transform.SetParent(target, false);

        // Tinggi bar = di atas collider karakter
        float height = 2f;
        Collider col = target.GetComponent<Collider>();
        if (col != null)
        {
            height = col.bounds.max.y - target.position.y + 0.35f;
        }
        root.transform.position = target.position + Vector3.up * height;

        // Netralkan scale parent supaya ukuran bar konsisten
        Vector3 s = target.lossyScale;
        root.transform.localScale = new Vector3(
            s.x != 0f ? 1f / s.x : 1f,
            s.y != 0f ? 1f / s.y : 1f,
            s.z != 0f ? 1f / s.z : 1f);

        HealthBar3D bar = root.AddComponent<HealthBar3D>();
        bar.width = width;
        bar.fullColor = fullColor;
        bar.lowColor = lowColor;

        // Latar (hitam transparan)
        GameObject bg = CreateQuad("Background", root.transform, new Color(0f, 0f, 0f, 0.7f), 1000, 0.5f);
        bg.transform.localScale = new Vector3(width + Border * 2f, BarHeight + Border * 2f, 1f);

        // Isi (pivot di kiri supaya mengecil ke kiri)
        GameObject fillObj = CreateQuad("Fill", root.transform, fullColor, 1001, 0f);
        fillObj.transform.localPosition = new Vector3(-width * 0.5f, 0f, 0f);
        fillObj.transform.localScale = new Vector3(width, BarHeight, 1f);

        bar.fill = fillObj.transform;
        bar.fillRenderer = fillObj.GetComponent<SpriteRenderer>();
        bar.SetRatio(1f);
        return bar;
    }

    static GameObject CreateQuad(string name, Transform parent, Color color, int sortingOrder, float pivotX)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSprite(pivotX);
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return go;
    }

    static Sprite GetSprite(float pivotX)
    {
        // Sprite 1x1 unit warna putih; warna diatur lewat SpriteRenderer.color
        if (whiteSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0f, 0.5f), 1f);
        }

        if (pivotX > 0f)
        {
            Texture2D tex = whiteSprite.texture;
            return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(pivotX, 0.5f), 1f);
        }
        return whiteSprite;
    }

    // ratio: 0..1
    public void SetRatio(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);

        if (fill != null)
        {
            fill.localScale = new Vector3(width * ratio, BarHeight, 1f);
        }
        if (fillRenderer != null)
        {
            fillRenderer.color = Color.Lerp(lowColor, fullColor, ratio);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            Camera main = Camera.main;
            if (main == null) return;
            cam = main.transform;
        }

        // Billboard: selalu menghadap kamera
        transform.rotation = cam.rotation;
    }
}
