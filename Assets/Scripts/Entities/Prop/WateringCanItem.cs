using UnityEngine;
using UnityEngine.Rendering;

public class WateringCanItem : MonoBehaviour
{
    [SerializeField] private BasePlant wateringPlant;
    private SortingGroup sortingGroup;

    private readonly int wateringRecover = 1;
    private readonly int sunRequired = 1;

    public void Initialized(BasePlant plant)
    {
        wateringPlant = plant;
        wateringPlant.wateringCan = this;
        Vector3Int plantPosition = plant.cellPosition;
        Vector3 position = GridManager.grid.GetCellCenterWorld(plantPosition);
        transform.position = position + new Vector3(0.25f, 0.36f);
        if (sortingGroup == null)
            sortingGroup = GetComponent<SortingGroup>();
        sortingGroup.sortingOrder = plant.sortingGroup.sortingOrder + 1;
    }

    private void Update()
    {
        if (wateringPlant == null || !wateringPlant.gameObject.activeInHierarchy
            || wateringPlant.Health >= wateringPlant.maxHealth.GetValue()
            || SunManager.Instance.Sun < sunRequired)
        {
            wateringPlant.wateringCan = null;
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }

        wateringPlant.Health += wateringRecover;
        SunManager.Instance.Sun -= sunRequired;
    }

    public void Cancel()
    {
        if (wateringPlant != null)
        {
            wateringPlant.wateringCan = null;
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
