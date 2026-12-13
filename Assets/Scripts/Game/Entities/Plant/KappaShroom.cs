using UnityEngine;

public class KappaShroom : PuffShroom
{
    protected float effectDuration = 3f;
    protected float currentTimer = 0f;

    protected MapCellType cellType;

    protected override bool AntiAirAndGround => true;

    protected override void ChangeCellEvent()
    {
        cellType = GridManager.Instance.GetMapCellType(CellPosition);
    }

    protected override void Update()
    {
        base.Update();

        if (!elite)
            return;

        if (cellType != MapCellType.Pool)
            return;

        if (currentTimer > 0f)
        {
            currentTimer -= Time.deltaTime;
            return;
        }

        currentTimer = effectDuration;
        BasePlant plant = GridManager.Instance.GetMainPlant(CellPosition);
        if (plant != null)
        {
            plant.buffManager.AddBuff(BuffType.Power, this);
        }
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }
}
