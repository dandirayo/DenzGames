using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] Image _towerIcon;
    Tower _towerPrefab;
    Tower _currentSpawnedTower;
    Text _priceText;
    TowerKind _kind;

    public void SetTowerPrefab(Tower tower)
    {
        _towerPrefab = tower;
        _kind = tower.Kind;
        _towerIcon.sprite = tower.GetTowerHeadIcon();
        _towerIcon.color = tower.GetTowerHeadIcon() == null ? Color.clear : Color.white;

        GameObject priceObject = new GameObject("Price", typeof(RectTransform), typeof(Text));
        priceObject.transform.SetParent(transform, false);
        RectTransform rect = priceObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0.35f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        _priceText = priceObject.GetComponent<Text>();
        _priceText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        _priceText.fontSize = 14;
        _priceText.alignment = TextAnchor.MiddleCenter;
        _priceText.color = Color.white;
        RefreshAvailability();
    }

    public void RefreshAvailability()
    {
        if (_towerPrefab == null || _priceText == null)
            return;
        int required = TowerDefenseData.RequiredStars(_towerPrefab.Kind);
        bool unlocked = SaveService.TotalStars() >= required;
        _priceText.text = unlocked ? _towerPrefab.DisplayName + "  $" + _towerPrefab.Cost : "LOCK " + required + "★";
        _towerIcon.color = unlocked ? Color.white : new Color(0.25f, 0.25f, 0.25f, 0.8f);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_towerPrefab == null || LevelManager.Instance == null || !LevelManager.Instance.CanBeginPlacement(_towerPrefab))
            return;
        GameObject newTowerObject = Instantiate(_towerPrefab.gameObject);
        newTowerObject.name = _towerPrefab.DisplayName;
        newTowerObject.SetActive(true);
        _currentSpawnedTower = newTowerObject.GetComponent<Tower>();
        _currentSpawnedTower.Configure(TowerDefenseData.GetTower(_kind));
        _currentSpawnedTower.ToggleOrderInLayer(true);
        _currentSpawnedTower.SetRangeVisible(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_currentSpawnedTower == null || Camera.main == null)
            return;
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = -Camera.main.transform.position.z;
        _currentSpawnedTower.transform.position = Camera.main.ScreenToWorldPoint(mousePosition);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (_currentSpawnedTower == null)
            return;

        if (_currentSpawnedTower.PlacePosition == null || !LevelManager.Instance.TryPurchaseTower(_currentSpawnedTower))
        {
            _currentSpawnedTower.ReleasePlacement();
            Destroy(_currentSpawnedTower.gameObject);
        }
        else
        {
            _currentSpawnedTower.LockPlacement();
            _currentSpawnedTower.ToggleOrderInLayer(false);
            LevelManager.Instance.RegisterSpawnedTower(_currentSpawnedTower);
        }
        if (_currentSpawnedTower != null)
            _currentSpawnedTower.SetRangeVisible(false);
        _currentSpawnedTower = null;
    }
}
