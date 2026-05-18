using System;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class BasePlant : BaseCharacter
{
    public Action OnPlantDeadOnWheelBarrow;

    /// <summary>
    /// 死亡事件
    /// </summary>
    public Action onDeadEvent;
    [Header("所占格子")]
    public Vector3Int cellPosition;
    /// <summary>
    /// 当前状态
    /// </summary>
    [SerializeField] protected PlantState currentState;
    /// <summary>
    /// 放置前的预览脚本
    /// </summary>
    public BeforePlace beforePlaceScript;

    /// <summary>
    /// 水上漂浮父物体
    /// </summary>
    public GameObject floatObj;

    public LilyPad lilyPad;

    /// <summary>
    /// 地刺标签
    /// </summary>
    public bool caltrop;

    public bool movable;

    protected override void Awake()
    {
        base.Awake();
        beforePlaceScript = GetComponent<BeforePlace>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        Elite = false;
        ChangeState(PlantState.Idle);
        movable = true;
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
        animator.SetBool("Action", currentState == PlantState.Action);
    }

    protected virtual void ChangeStateEvent() { }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (IsDead)
            return;

        if (IsInvincible)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }

        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor);
        if (getArmor)
            damage = (int)(damage / 1.5f);
        damage = (int)(damage / defence);
        if (Fragile)
            damage *= 2;
        damage = damage == 0 ? 1 : damage;

        Health -= damage;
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
        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
        if (pumpkin != null && pumpkin.Elite)
            return;

        if (isDead)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound("unitlost");
        }
        if (lilyPad != null)
        {
            lilyPad.RemoveFromLilyPad();
        }
        // 停止当前所有协程
        StopAllCoroutines();
        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
        onDeadEvent = null;

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            if (beforePlaceScript.isBase)
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, GetType());
            }
            if (beforePlaceScript.stackable)
            {
                GridManager.Instance.RemoveStackableGrid(cellPosition, GetType());
            }
            if (beforePlaceScript.lilyPad)
            {
                GridManager.Instance.UpdatePoolGrid(cellPosition, 0);
            }
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
        }
        if (beforePlaceScript == null)
        {
            Debug.Log("警告！预放置脚本丢失！！！");
            return;
        }

        if (beforePlaceScript.baseRequired)
        {
            LevelManager.Instance.RemoveOnlyOneUnit(GetType());
        }

        // 重新启用预放置脚本
        beforePlaceScript.enabled = true;
    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);
        if (beforePlaceScript.baseRequired)
        {
            LevelManager.Instance.RemoveOnlyOneUnit(GetType());
        }
        DeadEvent(attacker);
        OnPlantDeadOnWheelBarrow?.Invoke();
    }

    protected virtual void DeadEvent(GameObject attacker)
    {
        if (lilyPad != null)
        {
            lilyPad.RemoveFromLilyPad();
        }
        // 停止当前所有协程
        StopAllCoroutines();
        onDeadEvent?.Invoke();
        onDeadEvent = null;

        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && cellPosition != null)
        {
            if (beforePlaceScript.isBase)
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, GetType());
            }
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
        }
        if (beforePlaceScript == null)
        {
            Debug.Log("警告！预放置脚本丢失！！！");
            return;
        }

        // 重新启用预放置脚本
        beforePlaceScript.enabled = true;
    }

    public override void UpdateSortingLayer()
    {
        if (beforePlaceScript.lilyPad)
            GetComponent<SortingGroup>().sortingOrder = row * 9;
        else
            GetComponent<SortingGroup>().sortingOrder = row * 9 + 2;
    }
}
