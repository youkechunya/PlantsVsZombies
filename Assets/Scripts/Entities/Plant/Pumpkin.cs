using UnityEngine;

public class Pumpkin : WallNut
{
    public BasePlant protectedPlant;

    public override void UpdateSortingLayer()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 3;
        transform.GetChild(1).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 1;
    }

    protected override void DeadEvent(GameObject attacker)
    {
        if (protectedPlant != null)
            protectedPlant.Health = protectedPlant.MaxHealth;
        base.DeadEvent(attacker);
    }
}
