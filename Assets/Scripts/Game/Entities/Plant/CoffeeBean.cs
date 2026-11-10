using UnityEngine;

public class CoffeeBean : BasePlant
{
    private float upgradePercent = 10f;

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public void Effect()
    {
        BasePlant plant = GridManager.Instance.GetMainPlant(CellPosition);
        if (plant == null)
        {
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
            return;
        }
        if (plant.TryGetComponent(out BaseShroom shroom))
        {
            shroom.WakeUp();
        }
        AudioManager.Instance.sfxPool.PlaySFX("coffee");
        float random = Random.Range(0.0f, 100.0f);
        if (random < upgradePercent)
        {
            plant.GetComponent<VeterancySystem>().InstantUpgrade(1);
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 3;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            upgradePercent = 100f;
            return;
        }
        if (upgradeCount == 0)
        {
            upgradePercent = 10f;
        }
        else if (upgradeCount == 1)
        {
            upgradePercent = 50f;
        }
    }

}
