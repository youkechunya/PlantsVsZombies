using System;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class BasePlant : BaseCharacter
{
    public Action OnPlantDeadOnWheelBarrow;

    [Header("卡片信息")]
    public SeedData seedData;

    [Header("所占格子")]
    public Vector3Int cellPosition;
    /// <summary>
    /// 当前状态
    /// </summary>
    [SerializeField] protected PlantState currentState;

    /// <summary>
    /// 水上漂浮父物体
    /// </summary>
    public GameObject floatObj;
    /// <summary>
    /// 脚下的底盘植物
    /// </summary>
    public BaseGroundPlant baseGroundPlant;

    public PlantType plantType;

    public bool movable;

    public bool bePlaceLadder;

    protected override void OnEnable()
    {
        base.OnEnable();
        Elite = false;
        ChangeState(PlantState.Idle);
        movable = true;
        bePlaceLadder = false;
    }

    protected override void Update()
    {
        base.Update();
        if (Pause)
            return;

        switch (currentState)
        {
            case PlantState.Idle:
                UpdateIdle();
                break;
            case PlantState.Action:
                UpdateAction();
                break;
        }
    }

    /// <summary>
    /// 闲置行为（一般用于检测僵尸是否存在）
    /// </summary>
    protected abstract void UpdateIdle();

    /// <summary>
    /// 基本行为（例如向日葵的产阳光，豌豆的攻击等）
    /// </summary>
    protected abstract void UpdateAction();

    /// <summary>
    /// 修改状态
    /// </summary>
    /// <param name="state"></param>
    public void ChangeState(PlantState state)
    {
        currentState = state;
        ChangeStateEvent();
        if (Util.HasParameter(animator, "Action"))
            animator.SetBool("Action", currentState == PlantState.Action);
    }

    protected virtual void ChangeStateEvent() { }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (IsDead)
            return;

        if (IsInvincible)
            return;

        if (ForceProtecting)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }

        if (this is not Pumpkin && !penetrate)
        {
            BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
            if (pumpkin != null && pumpkin.Elite)
            {
                pumpkin.TakeDamage(null, damage, transform.position);
                return;
            }
        }

        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor);
        
        Health -= DamageCalculate(damage);
        OnHealthBarUpdate?.Invoke();
        if (Health <= 0)
        {
            IsDead = true;
            Dead(attacker);
            return;
        }
    }

    public override void InstantDead()
    {
        if (ForceProtecting)
            return;

        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
        if (this is not Pumpkin && pumpkin != null && pumpkin.veterancySystem.Rank > 1)
        {
            pumpkin.TakeDamage(null, 500, transform.position);
            return;
        }

        if (isDead)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound("unitlost");
        }
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 停止当前所有协程
        StopAllCoroutines();
        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            if (plantType.HasFlag(PlantType.IsBase))
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, GetType());
            }
            if (plantType.HasFlag(PlantType.Stackable))
            {
                GridManager.Instance.RemoveStackableGrid(cellPosition, GetType());
            }
            if (plantType.HasFlag(PlantType.LilyPad))
            {
                GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(LilyPad));
            }
            if (plantType.HasFlag(PlantType.Pot))
            {
                GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(Pot));
            }
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
        }
        if (plantType.HasFlag(PlantType.BaseRequired))
        {
            LevelManager.Instance.RemoveOnlyOneUnit(GetType());
        }

        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);

    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);
        if (plantType.HasFlag(PlantType.BaseRequired))
        {
            LevelManager.Instance.RemoveOnlyOneUnit(GetType());
        }
        DeadEvent(attacker);
        OnPlantDeadOnWheelBarrow?.Invoke();

        Collider2D[] ladders = Physics2D.OverlapCircleAll(transform.position, 0.1f, Util.LADDER_LAYER);
        foreach (Collider2D col in ladders)
        {
            if (col == null || col.gameObject == null)
                continue;

            if (!col.TryGetComponent<Ladder>(out var ladder))
                continue;

            if (ladder.active && ladder.affectedGround != null)
            {
                ladder.RemoveLadder();
            }
            else
            {
                if (!ladder.active)
                {
                    Destroy(col.gameObject);
                }
            }
        }

        // 对精英坚果的特殊判断
        bool isEliteWallNut = (this is WallNut wallNut && wallNut.Elite && this is not TallNut && this is not Pumpkin);

        if (!isEliteWallNut)
        {
            AudioManager.Instance.sfxPool.PlaySFX("gulp");
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    protected virtual void DeadEvent(GameObject attacker)
    {
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 停止当前所有协程
        StopAllCoroutines();

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            if (plantType.HasFlag(PlantType.IsBase))
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, GetType());
            }
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
        }
    }

    public override void UpdateSortingLayer()
    {
        if (plantType.HasFlag(PlantType.LilyPad))
            GetComponent<SortingGroup>().sortingOrder = row * 9;
        else if (plantType.HasFlag(PlantType.Pot))
            GetComponent<SortingGroup>().sortingOrder = row * 9 + 1;
        else
            GetComponent<SortingGroup>().sortingOrder = row * 9 + 2;
    }
}
