using UnityEngine;

public class LilyPad : BasePlant
{
    public BasePlant plant;

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {
        if (plant == null || !Elite || plant.GetRank() == 3)
            return;

        plant.Elite = Elite;
    }

    public void RemoveFromLilyPad()
    {
        if (plant == null)
            return;

        if (plant.GetRank() != 3)
            plant.Elite = false;

        plant.lilyPad = null;
        plant = null;
    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
        if (pumpkin != null)
        {
            pumpkin.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
            return;
        }

        if (plant == null)
            base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        else
            plant.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
    }

    public override void InstantDead()
    {
        if (plant == null)
        {
            base.InstantDead();
        }
        else
            plant.InstantDead();
    }

    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        GridManager.Instance.UpdatePoolGrid(cellPosition, 0);
    }
}
