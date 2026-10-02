using System;
using UnityEngine;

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
    protected PlantState currentState;

    /// <summary>
    /// 脚下的底盘植物
    /// </summary>
    [HideInInspector] public BaseGroundPlant baseGroundPlant;

    public PlantType plantType;

    public BasePlantType requirePlantType;

    [HideInInspector] public bool movable;

    public WateringCanItem wateringCan;

    protected override void Initialized()
    {
        ChangeState(PlantState.Idle);
        movable = true;
        base.Initialized();
    }

    protected override void Awake()
    {
        base.Awake();

        minimapTip.GetComponent<SpriteRenderer>().color = Color.green;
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

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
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

        // 只要不是南瓜且受到非穿透伤害
        if (this is not Pumpkin && damageType != DamageType.Penetrate)
        {
            // 检测该格子是否有南瓜
            BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), cellPosition);
            if (pumpkin != null && pumpkin.Elite)
            {
                pumpkin.TakeDamage(attacker, damage, transform.position, damageType);
                return;
            }
        }

        base.TakeDamage(attacker, damage, hitPoint, damageType);

        Health -= DamageCalculate(damage);
        OnHealthBarUpdate?.Invoke();
        if (Health <= 0)
        {
            Dead(attacker);
            return;
        }
    }

    public override void InstantDead(GameObject caster)
    {
        if (ForceProtecting)
            return;

        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), cellPosition);
        if (this is not Pumpkin && pumpkin != null && pumpkin.veterancySystem.Rank > 1)
        {
            pumpkin.TakeDamage(null, 500, transform.position, DamageType.Physics);
            return;
        }

        if (isDead)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == LevelManager.Instance.playerFaction.ToString())
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitLost);
        }
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemovePlant(this, cellPosition);
        }

        // 停止当前所有协程
        StopAllCoroutines();
        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);

        if (seedData.objectType == PlantCategory.FrontAttack
            || seedData.objectType == PlantCategory.CenterAttack
            || seedData.objectType == PlantCategory.RearAttack)
        {
            LevelRecorder.Instance.LostAttackPlant(Row);
        }

        // 如果玩家是僵尸阵容
        if (LevelManager.Instance.levelConfig.zombieFaction)
        {
            LevelRecorder.Instance.plantSpawner.PlantDead(cellPosition);
        }

        DeadEvent(attacker);
        OnPlantDeadOnWheelBarrow?.Invoke();

        Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
        if (ladder != null)
        {
            ladder.RemoveLadder();
        }

        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        GridManager.Instance.UpdateGridAfterRemovePlant(this, cellPosition);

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

    }

    public override void UpdateSortingLayer()
    {
        if (plantType.HasFlag(PlantType.LilyPad))
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder;
        else if (plantType.HasFlag(PlantType.Pot))
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 1;
        else
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 2;
    }
}
