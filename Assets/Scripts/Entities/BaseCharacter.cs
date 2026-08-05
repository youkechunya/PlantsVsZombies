using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;

public class BaseCharacter : MonoBehaviour
{
    [SerializeField] protected CharacterConfig characterConfig;

    public Action OnBewitched;
    public Action OnIronItemLost;

    public float originSize = 1f;

    public Attribute attack = new(20);
    public Attribute masterSpeed = new(1f);
    public Attribute maxHealth = new(300);
    public Attribute damageMultiplier = new(1f);

    public bool fragile;
    public bool radiance;
    public bool bewitched;
    private bool fear;
    public bool Fear
    {
        get {  return fear; }
        set
        {
            fear = value;
            FearEvent();
        }
    }
    protected virtual void FearEvent() { }
    
    /// <summary>
    /// 动画机
    /// </summary>
    protected Animator animator;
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
            controllable = false;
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

    public BuffManager buffManager;

    public bool slowable;
    public bool frozenable;

    [SerializeField] private GameObject iceTrap;
    [SerializeField] private Transform iceTrapPosition;

    [SerializeField] private GameObject butter;
    [SerializeField] protected bool butteringable = true;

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

    #region 视觉效果
    [Header("视觉效果")]
    [SerializeField] private float flashBrightness = 3f;
    [SerializeField] private float flashSpeed = 2f;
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
                attack.AddModifier(new AttributeModifier(1.5f, ModifierType.Mutiple, null));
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
            }
        }
    }

    protected virtual void FirepowerUpgrade() { }
    protected virtual void UnitSpeedUpgrade() { }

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
        buffManager = GetComponent<BuffManager>();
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
        ForceProtecting = false;
        fragile = false;
        radiance = false;
        Fear = false;

        flyable = false;
        projectileAttackable = true;
        IgnoreNextDamage = false;
        inPool = false;
        isGrab = false;
        bungi = false;

        // 重置速度
        masterSpeed.ResetValue();

        // 重置血量
        maxHealth.ResetValue();
        Health = (int)maxHealth.GetValue();
        OnHealthBarUpdate?.Invoke();

        // 重置伤害 
        attack.ResetValue();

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
    public virtual void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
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
        if (fragile)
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

        CancelFrozen();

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

    public void UpdateSpeed()
    {
        animator.speed = masterSpeed.GetValue();
        currentSpeed = animator.speed;
    }

    public void Frozen()
    {
        CancelFrozen();
        GameObject newIceTrap = ObjectPool.Instance.GetFromPool("Icetrap");
        newIceTrap.transform.position = iceTrapPosition.position;
        newIceTrap.GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder + 1;
        newIceTrap.transform.GetChild(0).GetComponent<SpriteRenderer>().sortingOrder = sortingGroup.sortingOrder - 1;
        iceTrap = newIceTrap;
    }

    public void MeltFrozen()
    {
        CancelFrozen();
        buffManager.AddBuff(BuffType.Cold, null);
    }

    public void CancelFrozen()
    {
        if (iceTrap != null)
        {
            // 产生冰破碎特效
            GameObject icePart = ParticlePool.Instance.GetFromPool("IcePart");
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
}
