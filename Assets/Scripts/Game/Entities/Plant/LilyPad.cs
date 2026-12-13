using System.Collections.Generic;
using UnityEngine;

public class LilyPad : BaseGroundPlant
{
    /// <summary>
    /// 防止 RemoveFromBaseGroundPlant 与 InstantDead 互相回调
    /// </summary>
    private bool removingFromBase;

    /// <summary>
    /// 防止 InstantDead 重复进入
    /// </summary>
    private bool dying;

    /// <summary>
    /// 延迟到本帧末尾再处理整格连锁，避免正在被移除的那株植物再进来一次
    /// </summary>
    private bool pendingDie;

    protected override void UpdateIdle()
    {
        if (Plant == null || !Elite || Plant.Elite || Plant.GetRank() == 3)
            return;

        Plant.Elite = true;
        Plant.movable = false;
    }

    public override void InstantDead(GameObject attacker)
    {
        if (dying)
            return;

        dying = true;
        try
        {
            KillCellPlants(attacker);
            base.InstantDead(attacker);
        }
        finally
        {
            dying = false;
        }
    }

    /// <summary>
    /// 清掉格子里其他植物。单株失败不影响后面的和睡莲自己
    /// </summary>
    private void KillCellPlants(GameObject attacker)
    {
        List<BasePlant> plants = GridManager.Instance.GetAllPlantAtGround(CellPosition);
        if (plants == null)
            return;

        foreach (var plant in plants)
        {
            if (plant == null || plant == this)
                continue;

            if (!plant.gameObject.activeInHierarchy)
                continue;

            if (plant.baseGroundPlant == this)
                plant.baseGroundPlant = null;

            try
            {
                plant.InstantDead(attacker);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[睡莲] 清除格子植物失败: {e.Message}");
            }
        }
    }

    protected override void DeadEvent(GameObject attacker)
    {
        // base.DeadEvent 里已经把对象丢回池了，这里不要再调一次 OnReturnToPool
        base.DeadEvent(attacker);
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
    }

    public override void RemoveFromBaseGroundPlant()
    {
        if (removingFromBase)
            return;

        removingFromBase = true;
        try
        {
            // 先断开 Plant 引用
            base.RemoveFromBaseGroundPlant();

            if (!elite)
                return;

            // 三叶草这类植物是自己把自己回池的，移除流程还在它身上，
            // 这时候立刻连锁会重入，改成下一帧再处理
            pendingDie = true;
        }
        finally
        {
            removingFromBase = false;
        }
    }

    private void LateUpdate()
    {
        if (!pendingDie)
            return;

        pendingDie = false;

        if (!gameObject.activeInHierarchy)
            return;

        RemoveFromField();
        InstantDead(gameObject);
    }
}
