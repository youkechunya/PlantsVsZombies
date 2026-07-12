using UnityEngine;

public class Pot : BaseGroundPlant
{
    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        GridManager.Instance.UpdateGridAfterRemove(this, cellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
