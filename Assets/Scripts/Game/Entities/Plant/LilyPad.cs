using UnityEngine;

public class LilyPad : BaseGroundPlant
{
    protected override void UpdateIdle()
    {
        if (Plant == null || !Elite || Plant.Elite || Plant.GetRank() == 3)
            return;

        Plant.Elite = true;
        Plant.movable = false;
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

    public override void RemoveFromBaseGroundPlant()
    {
        base.RemoveFromBaseGroundPlant();

        if (!elite)
            return;

        RemoveFromField();

        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
