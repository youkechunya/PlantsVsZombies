using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotatoMine : BasePlant, IAttackableCharacter
{
    bool ready;

    // 获取灯的图片组件
    [SerializeField] private SpriteRenderer lightSpriteRender;
    // 闪烁前图片
    [SerializeField] private Sprite originLight;
    // 闪烁后图片
    [SerializeField] private Sprite detectedLight;
    /// <summary>
    /// 最长等待闪烁间隔
    /// </summary>
    private const float MAX_FLICKER_INTERVAL = 3;
    /// <summary>
    /// 最短等待闪烁间隔
    /// </summary>
    private const float MIN_FLICKER_INTERVAL = 0.4f;
    /// <summary>
    /// 闪烁间隔（即亮与暗之间的间隔）
    /// </summary>
    private const float FLICKER_DURATION = 0.25f;
    /// <summary>
    /// 下次等待闪烁间隔
    /// </summary>
    [SerializeField] private float nextFlickerInterval;
    /// <summary>
    /// 距离下次闪烁间隔
    /// </summary>
    [SerializeField] private float currentFlickerInterval = 1f;
    /// <summary>
    /// 是否正在闪烁
    /// </summary>
    [SerializeField] private bool isFlickering;
    /// <summary>
    /// 探测范围
    /// </summary>
    [SerializeField] private float detectRadius = 8f;
    private readonly float baseGrowTime = 15f;
    /// <summary>
    /// 出土时间
    /// </summary>
    [SerializeField] private float growTime = 15f;
    /// <summary>
    /// 出土动画
    /// </summary>
    [SerializeField] private AnimationClip growAnimation;
    /// <summary>
    /// 是否爆炸
    /// </summary>
    private bool hasExploded;
    private readonly float baseExplodeRange = 0.4f;
    /// <summary>
    /// 爆炸距离
    /// </summary>
    private float explodeRange = 0.4f;

    private Coroutine flickerCoroutine;
    private Coroutine growCoroutine;

    [SerializeField] private float timer = 0;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        ResetState();
        timer = 0f;
        growCoroutine = StartCoroutine(WaitForGrow());
    }

    protected override void Update()
    {
        if (Pause)
            return;

        timer += Time.deltaTime;

        if (!ready)
            return;

        UpdateFlickerLogic();
    }

    public override void ReturnToPool()
    {
        StopAllCoroutinesSafe();
        base.ReturnToPool();
    }

    /// <summary>
    /// 重置所有状态（对象池回收后重用）
    /// </summary>
    private void ResetState()
    {
        ready = false;
        isFlickering = false;
        IsInvincible = false;
        currentFlickerInterval = MAX_FLICKER_INTERVAL;
        hasExploded = false;
        growTime = baseGrowTime;
        explodeRange = baseExplodeRange;

        // 确保灯光初始状态
        if (lightSpriteRender != null)
            lightSpriteRender.sprite = originLight;
    }

    /// <summary>
    /// 更新闪烁逻辑
    /// </summary>
    private void UpdateFlickerLogic()
    {
        // 检测最近僵尸距离
        float nearestDistance = DetectNearestZombie();

        // 根据距离计算闪烁间隔（越近越快）
        float t = Mathf.Clamp01(nearestDistance / detectRadius);
        nextFlickerInterval = Mathf.Lerp(MIN_FLICKER_INTERVAL, MAX_FLICKER_INTERVAL, t);

        // 更新计时
        currentFlickerInterval -= Time.deltaTime;

        if (currentFlickerInterval <= 0 && !isFlickering)
        {
            flickerCoroutine = StartCoroutine(FlickerRoutine());
        }
    }

    /// <summary>
    /// 检测最近僵尸的距离（圆形范围）
    /// </summary>
    private float DetectNearestZombie()
    {
        // 使用 OverlapCircle 检测周围所有僵尸
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectRadius, enemyLayer);
        // 默认最大距离
        float minDist = detectRadius;

        foreach (var hit in hits)
        {
            if (hit == null) continue;

            if (hit.GetComponent<BaseZombie>() != null || hit.CompareTag("Zombie"))
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDist)
                    minDist = dist;
            }
        }

        return minDist;
    }

    /// <summary>
    /// 闪烁协程
    /// </summary>
    private IEnumerator FlickerRoutine()
    {
        // 亮起
        lightSpriteRender.sprite = detectedLight;
        yield return new WaitForSeconds(FLICKER_DURATION);

        // 熄灭
        lightSpriteRender.sprite = originLight;

        currentFlickerInterval = nextFlickerInterval;
        isFlickering = false;
        flickerCoroutine = null;
    }

    IEnumerator WaitForGrow()
    {
        tag = "Plant";
        while (timer < growTime)
        {
            yield return null;
        }
        AudioManager.Instance.sfxPool.PlaySFX("dirt_rise");
        tag = "AbsoluteImmunity";
        animator.SetTrigger("Ready");
        IsInvincible = true;
        yield return new WaitForSeconds(growAnimation.length);
        ready = true;
    }

    private void StopAllCoroutinesSafe()
    {
        if (growCoroutine != null)
        {
            StopCoroutine(growCoroutine);
            growCoroutine = null;
        }
        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
            flickerCoroutine = null;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!ready || hasExploded)
            return;

        if (!collision.TryGetComponent(out BaseZombie zombie))
            return;

        if (collision.CompareTag(tag) || collision.CompareTag("AbsoluteImmunity"))
            return;

        if (zombie.flying)
            return;

        if (zombie.Row != Row)
            return;

        hasExploded = true;
        GameObject boomParticle = ObjectPool.Instance.GetFromPool("PotatoMineParticle");
        boomParticle.transform.position = transform.position;
        GameObject potatoBoom = ObjectPool.Instance.GetFromPool("PotatoBoom");
        potatoBoom.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool("BoomTrigger");
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        HashSet<int> effectRows;
        if (upgradeCount == 0)
            effectRows = new HashSet<int> { row };
        else
            effectRows = new HashSet<int> { row - 1, row, row + 1 };
        boomConfig.InitializedBoom(explodeRange, gameObject, enemyLayer, effectRows, damageType: DamageType.Physics, radiance: false);
        AudioManager.Instance.sfxPool.PlaySFX("potato_mine");

        RemoveFromField();

        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);

        if (veterancySystem.Rank == 3)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random < 50.0f)
            {
                GameObject plant = ObjectPool.Instance.GetFromPool(name);
                Util.DirectPlacement(plant, LevelManager.Instance.levelConfig, CellPosition);
            }
        }

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle() { }

    protected override void UnitSpeedUpgrade()
    {
        growTime /= 1.2f;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            explodeRange = 1.2f;
            return;
        }
        if (upgradeCount == 0)
        {
            explodeRange = baseExplodeRange;
        }
        else if (upgradeCount == 1)
        {
            explodeRange = 1.2f;
        }
    }

    /// <summary>
    /// 资历提升的普通变化
    /// </summary>
    protected override void ProperityUpgrade()
    {
        growTime /= 1.4f;
    }

    public override string SaveState()
    {
        return ready
            ? "ready"
            : "grow:" + timer.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    public override void LoadState(string state)
    {
        if (string.IsNullOrEmpty(state))
            return;

        if (state == "ready")
        {
            if (growCoroutine != null)
            {
                StopCoroutine(growCoroutine);
                growCoroutine = null;
            }

            timer = growTime;
            tag = "AbsoluteImmunity";
            IsInvincible = true;
            ready = true;
            animator.Play("PotatoMineReady", 0, 1f);
        }
        else if (state.StartsWith("grow:") &&
                 float.TryParse(state[5..], System.Globalization.NumberStyles.Float,
                     System.Globalization.CultureInfo.InvariantCulture, out float t))
        {
            timer = Mathf.Clamp(t, 0f, growTime);
        }
    }
}
