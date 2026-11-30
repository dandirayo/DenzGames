using UnityEngine;

public class TowerPlacement : MonoBehaviour
{
    Tower _placedTower;
    SpriteRenderer _renderer;

    void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_placedTower != null)
            return;
        Tower tower = collision.GetComponent<Tower>();
        if (tower != null && !tower.IsPlaced)
        {
            tower.SetPlacePosition(transform.position, this);
            _placedTower = tower;
            SetPreviewColor(new Color(0.25f, 1f, 0.35f, 0.7f));
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (_placedTower == null || _placedTower.IsPlaced || collision.GetComponent<Tower>() != _placedTower)
            return;
        _placedTower.SetPlacePosition(null, null);
        _placedTower = null;
        SetPreviewColor(Color.white);
    }

    public void Release(Tower tower)
    {
        if (_placedTower == tower)
        {
            _placedTower = null;
            SetPreviewColor(Color.white);
        }
    }

    void SetPreviewColor(Color color)
    {
        if (_renderer != null)
            _renderer.color = color;
    }
}
