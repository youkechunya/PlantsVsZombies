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

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
        if (pumpkin != null)
        {
            pumpkin.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
            return;
        }

        if (Plant == null)
            base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        else
            Plant.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
    }

    public override void InstantDead()
    {
        if (Plant == null)
        {
            base.InstantDead();
        }
        else
            Plant.InstantDead();
    }

    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(LilyPad));
    }
}
