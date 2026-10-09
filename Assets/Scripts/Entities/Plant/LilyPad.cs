using UnityEngine;

public class LilyPad : BaseGroundPlant
{
    protected override void UpdateIdle()
    {
        if (Plant == null || !Elite || Plant.GetRank() == 3)
            return;

        Plant.Elite = Elite;
    }

    public override void RemoveFromBaseGroundPlant()
    {
        if (Plant == null)
            return;

        if (Plant.GetRank() != 3)
            Plant.Elite = false;
        base.RemoveFromBaseGroundPlant();
    }

    public override void InstantDead(GameObject attacker)
    {
        if (Plant == null)
        {
            base.InstantDead(attacker);
        }
        else
            Plant.InstantDead(attacker);
    }

    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
