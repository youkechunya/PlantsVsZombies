using UnityEngine;
using UnityEngine.Rendering;

public class WateringCanItem : MonoBehaviour
{
    private enum State { Watering, Repairing }

    [SerializeField] private BasePlant wateringPlant;
    [SerializeField] private BaseConstruction repairingConstruction;
    private SortingGroup sortingGroup;

    private readonly int wateringRecover = 1;
    private readonly int cashRequired = 1;
    private State state;

    public void Initialized(BasePlant plant)
    {
        state = State.Watering;
        wateringPlant = plant;
        wateringPlant.wateringCan = this;
        Vector3Int plantPosition = plant.cellPosition;
        Vector3 position = GridManager.grid.GetCellCenterWorld(plantPosition);
        transform.position = position + new Vector3(0.25f, 0.36f);
        if (sortingGroup == null)
            sortingGroup = GetComponent<SortingGroup>();
        sortingGroup.sortingOrder = plant.sortingGroup.sortingOrder + 1;
    }

    public void Initialized(BaseConstruction construction)
    {
        state = State.Repairing;
        repairingConstruction = construction;
        repairingConstruction.repairingItem = this;
        Vector3Int plantPosition = repairingConstruction.cellPosition;
        Vector3 position = GridManager.grid.GetCellCenterWorld(plantPosition);
        transform.position = position + new Vector3(0.25f, 0.36f);
        if (sortingGroup == null)
            sortingGroup = GetComponent<SortingGroup>();
        sortingGroup.sortingOrder = repairingConstruction.sortingGroup.sortingOrder + 1;
    }

    private void Update()
    {
        if (state == State.Watering)
        {
            if (wateringPlant == null || !wateringPlant.gameObject.activeInHierarchy
                || wateringPlant.Health >= wateringPlant.maxHealth.GetValue()
                || CashManager.Instance.cash < cashRequired)
            {
                wateringPlant.wateringCan = null;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
                return;
            }

            wateringPlant.Health += wateringRecover;
            CashManager.Instance.SubtractCash(1);
        }
        else
        {
            if (repairingConstruction == null || !repairingConstruction.gameObject.activeInHierarchy
                || repairingConstruction.Health >= repairingConstruction.maxHealth.GetValue()
                || CashManager.Instance.cash < cashRequired)
            {
                repairingConstruction.repairingItem = null;
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
                return;
            }

            repairingConstruction.Health += wateringRecover;
            CashManager.Instance.SubtractCash(1);
        }
    }

    public void Cancel()
    {
        if (state == State.Watering)
        {
            if (wateringPlant != null)
            {
                wateringPlant.wateringCan = null;
            }
        }
        else
        {
            if (repairingConstruction != null)
            {
                repairingConstruction.repairingItem = null;
            }
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
