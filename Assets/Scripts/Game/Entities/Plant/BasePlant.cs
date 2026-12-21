using System;
using UnityEngine;

public abstract class BasePlant : BaseCharacter
{
    public Action OnPlantDeadOnWheelBarrow;
    public Action<GameObject> LastPlantDieEvent;

    [Header("卡片信息")]
    public SeedData seedData;

    private Vector3Int cellPosition;
    public Vector3Int CellPosition
    {
        get { return cellPosition; }
        set
        {
            cellPosition = value;
            ChangeCellEvent();
        }
    }
    protected virtual void ChangeCellEvent() { }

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

    [HideInInspector] public WateringCanItem wateringCan;

    protected bool rain;
    protected float rainingRecoverDuration = 10f;
    protected int rainingRecover = 50;
    protected float rainingTimer = 5f;

    /// <summary>
    /// 导出植物特有状态（存档用）
    /// </summary>
    public virtual string SaveState()
    {
        if (TryGetComponent(out BaseShroom shroom))
            return shroom.IsSleeping ? "sleep" : "awake";

        return string.Empty;
    }

    /// <summary>
    /// 读档恢复植物特有状态
    /// </summary>
    public virtual void LoadState(string state)
    {
        if (string.IsNullOrEmpty(state))
            return;

        if (TryGetComponent(out BaseShroom shroom))
            shroom.RestoreSleep(state == "sleep");
    }

    public override bool IsAtLimit() => GameState.IsPlantAtLimit(plantType);

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        ChangeState(PlantState.Idle);
        movable = true;
        rain = LevelManager.Instance.levelConfig.raining;
    }

    protected override void Update()
    {
        base.Update();
        if (rain)
            RainingEvent();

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

    protected void RainingEvent()
    {
        if (health >= maxHealth.GetValue())
            return;
        if (rainingTimer > 0f)
        {
            rainingTimer -= Time.deltaTime;
            return;
        }
        rainingTimer = rainingRecoverDuration;
        Health += rainingRecover;
        GameObject heal = ObjectPool.Instance.GetFromPool("Heal");
        Vector3 ground = transform.position;
        ground.y -= 0.3f;
        heal.transform.position = ground;
        heal.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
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
            BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), CellPosition);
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

        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), CellPosition);
        if (this is not Pumpkin && pumpkin != null && pumpkin.veterancySystem.Rank > 1)
        {
            pumpkin.TakeDamage(null, 500, transform.position, DamageType.Physics);
            return;
        }

        if (isDead)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == GameState.PlayerFaction.ToString())
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitLost);
        }
        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && CellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        }

        RemoveFromField();

        // 停止当前所有协程
        StopAllCoroutines();
        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);

        if (PlantRules.frontAttackablePlant.Contains(plantType)
            || PlantRules.rearAttackablePlant.Contains(plantType))
        {
            LevelRecorder.Instance.LostAttackPlant(Row);
        }

        // 如果玩家是僵尸阵容
        if (GameState.PlayerFaction == GameFaction.Zombie)
        {
            RemoveFromField();
        }

        DeadEvent(attacker);
        OnPlantDeadOnWheelBarrow?.Invoke();

        Ladder ladder = GridManager.Instance.GetLadder(CellPosition);
        if (ladder != null)
        {
            ladder.RemoveLadder();
        }

        if (baseGroundPlant != null)
        {
            baseGroundPlant.RemoveFromBaseGroundPlant();
        }
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);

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
        if (plantType == PlantType.LilyPad)
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder;
        else if (plantType == PlantType.Pot)
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 1;
        else
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 2;
    }

    public void RemoveFromField()
    {
        if (LevelManager.Instance != null && GameState.PlayerFaction == GameFaction.Zombie &&
            LevelRecorder.Instance != null && LevelRecorder.Instance.plantCommander != null)
        {
            LevelRecorder.Instance.plantCommander.PlantDead(CellPosition);
            LevelRecorder.Instance.plantCommander.plantList.Remove(gameObject.GetInstanceID());
            LevelRecorder.Instance.plantCommander.SetPlantRemainText();
            LastPlantDieEvent?.Invoke(gameObject);
        }

    }
}
