using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class DamageableObject : MonoBehaviour, IReturnable
{
    public ArmorType armorType;

    [HideInInspector] public bool objectPoolInitialized;

    public float originSize = 1f;

    public Attribute maxHealth = new(300);

    public Action OnHealthBarUpdate;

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

    protected virtual void OnHealthChanged() { }
    protected virtual void OnHealthChanged(GameObject attacker) { }

    #region 渲染器
    /// <summary>
    /// 亮度
    /// </summary>
    [HideInInspector] public float brightness = 1f;

    /// <summary>
    /// 底色亮度。
    /// 选中高亮（如机枪选中后高亮所有双发）会把它调高，
    /// 鼠标移出、受伤闪烁结束时恢复到它，而不是写死 1。
    /// </summary>
    private float defaultLight = 1f;

    // PropertyBlock只在渲染时临时修改，不占用额外显存
    /// <summary>
    /// 材质属性块，每个物体都有一个独立的属性块，互不影响
    /// </summary>
    protected MaterialPropertyBlock propertyBlocks;
    /// <summary>
    /// 渲染器
    /// </summary>
    [HideInInspector] public List<SpriteRenderer> spriteList;
    protected static readonly int BrightnessID = Shader.PropertyToID("_Brightness");
    protected static readonly int ColorID = Shader.PropertyToID("_Color");

    protected readonly float flashBrightness = 3f;
    protected readonly float flashSpeed = 2f;

    /// <summary>
    /// 闪烁协程
    /// </summary>
    protected Coroutine flashCoroutine;

    /// <summary>
    /// 闪烁协程
    /// </summary>
    /// <returns></returns>
    protected IEnumerator FlashIEnumerator()
    {
        brightness = flashBrightness;
        while (brightness > defaultLight)
        {
            UpdateLight(brightness);
            brightness -= Time.deltaTime * flashSpeed;
            yield return null;
        }
        brightness = defaultLight;
        UpdateLight(brightness);
    }

    /// <summary>
    /// 设置底色亮度。
    /// 会在选中高亮等状态下被调高，鼠标移出后恢复到该值。
    /// </summary>
    public void SetDefaultLight(float value)
    {
        defaultLight = value;
        UpdateLight(value);
    }

    /// <summary>
    /// 恢复到底色亮度。
    /// 临时高亮（悬停、闪烁）结束时用它，而不是写死 1。
    /// </summary>
    public void RestoreLight()
    {
        UpdateLight(defaultLight);
    }

    /// <summary>
    /// 更新灯光
    /// </summary>
    /// <param name="brightness"></param>
    public void UpdateLight(float brightness)
    {
        for (int i = 0; i < spriteList.Count; i++)
        {
            // 必须先获取 PropertyBlock
            spriteList[i].GetPropertyBlock(propertyBlocks);
            // 修改对应数值
            propertyBlocks.SetFloat(BrightnessID, brightness);
            // 再进行应用
            spriteList[i].SetPropertyBlock(propertyBlocks);
        }
    }

    /// <summary>
    /// 更新颜色
    /// </summary>
    /// <param name="color"></param>
    public void UpdateColor(Color color)
    {
        for (int i = 0; i < spriteList.Count; i++)
            spriteList[i].color = color;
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

    #endregion

    /// <summary>
    /// 动画机
    /// </summary>
    protected Animator animator;

    [HideInInspector] public SortingGroup sortingGroup;

    /// <summary>
    /// 自上往下数
    /// </summary>
    [SerializeField] protected int row;
    public int Row
    {
        get { return row; }
        set
        {
            row = value;
            belongMap = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig);
            ChangeRowEvent();
        }
    }
    protected int belongMap;
    public int BelongMap
    {
        get { return belongMap; }
        set
        {
            belongMap = value;
        }
    }
    protected virtual void ChangeRowEvent() { }

    protected bool initial;

    [HideInInspector] public int cost;

    /// <summary>
    /// 唯一性
    /// </summary>
    public bool onlyOne;

    protected bool cursorFocus;

    /// <summary>
    /// 指针是不是正指着自己
    /// </summary>
    protected bool PointerOnSelf
    {
        get
        {
            if (cursorFocus)
                return true;

            return PointerInput.Pressed && PointerInput.IsPointerOver(transform);
        }
    }

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        sortingGroup = GetComponent<SortingGroup>();
        propertyBlocks = new MaterialPropertyBlock();
    }

    protected void OnEnable()
    {
        Initialized();
    }

    protected void Initialized()
    {
        animator.Rebind();
        transform.localScale = originSize * Vector3.one;
        CacheRenderers();

        // 重置血量
        maxHealth.ResetValue();
        Health = (int)maxHealth.GetValue();
        OnHealthBarUpdate?.Invoke();

        // 恢复底色亮度（同时重置残留的高亮状态）
        SetDefaultLight(1);

        ExtraInitialized();

        initial = true;
    }

    protected virtual void ExtraInitialized() { }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Util.cursorTag))
            cursorFocus = true;
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Util.cursorTag))
        {
            cursorFocus = false;
            RestoreLight();
        }
    }

    /// <summary>
    /// 图层顺序依次为底座植物，包围植物后层，植物，包围植物前层，僵尸后层（大部分僵尸），雪橇车后层，僵尸中层，雪橇车前层，僵尸前层
    /// </summary>
    public virtual void UpdateSortingLayer() { }


    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="damageType"></param>
    public virtual void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (!initial)
            return;

        OnHealthChanged(attacker);
        int lostHealth = health > DamageCalculate(damage) ? DamageCalculate(damage) : health;
        if (health - DamageCalculate(damage) > 0)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            if (gameObject.activeInHierarchy)
                flashCoroutine = StartCoroutine(FlashIEnumerator());
        }
        if (ScoreManager.Instance != null)
            if (attacker != null)
                if (attacker.TryGetComponent(out BaseCharacter character))
                    ScoreManager.Instance.AddScore(character.GetType(), lostHealth);
    }

    protected virtual int DamageCalculate(int damage)
    {
        // 保底 1 点伤害
        damage = damage == 0 ? 1 : damage;
        return damage;
    }

    /// <summary>
    /// 默认死亡方法，基本都要完全重写
    /// </summary>
    /// <param name="attacker"></param>
    protected virtual void Dead(GameObject attacker)
    {
        if (attacker == null)
            return;

        animator.speed = 1;
        if (attacker.TryGetComponent<VeterancySystem>(out var veterancySystem))
        {
            veterancySystem.Experiment += (int)(cost);
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public virtual void ReturnToPool()
    {
        objectPoolInitialized = true;
        animator.Rebind();
    }

    public void SetInsideMask()
    {
        foreach (var item in spriteList)
        {
            item.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }
    }

    public void SetNoneMask()
    {
        foreach (var item in spriteList)
        {
            item.maskInteraction = SpriteMaskInteraction.None;
        }
    }
}
