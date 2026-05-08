using UnityEngine;

public class Pumpkin : WallNut
{
    public BasePlant protectedPlant;
    protected float recoverDuration = 2f;
    protected float nextRecoverRemain = 0;
    protected int recoverPerTime = 25;

    protected override void UpdateIdle()
    {
        base.UpdateIdle();
        if (nextRecoverRemain > 0)
        {
            nextRecoverRemain -= Time.deltaTime;
            return;
        }
        nextRecoverRemain = recoverDuration;
        protectedPlant = GridManager.Instance.GetCellPlant(cellPosition);
        if (protectedPlant == null)
        {
            nextRecoverRemain = recoverDuration;
            return;
        }
        protectedPlant.Health += recoverPerTime;
    }

    public override void UpdateSortingLayer()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 3;
        transform.GetChild(1).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 1;
        transform.GetChild(2).GetComponent<SpriteRenderer>().sortingOrder = row * 9 + 9;
    }

    protected override void DeadEvent(GameObject attacker)
    {
        if (protectedPlant != null)
            protectedPlant.Health = protectedPlant.MaxHealth;
        GridManager.Instance.RemoveStackableGrid(cellPosition, GetType());
        base.DeadEvent(attacker);
    }
}
