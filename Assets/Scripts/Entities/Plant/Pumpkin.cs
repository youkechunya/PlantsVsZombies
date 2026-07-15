using UnityEngine;
using UnityEngine.Rendering;

public class Pumpkin : WallNut
{
    private SortingGroup sortingLayer;

    public BasePlant protectedPlant;
    protected float recoverDuration = 3f;
    protected float nextRecoverRemain = 0;
    protected int recoverPerTime = 15;

    protected override void Awake()
    {
        base.Awake();
        sortingLayer = GetComponent<SortingGroup>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        recoverDuration = 3f;
        recoverPerTime = 10;
        sortingLayer.enabled = false; 
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        sortingLayer.enabled = true;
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
        protectedPlant = GridManager.Instance.GetBoxMainPlant(cellPosition);
        if (protectedPlant == null)
        {
            nextRecoverRemain = recoverDuration;
            return;
        }
        protectedPlant.Health += recoverPerTime;
    }

    public override void InstantDead()
    {
        if (Elite && OnSavePosition())
            return;

        base.InstantDead();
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
            protectedPlant.Health = (int)protectedPlant.maxHealth.GetValue();
        base.DeadEvent(attacker);
        GridManager.Instance.UpdateGridAfterRemove(this, cellPosition);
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
        CellType currentCell = GridManager.Instance.GetCellType(cellPosition);
        // 判断是不是在水池上
        if (currentCell == CellType.PoolDay || currentCell == CellType.PoolNight
            || currentCell == CellType.RoofLeft || currentCell == CellType.RoofCenter)
        {
            return GridManager.Instance.HasGroundPlant(cellPosition);
        }
        return true;
    }
}
