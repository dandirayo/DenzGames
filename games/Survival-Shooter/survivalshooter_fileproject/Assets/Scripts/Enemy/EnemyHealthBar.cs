using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    Canvas barCanvas;
    Image fill;

    void Awake()
    {
        GameObject canvasObject = new GameObject("Enemy Health Bar", typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = new Vector3(0f, 2.1f, 0f);
        canvasObject.transform.localScale = Vector3.one * 0.01f;

        barCanvas = canvasObject.GetComponent<Canvas>();
        barCanvas.renderMode = RenderMode.WorldSpace;
        barCanvas.sortingOrder = 20;

        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(120f, 14f);

        GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
        backgroundObject.transform.SetParent(canvasObject.transform, false);
        RectTransform backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = Vector2.zero;
        backgroundRect.offsetMax = Vector2.zero;
        backgroundObject.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.08f, 0.9f);

        GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(backgroundObject.transform, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);
        fill = fillObject.GetComponent<Image>();
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
    }

    void LateUpdate()
    {
        if (Camera.main != null && barCanvas != null)
            barCanvas.transform.rotation = Camera.main.transform.rotation;
    }

    public void SetHealth(int current, int maximum)
    {
        if (fill == null)
            return;

        float normalized = maximum > 0 ? Mathf.Clamp01((float)current / maximum) : 0f;
        fill.fillAmount = normalized;
        fill.color = Color.Lerp(new Color(0.9f, 0.12f, 0.08f), new Color(0.2f, 0.9f, 0.25f), normalized);
    }

    public void SetVisible(bool visible)
    {
        if (barCanvas != null)
            barCanvas.gameObject.SetActive(visible);
    }
}
