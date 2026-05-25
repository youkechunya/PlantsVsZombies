using UnityEngine;

public class Pot : BaseGroundPlant
{
    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(Pot));
    }
}
