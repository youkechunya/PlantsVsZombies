using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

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

    public bool epicUnit;
    protected float getInvulnerateDuration = 30f;
    protected float nextInvulnerateTime = 30f;
    private bool ignoreNextDamage;
    public bool IgnoreNextDamage
    {
        get => ignoreNextDamage;
        set
        {
            ignoreNextDamage = value;
        }
    }

    protected float currentRecoverTime = 0;
    /// <summary>
    /// 精英自回血间隔
    /// </summary>
    protected float eliteRecoverDuration = 1;
    /// <summary>
    /// 精英自回血量
    /// </summary>
    protected int eliteRecoverPerTime = 1;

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
    public bool poisonable = true;

    private GameObject iceTrap;
    private Transform iceTrapPosition;

    [HideInInspector] public Transform centerPoint;
    private GameObject locked;

    [SerializeField] private GameObject butter;

    private Coroutine forceProtectingCoroutine;
    public bool ForceProtecting { get; private set; }

    public void ForceShield(float duration)
    {
        ForceProtecting = true;
        if (forceProtectingCoroutine != null)
            StopCoroutine(forceProtectingCoroutine);
        forceProtectingCoroutine = StartCoroutine(ForceProtectingIEnumerator(duration));
    }

    private IEnumerator ForceProtectingIEnumerator(float duration)
    {
        float timer = 0;
        float a;
        while (timer < duration)
        {
            a = Mathf.Abs(Mathf.Cos(timer)) / 2 + 0.5f;
            UpdateColor(new Color(0, a, 1, 1));
            timer += Time.deltaTime;
            yield return null;
        }
        ForceProtecting = false;
    }

    #region 等级
    protected VeterancySystem veterancySystem;
    /// <summary>
    /// 升级次数
    /// </summary>
    [HideInInspector] public int upgradeCount = 0;
    protected bool elite;
    public bool Elite
    {
        get => elite;
        set
        {
            elite = value;
            SpecialEffect();
        }
    }
    private int originRank = 1;
    public int OriginRank
    {
        get => originRank;
        set
        {
            originRank = value;
            if (veterancySystem == null)
                veterancySystem = GetComponent<VeterancySystem>();
            veterancySystem.OriginRank(originRank);
        }
    }
    private bool isInvincible = false;
    public bool IsInvincible
    {
        get => isInvincible;
        set
        {
            isInvincible = value;
        }
    }
    #endregion

    #region Buff
    [Header("Buff")]
    [HideInInspector] public bool getArmor;
    private bool getFirepower;
    public bool GetFirepower
    {
        get => getFirepower;
        set
        {
            if (!getFirepower)
            {
                getFirepower = true;
                attack.AddModifier(new AttributeModifier(1.5f, ModifierType.Mutiple, null));
                FirepowerUpgrade();
            }
        }
    }
    private bool getSpeed;
    public bool GetSpeed
    {
        get => getSpeed;
        set
        {
            if (!getSpeed)
            {
                getSpeed = true;
                masterSpeed.AddModifier(new AttributeModifier(0.4f, ModifierType.Percent, null));
                UnitSpeedUpgrade();
            }
        }
    }

    protected virtual void FirepowerUpgrade() { }
    protected virtual void UnitSpeedUpgrade() { }

    [HideInInspector] public bool fragile;
    [HideInInspector] public bool radiance;
    [HideInInspector] public bool bewitched;
    private bool fear;
    public bool Fear
    {
        get { return fear; }
        set
        {
            fear = value;
            FearEvent();
        }
    }
    protected virtual void FearEvent() { }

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

    public void BeLocked()
    {
        if (locked != null)
        {
            UpdateSortingLayer();
            locked.GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
            locked.SetActive(true);
        }
    }

    public void CancelLocked()
    {
        if (locked != null)
            locked.SetActive(false);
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

    public virtual void GetPowerBuff() { }

    public virtual void LostPowerBuff() { }

    #endregion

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

        veterancySystem = GetComponent<VeterancySystem>();
        if (veterancySystem == null)
            veterancySystem = gameObject.AddComponent<VeterancySystem>();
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
        epicUnit = characterConfig.epicUnit;
        cost = characterConfig.unitValue;

        // 计分板只计玩家方
        if (ScoreManager.Instance != null)
            if (Util.GetLayerMaskName(enemyLayer) != GameState.PlayerFaction.ToString())
                ScoreManager.Instance.AddNewType(GetType());

        if (centerPoint == null && mainPoint == null)
            return;
        GameObject locked = ObjectPool.Instance.GetFromPool("Locked");
        locked.transform.position = centerPoint == null ? mainPoint.position : centerPoint.position;
        locked.GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
        locked.transform.SetParent(transform);
        locked.SetActive(false);
        this.locked = locked;
    }

    protected virtual void Update()
    {
        if (Pause)
            return;
        float targetSpeed = masterSpeed.GetValue();

        if (!Mathf.Approximately(animator.speed, targetSpeed))
            animator.speed = targetSpeed;

        if (!elite)
            return;

        if (epicUnit) EpicGetInvulnerate();

        if (Health >= maxHealth.GetValue())
            return;

        if (currentRecoverTime > 0f)
        {
            currentRecoverTime -= Time.deltaTime;
            return;
        }
        Health += eliteRecoverPerTime;
        currentRecoverTime = eliteRecoverDuration;
        GameObject heal = ObjectPool.Instance.GetFromPool("Heal");
        Vector3 ground = transform.position;
        ground.y -= 0.3f;
        heal.transform.position = ground;
        heal.GetComponent<ParticleSystemRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
    }

    protected void EpicGetInvulnerate()
    {
        if (nextInvulnerateTime > 0)
        {
            nextInvulnerateTime -= Time.deltaTime;
            return;
        }
        if (IgnoreNextDamage)
            return;
        nextInvulnerateTime = getInvulnerateDuration;
        IgnoreNextDamage = true;
    }

    public override void ReturnToPool()
    {
        OnDeath = null;
        transform.localScale = originSize * Vector3.one;
        Controllable = true;
        veterancySystem.enabled = false;
        if (veterancySystem.OnVeterancyUp != null)
        {
            veterancySystem.OnVeterancyUp -= VeterancyUp;
        }
        initial = false;
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        // 重置 buff 状态
        getArmor = false;
        getFirepower = false;
        getSpeed = false;
        ClearBuffIcon();

        upgradeCount = 0;
        Elite = false;
        IsDead = false;
        Controllable = true;
        ForceProtecting = false;
        fragile = false;
        radiance = false;
        Fear = false;
        bewitched = false;

        flying = false;
        IgnoreNextDamage = false;
        inPool = false;
        isGrab = false;
        bungi = false;
        IsInvincible = false;

        Pause = false;

        // 重置速度
        masterSpeed.ResetValue();

        // 重置伤害 
        attack.ResetValue();

        // 重置防御
        defense.ResetValue();

        // 重置伤害修正
        damageMultiplier.ResetValue();

        // 启用资历脚本
        veterancySystem.enabled = true;
        upgradeCount = 0;

        // 注册事件
        if (veterancySystem.OnVeterancyUp == null)
        {
            veterancySystem.OnVeterancyUp += VeterancyUp;
        }

        if (Util.HasParameter(animator, "Idle") && Util.GetParameterType(animator, "Idle") == AnimatorControllerParameterType.Trigger)
            animator.SetTrigger("Idle");

    }

    private void ClearBuffIcon()
    {
        GameObject buffGetter = transform.Find("BuffGetter").gameObject;
        for (int i = 0; i < buffGetter.transform.childCount; i++)
        {
            Destroy(buffGetter.transform.GetChild(i).gameObject);
        }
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

        if (IsInvincible)
            return;

        if (ForceProtecting)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }
        base.TakeDamage(attacker, damage, hitPoint, damageType);
    }

    protected override int DamageCalculate(int damage)
    {
        return DamageFormula.Apply(damage, getArmor, defense.GetValue(), fragile);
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

        if (attacker == null)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == GameState.PlayerFaction.ToString())
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitLost);
        }
        else
        {
            if (GameState.PlayerFaction == GameFaction.Zombie || LevelManager.Instance.levelConfig.zombieCommanderAppear)
                Util.SpawnSunOrBrain(ObjectName.Brain, transform.position, cost / 4);
        }

        if (attacker.TryGetComponent<VeterancySystem>(out var veterancySystem))
        {
            if (attacker.TryGetComponent<BasePlant>(out var plant))
            {
                if (plant is CharredPlant)
                    return;
                if (plant.baseGroundPlant != null)
                {
                    if (plant.baseGroundPlant is LilyPad)
                    {
                        plant.baseGroundPlant.veterancySystem.Experiment += (int)(cost * this.veterancySystem.Rank * 0.6f);
                        return;
                    }
                    else if (plant.baseGroundPlant is Pot && plant.baseGroundPlant.Elite)
                    {
                        veterancySystem.Experiment += (int)(cost * this.veterancySystem.Rank * 2f);
                        return;
                    }
                }
            }
            veterancySystem.Experiment += (int)(cost * this.veterancySystem.Rank);
        }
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

    #region 升级资历相关
    /// <summary>
    /// 资历升级
    /// </summary>
    private void VeterancyUp()
    {
        if (LayerMask.LayerToName(gameObject.layer) == GameState.PlayerFaction.ToString())
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitPromoted);
        }
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.upgrade);
        StartCoroutine(VeterancyUpIEnumerator(brightness));
        VeterancyUpEvent();
    }

    /// <summary>
    /// 升级闪光
    /// </summary>
    /// <param name="brightness"></param>
    /// <returns></returns>
    private IEnumerator VeterancyUpIEnumerator(float brightness)
    {
        for (int i = 0; i < 12; i++)
        {
            UpdateLight(brightness);
            yield return new WaitForSeconds(0.05f);
            UpdateLight(1f);
            yield return new WaitForSeconds(0.05f);
        }
    }

    /// <summary>
    /// 资历提升后的强化
    /// </summary>
    public void VeterancyUpEvent()
    {
        masterSpeed.AddModifier(new AttributeModifier(0.2f, ModifierType.Percent, null));
        ProperityUpgrade();
        SpecialUpgrade();
    }

    /// <summary>
    /// 同类物种的通用升级模板（如豌豆射速，向日葵产光速，僵尸移速等）
    /// </summary>
    protected virtual void ProperityUpgrade() { }

    /// <summary>
    /// 升级的特殊变化
    /// </summary>
    protected virtual void SpecialUpgrade()
    {
        upgradeCount++;
        if (upgradeCount == 2) Elite = true;
        SpecialEffect();
    }

    /// <summary>
    /// 升级效果
    /// </summary>
    protected virtual void SpecialEffect() { }

    public int GetRank()
    {
        if (veterancySystem == null)
            veterancySystem = GetComponent<VeterancySystem>();
        return veterancySystem.Rank;
    }
    #endregion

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
