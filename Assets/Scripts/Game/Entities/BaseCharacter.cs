using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseCharacter : DamageableObject
{
    public CharacterConfig characterConfig;

    public Action OnBewitched;
    public Action OnIronItemLost;
    public Action OnDeath;

    public Attribute attack = new(20);
    public Attribute masterSpeed = new(1f);
    public float currentSpeed;
    public Attribute damageMultiplier = new(1f);
    /// <summary>
    /// 防御力
    /// </summary>
    public Attribute defense = new(1);

    [Header("生成时的偏移量")]
    public Vector3 spawnOffset;

    /// <summary>
    /// 死亡标记
    /// </summary>
    protected bool isDead;
    public bool IsDead
    {
        get { return isDead; }
        set
        {
            isDead = value;
            if (value)
                Controllable = false;
        }
    }

    /// <summary>
    /// 本体位置
    /// </summary>
    [HideInInspector] public Transform mainPoint;

    private bool controller = true;
    /// <summary>
    /// 是否可被控制
    /// </summary>
    public bool Controllable
    {
        get => controller;
        set
        {
            controller = value;
        }
    }

    [HideInInspector] public BuffManager buffManager;

    public bool slowable = true;
    public bool frozenable = true;
    public bool butteringable = true;
    public bool bewitchedable = true;

    private GameObject iceTrap;
    private Transform iceTrapPosition;

    [HideInInspector] public Transform centerPoint;

    [SerializeField] private GameObject butter;

    [HideInInspector] public bool bewitched;
    public void Frozen()
    {
        CancelFrozen();
        GameObject newIceTrap = ObjectPool.Instance.GetFromPool("Icetrap");
        if (iceTrapPosition == null)
            return;
        newIceTrap.transform.position = iceTrapPosition.position;
        newIceTrap.GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
        newIceTrap.transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder - 1;
        iceTrap = newIceTrap;
    }

    public void MeltFrozen(BaseCharacter caster)
    {
        CancelFrozen();

        if (caster != null)
            buffManager.AddBuff(BuffType.Cold, caster);
    }

    public void CancelFrozen()
    {
        if (iceTrap != null)
        {
            // 产生冰破碎特效
            GameObject icePart = ObjectPool.Instance.GetFromPool("IcePart");
            if (icePart != null)
                icePart.transform.position = iceTrap.transform.position;

            GameEvents.OnReturnToPool(iceTrap.name, iceTrap);
            iceTrap = null;
            buffManager.RemoveBuff(BuffType.Frozen);
        }
        buffManager.RemoveBuff(BuffType.Cold);
    }

    public void Betrayal()
    {
        bewitched = true;
        if (LayerMask.LayerToName(gameObject.layer) == Util.GetLayerMaskName(Util.zombieLayer))
        {
            gameObject.layer = Util.GetFirstLayerIndex(Util.plantLayer);
            tag = Util.plantTag;
            enemyLayer = Util.zombieLayer;
            transform.rotation = Quaternion.Euler(0, 180, 0);
            OnBewitched?.Invoke();
        }
        else
        {
            gameObject.layer = Util.GetFirstLayerIndex(Util.zombieLayer);
            tag = Util.zombieTag;
            enemyLayer = Util.plantLayer;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (this is DolphinriderZombie)
        {
            transform.position += new Vector3(-3.5f, 0);
        }
    }

    public void BeButtering()
    {
        if (IsDead)
            return;

        if (!butteringable)
            return;

        if (butter == null)
            return;

        butter.SetActive(true);
    }

    public void RemoveButter()
    {
        if (butter == null)
            return;

        butter.SetActive(false);
    }

    [Header("敌人阵营")]
    public LayerMask enemyLayer;

    private bool pause;
    public bool Pause
    {
        get { return pause; }
        set
        {
            pause = value;

            if (pause)
            {
                animator.speed = 0;

                var colliders = GetComponents<Collider2D>();
                foreach (var col in colliders)
                {
                    col.enabled = false;
                }
            }
            else
            {
                // 已经死了就别再打开碰撞体了，尸体不该被索敌
                if (!IsDead)
                {
                    // 恢复碰撞器
                    var colliders = GetComponents<Collider2D>();
                    foreach (var col in colliders)
                    {
                        col.enabled = true;
                    }
                }

                // 恢复动画速度。
                // 原来这里只恢复了碰撞体，速度会永远停在 0，
                // 僵尸死亡后播不了死亡动画，尸体就回不了池。
                animator.speed = masterSpeed.GetValue();
            }
            PauseEvent();
        }
    }

    protected virtual void PauseEvent() { }

    /// <summary>
    /// 是否在水池中
    /// </summary>
    [HideInInspector] public bool inPool;
    /// <summary>
    /// 是否被水草抓住
    /// </summary>
    [HideInInspector] public bool isGrab;
    /// <summary>
    /// 是否为飞行物
    /// </summary>
    [HideInInspector] public bool flying;
    /// <summary>
    /// 是否在潜水
    /// </summary>
    [HideInInspector] public bool diving;
    /// <summary>
    /// 是否可被叶子保护伞弹走
    /// </summary>
    [HideInInspector] public bool bungi;
    /// <summary>
    /// 是否为大型实体（无法被大嘴花秒杀）
    /// </summary>
    public bool giant;
    /// <summary>
    /// 无法被大嘴花秒杀
    /// </summary>
    public bool cannotBeEat;
    /// <summary>
    /// 是否为高墙类（无法被跳跃跳过）
    /// </summary>
    public bool tallWall;
    /// <summary>
    /// 常规基础单位（可被精英预备队影响）
    /// </summary>
    public bool regularUnit;

    /// <summary>
    /// 当前是否受到灰烬伤害（每个灰烬只结算一次）
    /// </summary>
    [HideInInspector] public List<GameObject> charredPlants = new();

    /// <summary>
    /// 铁质防具
    /// </summary>
    public GameObject[] ironArmor;

    protected float launchHeight = 9f;
    protected float launchDuration = 1f;

    public virtual bool IsAtLimit() => false;

    protected virtual void SurvivalPause()
    {
        Pause = true;
    }
    private void SurvivalUnPause()
    {
        Pause = false;
    }


    protected override void Awake()
    {
        GameEvents.OnReselectCard += SurvivalPause;
        GameEvents.OnRestartGame += SurvivalUnPause;

        base.Awake();

        buffManager = GetComponent<BuffManager>();
        if (buffManager == null)
        {
            buffManager = gameObject.AddComponent<BuffManager>();
            buffManager.colorConfig = GlobalManager.Instance.buffColorConfig;
        }

        iceTrapPosition = transform.Find("IceTrapPosition");
        mainPoint = transform.Find("MainPoint");
        centerPoint = transform.Find("CenterPoint");

        maxHealth.baseValue = characterConfig.maxHealth;
        cost = characterConfig.unitValue;
    }

    protected virtual void Update()
    {
        if (Pause)
            return;
        float targetSpeed = masterSpeed.GetValue();

        if (!Mathf.Approximately(animator.speed, targetSpeed))
            animator.speed = targetSpeed;
    }

    public override void ReturnToPool()
    {
        OnDeath = null;
        transform.localScale = originSize * Vector3.one;
        Controllable = true;
        initial = false;
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();

        IsDead = false;
        Controllable = true;
        bewitched = false;

        flying = false;
        inPool = false;
        isGrab = false;
        bungi = false;

        Pause = false;

        // 重置速度
        masterSpeed.ResetValue();

        // 重置伤害 
        attack.ResetValue();

        // 重置防御
        defense.ResetValue();

        // 重置伤害修正
        damageMultiplier.ResetValue();

        if (Util.HasParameter(animator, "Idle") && Util.GetParameterType(animator, "Idle") == AnimatorControllerParameterType.Trigger)
            animator.SetTrigger("Idle");

    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="damageType"></param>
    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (!initial)
            return;

        base.TakeDamage(attacker, damage, hitPoint, damageType);
    }

    protected override int DamageCalculate(int damage)
    {
        if (CompareTag("AbsoluteImmunity"))
            return 0;
        return DamageFormula.Apply(damage, defense.GetValue());
    }

    /// <summary>
    /// 死亡行为（父类为经验获取相关）
    /// 重写父类方法
    /// </summary>
    protected override void Dead(GameObject attacker)
    {
        if (isDead)
            return;

        IsDead = true;

        OnDeath?.Invoke();

        buffManager.RemoveAllBuff();
    }

    public virtual void InstantDead(GameObject caster) { }

    /// <summary>
    /// 被弹飞
    /// </summary>
    /// <param name="caster"></param>
    public virtual void BounceOff(GameObject caster)
    {
        bungi = false;
        transform.DOKill();
        StopAllCoroutines();
        transform.DOMoveY(launchHeight, launchDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => InstantDead(caster))
            .SetLink(gameObject);
    }

    public void UpdateSpeed()
    {
        animator.speed = masterSpeed.GetValue();
        currentSpeed = animator.speed;
    }

    protected virtual void OnDestroy()
    {
        GameEvents.OnReselectCard -= SurvivalPause;
        GameEvents.OnRestartGame -= SurvivalUnPause;
    }
}
