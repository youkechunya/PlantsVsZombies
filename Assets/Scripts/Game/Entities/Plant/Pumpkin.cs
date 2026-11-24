using UnityEngine;
using UnityEngine.Rendering;

public class Pumpkin : WallNut
{
    public BasePlant protectedPlant;
    protected float recoverDuration = 3f;
    protected float nextRecoverRemain = 0;
    protected int recoverPerTime = 15;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        recoverDuration = 3f;
        recoverPerTime = 10;
        sortingGroup.enabled = false; 
    }

    public override void ReturnToPool()
    {
        sortingGroup.enabled = true;
        base.ReturnToPool();
    }

    protected override void UpdateIdle()
    {
        base.UpdateIdle();
        if (nextRecoverRemain > 0)
        {
            nextRecoverRemain -= Time.deltaTime;
            return;
        }
        nextRecoverRemain = recoverDuration;
        protectedPlant = GridManager.Instance.GetMainPlant(CellPosition);
        if (protectedPlant == null)
        {
            nextRecoverRemain = recoverDuration;
            return;
        }
        protectedPlant.Health += recoverPerTime;
        GameObject heal = ObjectPool.Instance.GetFromPool("Heal");
        Vector3 ground = transform.position;
        ground.y -= 0.3f;
        heal.transform.position = ground;
        heal.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
    }

    public override void InstantDead(GameObject attacker)
    {
        if (Elite && OnSavePosition())
            return;

        base.InstantDead(attacker);
    }

    public override void UpdateSortingLayer()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = Row * Util.eachRowSortingOrder + 3;
        transform.GetChild(1).GetComponent<SpriteRenderer>().sortingOrder = Row * Util.eachRowSortingOrder + 1;
        transform.GetChild(2).GetComponent<SpriteRenderer>().sortingOrder = Row * Util.eachRowSortingOrder + 9;
    }

    protected override void DeadEvent(GameObject attacker)
    {
        if (protectedPlant != null)
            protectedPlant.Health = (int)protectedPlant.maxHealth.GetValue();
        base.DeadEvent(attacker);
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            recoverDuration = 1f;
            recoverPerTime = 30;
            return;
        }
        if (upgradeCount == 0)
        {
            recoverDuration = 3f;
            recoverPerTime = 15;
        }
        else if (upgradeCount == 1)
        {
            recoverDuration = 2f;
            recoverPerTime = 20;
        }
    }

    /// <summary>
    /// 当前格子是否安全
    /// </summary>
    /// <returns></returns>
    protected bool OnSavePosition()
    {
        CellType currentCell = GridManager.Instance.GetCellType(CellPosition);
        // 判断是不是在水池上
        if (currentCell == CellType.PoolDay || currentCell == CellType.PoolNight
            || currentCell == CellType.RoofLeft || currentCell == CellType.RoofCenter)
        {
            return GridManager.Instance.HasGroundPlant(CellPosition);
        }
        return true;
    }
}
