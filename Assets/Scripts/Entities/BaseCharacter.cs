using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class BaseCharacter : MonoBehaviour
{
    [SerializeField] protected CharacterConfig characterConfig;

    public Action OnBewitched;
    public Action OnIronItemLost;

    public float originSize = 1f;

    /// <summary>
    /// 动画机
    /// </summary>
    protected Animator animator;
    public Attribute masterSpeed = new(1f);
    /// <summary>
    /// 当前动画速度
    /// </summary>
    [SerializeField] protected float currentSpeed = 0;
    protected const float ANIMATOR_ORIGIN_SPEED = 1f;
    protected const float ANIMATOR_SLOWED_SPEED = 0.5f;
    protected const float ANIMATOR_POISONING_SPEED = 0.8f;

    public SortingGroup sortingGroup;

    [Header("生成时的偏移量")]
    public Vector3 spawnOffset;

    #region 生命
    public Action OnHealthBarUpdate;
    protected GameObject healthBar;

    public Attribute maxHealth = new(300);

    /// <summary>
    /// 剩余血量
    /// </summary>
    [SerializeField] protected int health;
    public int Health
    {
        get => health;
        set
        {
            health = value;
            health = (int)MathF.Min(health, maxHealth.GetValue());
            OnHealthChanged();
            OnHealthBarUpdate?.Invoke();
        }
    }

    /// <summary>
    /// 死亡标记
    /// </summary>
    [SerializeField] protected bool isDead;
    public bool IsDead
    {
        get { return isDead; }
        set
        {
            isDead = value;

            Frozen = false;
            Slowed = false;
            controllable = false;

            CancelFrozen();

            UpdateBuffStatus();
        }
    }

    [HideInInspector] public bool epicUnit;
    protected float getInvulnerateDuration = 30f;
    protected float nextInvulnerateTime = 30f;
    [SerializeField] private bool ignoreNextDamage;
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
    public Transform mainPoint;
    #endregion

    /// <summary>
    /// 防御力
    /// </summary>
    [SerializeField] protected float defence = 1;
    protected float defenceBeforeChange;

    protected Attribute damage = new(0);
    public int GetDamage()
    {
        return (int)damage.GetValue();
    }

    [SerializeField] protected float damageMultiplier = 1;
    public float GetDamageMultiplier()
    {
        return damageMultiplier;
    }

    #region 渲染器
    /// <summary>
    /// 亮度
    /// </summary>
    public float brightness = 1f;

    // PropertyBlock只在渲染时临时修改，不占用额外显存
    /// <summary>
    /// 材质属性块，每个物体都有一个独立的属性块，互不影响
    /// </summary>
    protected MaterialPropertyBlock propertyBlocks;
    /// <summary>
    /// 渲染器
    /// </summary>
    public List<SpriteRenderer> spriteList;
    protected static readonly int BrightnessID = Shader.PropertyToID("_Brightness");
    protected static readonly int ColorID = Shader.PropertyToID("_Color");
    #endregion

    /// <summary>
    /// 闪烁协程
    /// </summary>
    private Coroutine flashCoroutine;

    /// <summary>
    /// 是否可被控制
    /// </summary>
    public bool controllable = true;
    /// <summary>
    /// 获取debuff（传入参数：是否无视二类防具作用）
    /// </summary>
    public Action<bool> OnDebuffGetter;
    public Action<BaseCharacter> OnRadiationRemove;

    #region 减速相关
    [SerializeField] protected bool slowable = true;
    /// <summary>
    /// 减速协程
    /// </summary>
    private Coroutine slowedCoroutine;
    [SerializeField] private bool slowed;
    public bool Slowed
    {
        get { return slowed; }
        set
        {
            slowed = value;

            if (!slowed)
            {
                if (slowedCoroutine != null)
                {
                    StopCoroutine(slowedCoroutine);
                }
                UpdateBuffStatus();
            }
        }
    }

    public void TrySlowed(bool ignoreArmor = false)
    {
        if (!controllable)
            return;

        if (!slowable)
            return;

        if (!ignoreArmor)
            return;

        Slowed = true;
        HeatStrokeLayers = 0;
        SlowedEvent(10f);
    }

    public void SlowedEvent(float decelerationDuration)
    {
        if (slowedCoroutine != null)
            StopCoroutine(slowedCoroutine);
        if (!gameObject.activeInHierarchy)
            return;
        if (!(currentColor == slowedColor || currentColor == slowedAndPoisoningColor))
        {
            AudioManager.Instance.sfxPool.PlaySFX("frozen");
        }
        slowedCoroutine = StartCoroutine(SlowedIEnumerator(decelerationDuration));
    }

    /// <summary>
    /// 减速视觉效果协程
    /// </summary>
    /// <param name="decelerationDuration"></param>
    /// <returns></returns>
    private IEnumerator SlowedIEnumerator(float decelerationDuration)
    {
        float timer = 0f;
        UpdateBuffStatus();
        while (timer < decelerationDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        Slowed = false;
        UpdateBuffStatus();
    }
    #endregion

    #region 冰冻相关
    [SerializeField] protected bool frozenable = true;
    [SerializeField] private GameObject iceTrap;

    [SerializeField] private Transform iceTrapPosition;
    /// <summary>
    /// 冰冻协程
    /// </summary>
    private Coroutine frozenCoroutine;
    [SerializeField] private bool frozen;
    public bool Frozen
    {
        get { return frozen; }
        set
        {
            frozen = value;

            if (!frozen)
            {
                if (frozenCoroutine != null)
                {
                    StopCoroutine(frozenCoroutine);
                    CancelFrozen();
                }
                frozenCoroutine = null;
                TrySlowed(true);
                UpdateBuffStatus();
            }
        }
    }

    public void TryFrozen(bool ignoreArmor = false)
    {
        if (IsDead)
            return;

        if (!frozenable)
            return;

        if (!ignoreArmor)
            return;

        Frozen = true;
        HeatStrokeLayers = 0;
        FrozenEvent(5f);
    }

    private void FrozenEvent(float frozenDuration)
    {
        if (IsDead)
            return;

        if (!gameObject.activeInHierarchy)
            return;

        if (frozen)
        {
            if (iceTrap != null)
            {
                GameEvents.OnReturnToPool(iceTrap.name, iceTrap);
                iceTrap = null;
            }
            if (frozenCoroutine != null)
            {
                StopCoroutine(frozenCoroutine);
                frozenCoroutine = null;
            }
            frozenCoroutine = StartCoroutine(FrozenIEnumerator(frozenDuration));
            return;
        }

        CancelFrozen();
        if (!(currentColor == slowedColor || currentColor == slowedAndPoisoningColor))
        {
            AudioManager.Instance.sfxPool.PlaySFX("frozen");
        }
        frozenCoroutine = StartCoroutine(FrozenIEnumerator(frozenDuration));
    }

    private IEnumerator FrozenIEnumerator(float frozenDuration)
    {
        animator.speed = 0;
        currentSpeed = animator.speed;
        UpdateColor(slowedColor);

        if (iceTrapPosition != null)
        {
            GameObject newIceTrap = ObjectPool.Instance.GetFromPool("Icetrap");
            newIceTrap.transform.position = iceTrapPosition.position;
            newIceTrap.GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder;
            iceTrap = newIceTrap;
        }

        yield return new WaitForSeconds(frozenDuration);

        CancelFrozen();
        Frozen = false;
        TrySlowed(true);
    }

    public void CancelFrozen()
    {
        // 强制停止冰冻协程并清理特效
        if (frozenCoroutine != null)
        {
            StopCoroutine(frozenCoroutine);
            frozenCoroutine = null;
        }

        if (iceTrap != null)
        {
            // 产生冰破碎特效
            GameObject icePart = ParticlePool.Instance.GetFromPool("IcePart");
            if (icePart != null)
                icePart.transform.position = iceTrap.transform.position;

            GameEvents.OnReturnToPool(iceTrap.name, iceTrap);
            iceTrap = null;
        }
        UpdateBuffStatus();
    }

    public void CancelFrozenAndSlowed()
    {
        Frozen = false;
        Slowed = false;
    }
    #endregion

    #region 中毒相关
    [SerializeField] protected bool poisonable = true;
    /// <summary>
    /// 中毒协程
    /// </summary>
    private Coroutine poisoningCoroutine;
    private Coroutine poisoningLossHealthCoroutine;
    [SerializeField] private float poisoningRemain;
    /// <summary>
    /// 辐射
    /// </summary>
    public bool radiation;
    [SerializeField] private bool poisoning;
    public bool Poisoning
    {
        get => poisoning;
        set
        {
            poisoning = value;

            if (!poisoning)
            {
                if (poisoningCoroutine != null)
                {
                    StopCoroutine(poisoningLossHealthCoroutine);
                    StopCoroutine(poisoningCoroutine);
                }
                radiation = false;
                UpdateBuffStatus();
            }
        }
    }

    public void TryPoisoning(bool ignoreArmor = false)
    {
        if (!ignoreArmor)
            return;

        if (!poisonable)
            return;

        if (poisoning)
        {
            poisoningRemain = 5f;
            return;
        }

        Poisoning = true;

        PoisoningEvent(5f);
    }


    private void PoisoningEvent(float decelerationDuration)
    {
        if (poisoningCoroutine != null)
        {
            StopCoroutine(poisoningLossHealthCoroutine);
            StopCoroutine(poisoningCoroutine);
            radiation = false;
        }
        if (!gameObject.activeInHierarchy)
            return;
        poisoningCoroutine = StartCoroutine(PoisoningIEnumerator(decelerationDuration));
    }

    /// <summary>
    /// 中毒视觉效果协程
    /// </summary>
    /// <param name="decelerationDuration"></param>
    /// <returns></returns>
    private IEnumerator PoisoningIEnumerator(float decelerationDuration)
    {
        poisoningRemain = decelerationDuration;
        poisoningLossHealthCoroutine = StartCoroutine(PoisoningLossHealth());
        UpdateBuffStatus();
        while (poisoningRemain > 0f)
        {
            poisoningRemain -= Time.deltaTime;
            yield return null;
        }
        Poisoning = false;
        radiation = false;
        OnRadiationRemove?.Invoke(this);
        StopCoroutine(poisoningLossHealthCoroutine);
    }

    /// <summary>
    /// 中毒失血
    /// </summary>
    /// <returns></returns>
    private IEnumerator PoisoningLossHealth()
    {
        int lossHealthPerTime = (int)(maxHealth.GetValue() * 0.05f * (radiation ? 10 : 1));
        while (true)
        {
            TakeDamage(null, lossHealthPerTime, Vector2.zero, true);
            yield return new WaitForSeconds(1);
        }
    }
    #endregion

    #region 魅惑相关
    [SerializeField] private bool bewitched;
    public bool Bewitched
    {
        get { return bewitched; }
        set
        {
            bewitched = value;
            if (bewitched)
            {
                if (LayerMask.LayerToName(gameObject.layer) == Util.GetLayerMaskName(Util.ZOMBIE_LAYER))
                {
                    gameObject.layer = Util.GetFirstLayerIndex(Util.PLANT_LAYER);
                    tag = Util.PLANT_TAG;
                    enemyLayer = Util.ZOMBIE_LAYER;
                    transform.rotation = Quaternion.Euler(0, 180, 0);
                    controllable = false;
                    OnBewitched?.Invoke();
                }
                else
                {
                    gameObject.layer = Util.GetFirstLayerIndex(Util.ZOMBIE_LAYER);
                    tag = Util.ZOMBIE_TAG;
                    enemyLayer = Util.PLANT_LAYER;
                    transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                UpdateBuffStatus();
            }
        }
    }
    #endregion

    #region 恐惧相关
    /// <summary>
    /// 恐惧事件
    /// </summary>
    public Action OnFearEvent;
    /// <summary>
    /// 恐惧解除事件
    /// </summary>
    public Action OnFearReliefEvent;
    /// <summary>
    /// 恐惧协程
    /// </summary>
    private Coroutine fearCoroutine;
    public float fearDuration = 12.0f;
    [SerializeField] private bool fear;
    public bool Fear
    {
        get { return fear; }
        set
        {
            fear = value;

            if (!fear)
                return;
            if (fearCoroutine != null)
                return;
            if (!gameObject.activeInHierarchy)
                return;
            fearCoroutine = StartCoroutine(FearIEnumerator(fearDuration));
            UpdateBuffStatus();
        }
    }

    private IEnumerator FearIEnumerator(float decelerationDuration)
    {
        float timer = 0f;
        float beforeSpeed = masterSpeed.GetValue();
        masterSpeed.AddModifier(new AttributeModifier(-0.25f, ModifierType.Percent, null));
        OnFearEvent?.Invoke();
        UpdateBuffStatus();
        while (timer < decelerationDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        Fear = false;
        masterSpeed.AddModifier(new AttributeModifier(0.25f, ModifierType.Percent, null));
        OnFearReliefEvent?.Invoke();
        fearCoroutine = null;
        UpdateBuffStatus();
    }
    #endregion

    #region 脆弱相关
    private Coroutine fragileIEnumerator;
    [SerializeField] private bool fragile;
    public bool Fragile
    {
        get { return fragile; }
        set
        {
            fragile = value;

            if (fragileIEnumerator != null)
                StopCoroutine(fragileIEnumerator);
            if (!gameObject.activeInHierarchy)
                return;
            fragileIEnumerator = StartCoroutine(FragileIEnumerator(5f));
        }
    }

    private IEnumerator FragileIEnumerator(float weakDuration)
    {
        float timer = 0f;
        while (timer < weakDuration)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        Fragile = false;
    }
    #endregion

    #region 光辉相关
    [SerializeField] protected bool radiance;
    /// <summary>
    /// 光辉效果
    /// </summary>
    public bool Radiance
    {
        get { return radiance; }
        set
        {
            radiance = value;
            UpdateBuffStatus();
        }
    }
    #endregion

    #region 中暑相关
    private Coroutine heatStrokeCoroutine;
    private int heatStrokeLayers;
    public int HeatStrokeLayers
    {
        get { return heatStrokeLayers; }
        set
        {
            heatStrokeLayers = value;
            UpdateBuffStatus();
            if (heatStrokeCoroutine != null)
                StopCoroutine(heatStrokeCoroutine);
            if (heatStrokeLayers > 5)
                heatStrokeCoroutine = StartCoroutine(HeatStrokeEvent());
        }
    }

    private IEnumerator HeatStrokeEvent()
    {
        float duration;
        if (heatStrokeLayers > 5 && heatStrokeLayers <= 10)
        {
            duration = 0.25f;
        }
        else if (heatStrokeLayers > 10 && heatStrokeLayers <= 20)
        {
            duration = 0.1f;
        }
        else
        {
            duration = Time.deltaTime;
        }
        while (health > 0)
        {
            TakeDamage(null, 1, transform.position, true, true);
            yield return new WaitForSeconds(duration);
        }
    }
    #endregion

    #region 黄油相关
    private Coroutine butteringCoroutine;
    [SerializeField] private GameObject butter;
    [SerializeField] protected bool butteringable = true;
    private bool buttering;
    public bool Buttering
    {
        get { return buttering; }
        set
        {
            if (IsDead && value)
                return;

            if (!butteringable)
                return;

            if (butter == null)
                return;

            buttering = value;
            butter.SetActive(buttering);
            if (buttering)
            {
                animator.speed = 0;
            }
            else
            {
                UpdateBuffStatus();
            }
            if (butteringCoroutine != null)
                StopCoroutine(butteringCoroutine);
            butteringCoroutine = StartCoroutine(ButteringIEnumerator());
        }
    }

    private IEnumerator ButteringIEnumerator()
    {
        yield return new WaitForSeconds(4f);
        Buttering = false;
    }
    #endregion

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
        UpdateBuffStatus();
    }

    #region 视觉效果
    [Header("视觉效果")]
    [SerializeField] private float flashBrightness = 3f;
    [SerializeField] private float flashSpeed = 2f;
    [SerializeField] private Color currentColor;
    private Color slowedColor = new(0.27f, 0.35f, 1f, 1f);
    private Color poisoningColor = new(0f, 0.72f, 0f, 1f);
    private Color slowedAndPoisoningColor = new(0f, 1f, 0.87f, 1f);
    private Color bewitchedColor = new(1, 0.35f, 1, 1);
    private Color fearColor = new(0.5f, 0.5f, 0.5f, 1);
    private Color radianceColor = Color.yellow;
    private Color hotColor = new(1f, 0.5f, 0f, 1);
    #endregion

    #region 等级
    [HideInInspector] public int unitValue;
    protected VeterancySystem veterancySystem;
    /// <summary>
    /// 升级次数
    /// </summary>
    [HideInInspector] public int upgradeCount = 0;
    [SerializeField] protected bool elite;
    public bool Elite
    {
        get => elite;
        set
        {
            elite = value;
            if (elite)
            {
                controllable = false;
            }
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
    [SerializeField] private bool isInvincible = false;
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
    public bool getArmor;
    [SerializeField] private bool getFirepower;
    public bool GetFirepower
    {
        get => getFirepower;
        set
        {
            if (!getFirepower)
            {
                getFirepower = true;
                damage.AddModifier(new AttributeModifier(1.5f, ModifierType.Mutiple, null));
                damageMultiplier *= 1.5f;
                FirepowerUpgrade();
            }
        }
    }
    [SerializeField] private bool getSpeed;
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
                UpdateBuffStatus();
            }
        }
    }

    protected virtual void FirepowerUpgrade() { }
    protected virtual void UnitSpeedUpgrade() { }
    public virtual void UpdateBuffStatus()
    {
        if (animator == null) return;
        if (pause) return;
        if (ForceProtecting) return;
        if (frozen) return;
        if (buttering) return;

        if (bewitched)
        {
            UpdateColor(bewitchedColor);
        }
        else
        {
            if (poisoning && !slowed)
            {
                animator.speed = ANIMATOR_POISONING_SPEED * masterSpeed.GetValue();
                UpdateColor(poisoningColor);
            }
            else if (slowed && !poisoning)
            {
                animator.speed = ANIMATOR_SLOWED_SPEED * masterSpeed.GetValue();
                UpdateColor(slowedColor);
            }
            else if (slowed && poisoning)
            {
                animator.speed = ANIMATOR_SLOWED_SPEED * masterSpeed.GetValue();
                UpdateColor(slowedAndPoisoningColor);
            }
            else
            {
                animator.speed = ANIMATOR_ORIGIN_SPEED * masterSpeed.GetValue();
                UpdateColor(Color.white);
            }
        }
        if (radiance)
            UpdateColor(radianceColor);
        if (heatStrokeLayers > 5)
            UpdateColor(hotColor);
        if (fear)
            UpdateColor(fearColor);
        currentSpeed = animator.speed;
    }
    #endregion

    [Header("敌人阵营")]
    public LayerMask enemyLayer;

    /// <summary>
    /// 自上往下数
    /// </summary>
    public int row;

    [SerializeField] private bool pause;
    public bool Pause
    {
        get { return pause; }
        set
        {
            pause = value;

            if (pause)
            {
                animator.speed = 0;
                currentSpeed = animator.speed;

                var colliders = GetComponents<Collider2D>();
                foreach (var col in colliders)
                {
                    col.enabled = false;
                }
            }
            else
            {
                // 恢复碰撞器
                var colliders = GetComponents<Collider2D>();
                foreach (var col in colliders)
                {
                    col.enabled = true;
                }

                UpdateBuffStatus();
            }
            PauseEvent();
        }
    }

    protected virtual void PauseEvent() { }

    protected bool initial;

    /// <summary>
    /// 是否在水池中
    /// </summary>
    public bool inPool;
    /// <summary>
    /// 是否被水草抓住
    /// </summary>
    public bool isGrab;
    /// <summary>
    /// 是否为飞行物
    /// </summary>
    public bool flyable;
    /// <summary>
    /// 是否在潜水
    /// </summary>
    public bool diving;
    /// <summary>
    /// 是否可被子弹打中
    /// </summary>
    public bool projectileAttackable = true;
    /// <summary>
    /// 是否可被叶子保护伞弹走
    /// </summary>
    public bool bungi;
    /// <summary>
    /// 是否为大型实体（无法被大嘴花秒杀）
    /// </summary>
    public bool giant;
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
    public List<GameObject> charredPlants = new();

    /// <summary>
    /// 铁质防具
    /// </summary>
    public GameObject[] ironArmor;

    [SerializeField] protected float launchHeight = 9f;
    [SerializeField] protected float launchDuration = 1f;

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        sortingGroup = GetComponent<SortingGroup>();
        veterancySystem = GetComponent<VeterancySystem>();
        propertyBlocks = new MaterialPropertyBlock();
        healthBar = GetComponentInChildren<HealthBar>().gameObject;

        iceTrapPosition = transform.Find("IceTrapPosition");
        mainPoint = transform.Find("MainPoint");

        maxHealth.baseValue = characterConfig.maxHealth;
        epicUnit = characterConfig.epicUnit;
        unitValue = characterConfig.unitValue;
    }

    protected void OnEnable()
    {
        Initialized();
    }

    protected virtual void Update()
    {
        healthBar.SetActive(GlobalManager.Instance.showHealthBar);
        if (!elite)
            return;

        if (epicUnit) EpicGetInvulnerate();

        if (currentRecoverTime > 0f)
        {
            currentRecoverTime -= Time.deltaTime;
            return;
        }
        Health += eliteRecoverPerTime;
        currentRecoverTime = eliteRecoverDuration;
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

    protected virtual void OnDisable()
    {
        transform.localScale = originSize * Vector3.one;
        controllable = true;
        veterancySystem.enabled = false;
        if (veterancySystem.OnVeterancyUp != null)
        {
            veterancySystem.OnVeterancyUp -= VeterancyUp;
        }
        initial = false;
    }

    protected virtual void Initialized()
    {
        animator.Rebind();
        transform.localScale = originSize * Vector3.one;
        CacheRenderers();
        // 重置 buff 状态
        getArmor = false;
        getFirepower = false;
        getSpeed = false;
        ClearBuffIcon();

        Elite = false;
        isDead = false;
        slowed = false;
        frozen = false;
        poisoning = false;
        fragile = false;
        fear = false;
        bewitched = false;
        heatStrokeLayers = 0;
        Buttering = false;
        ForceProtecting = false;

        flyable = false;
        projectileAttackable = true;
        IgnoreNextDamage = false;
        inPool = false;
        isGrab = false;
        bungi = false;

        // 重置速度
        masterSpeed.ResetValue();
        UpdateBuffStatus();

        // 重置血量
        maxHealth.ResetValue();
        Health = (int)maxHealth.GetValue();
        OnHealthBarUpdate?.Invoke();

        // 重置伤害 
        damage.ResetValue();

        // 启用资历脚本
        veterancySystem.enabled = true;
        upgradeCount = 0;

        // 可被控制
        controllable = !Elite;

        // 恢复闪光
        UpdateLight(1);

        // 注册事件
        if (veterancySystem.OnVeterancyUp == null)
        {
            veterancySystem.OnVeterancyUp += VeterancyUp;
        }

        if (Util.HasParameter(animator, "Idle") && Util.GetParameterType(animator, "Idle") == AnimatorControllerParameterType.Trigger)
            animator.SetTrigger("Idle");

        initial = true;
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
    /// 缓存所有 SpriteRenderer 和对应的 PropertyBlock
    /// </summary>
    protected virtual void CacheRenderers()
    {
        spriteList.Clear();
        // 包含 inactive
        SpriteRenderer[] spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true)
        .Where(sr => sr.name != "pips_1")
        .ToArray();

        if (spriteRenderers.Length == 0)
        {
            Debug.LogWarning($"[{nameof(BaseCharacter)}] {gameObject.name} 上找不到任何 SpriteRender 组件");
            return;
        }

        foreach (var sprite in spriteRenderers)
        {
            spriteList.Add(sprite);
        }
    }

    /// <summary>
    /// 重置视觉状态（血量满、亮度正常、颜色默认）
    /// </summary>
    protected virtual void ResetVisuals()
    {
        brightness = 1f;
        UpdateLight(brightness);
    }

    /// <summary>
    /// 受到伤害（攻击者，伤害值，攻击点，是否忽视防具，是否为穿透伤害）
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="ignoreArmor"></param>
    /// <param name="penetrate"></param>
    public virtual void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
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

        OnHealthChanged(attacker);
        if (Health - DamageCalculate(damage) > 0)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            if (gameObject.activeInHierarchy)
                flashCoroutine = StartCoroutine(FlashIEnumerator());
        }
        //if (LayerMask.LayerToName(gameObject.layer) == LevelManager.Instance.playerFaction)
        //{
        //    AudioManager.Instance.adjutant.PlaySound("underattack");
        //}
    }

    protected virtual int DamageCalculate(int damage)
    {
        // 护甲计算
        if (getArmor)
            damage = (int)(damage / 1.5f);
        // 防御值计算
        damage = (int)(damage / defence);
        // 脆弱计算
        if (Fragile)
            damage *= 2;
        // 保底 1 点伤害
        damage = damage == 0 ? 1 : damage;
        return damage;
    }

    /// <summary>
    /// 死亡行为（父类为经验获取相关）
    /// </summary>
    protected virtual void Dead(GameObject attacker)
    {
        if (isDead)
            return;

        if (attacker == null)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound("unitlost");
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
                        plant.baseGroundPlant.veterancySystem.Experiment += (int)(unitValue * this.veterancySystem.Rank * 0.6f);
                        return;
                    }
                    else if (plant.baseGroundPlant is Pot && plant.baseGroundPlant.Elite)
                    {
                        veterancySystem.Experiment += (int)(unitValue * this.veterancySystem.Rank * 2f);
                        return;
                    }
                }
            }
            veterancySystem.Experiment += (int)(unitValue * this.veterancySystem.Rank);
        }
    }

    public virtual void InstantDead()
    {

    }

    public virtual void BounceOff()
    {
        bungi = false;
        transform.DOKill();
        StopAllCoroutines();
        transform.DOMoveY(launchHeight, launchDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => InstantDead());
    }

    /// <summary>
    /// 闪烁协程
    /// </summary>
    /// <returns></returns>
    protected IEnumerator FlashIEnumerator()
    {
        brightness = flashBrightness;
        while (brightness > 1)
        {
            UpdateLight(brightness);
            brightness -= Time.deltaTime * flashSpeed;
            yield return null;
        }
        brightness = 1f;
        UpdateLight(brightness);
    }

    /// <summary>
    /// 设置材质属性块
    /// </summary>
    /// <param name="setter"></param>
    private void SetPropertyBlock(Action<MaterialPropertyBlock> setter)
    {
        for (int i = 0; i < spriteList.Count; i++)
        {
            // 必须先获取 PropertyBlock
            spriteList[i].GetPropertyBlock(propertyBlocks);
            // 修改对应数值
            setter(propertyBlocks);
            // 再进行应用
            spriteList[i].SetPropertyBlock(propertyBlocks);
        }
    }

    /// <summary>
    /// 更新灯光
    /// </summary>
    /// <param name="brightness"></param>
    public void UpdateLight(float brightness)
    {
        SetPropertyBlock(block => block.SetFloat(BrightnessID, brightness));
    }

    /// <summary>
    /// 更新颜色
    /// </summary>
    /// <param name="color"></param>
    public void UpdateColor(Color color)
    {
        SetPropertyBlock(block => block.SetColor(ColorID, color));
        currentColor = color;
    }

    protected virtual void OnHealthChanged() { }
    protected virtual void OnHealthChanged(GameObject attacker) { }

    /// <summary>
    /// 资历升级
    /// </summary>
    private void VeterancyUp()
    {
        if (LayerMask.LayerToName(gameObject.layer) == "Plant")
        {
            AudioManager.Instance.adjutant.PlaySound("upgrade");
        }
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.UPGRADE);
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
        int beforeUpgradeHP = (int)maxHealth.GetValue();
        maxHealth.AddModifier(new AttributeModifier(0.25f, ModifierType.Percent, null));
        masterSpeed.AddModifier(new AttributeModifier(0.2f, ModifierType.Percent, null));
        int recoverHealth = (int)maxHealth.GetValue() - beforeUpgradeHP;
        Health += recoverHealth;
        UpdateBuffStatus();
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

    public void SetSortingLayer(string layerName)
    {
        foreach (var sprite in spriteList)
        {
            sprite.sortingLayerName = layerName;
        }
    }

    public int GetRank()
    {
        if (veterancySystem == null)
            veterancySystem = GetComponent<VeterancySystem>();
        return veterancySystem.Rank;
    }

    /// <summary>
    /// 图层顺序依次为底座植物，包围植物后层，植物，包围植物前层，僵尸后层（大部分僵尸），雪橇车后层，僵尸中层，雪橇车前层，僵尸前层
    /// </summary>
    public virtual void UpdateSortingLayer() { }

}
