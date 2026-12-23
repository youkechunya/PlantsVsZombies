using UnityEngine;

public class CoffeeBean : BasePlant
{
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
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 3;
    }


}
