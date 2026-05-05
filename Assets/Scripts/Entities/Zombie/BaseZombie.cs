using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class BaseZombie : BaseCharacter
{
    /// <summary>
    /// 防具损坏事件
    /// </summary>
    public Action OnArmorBreak;
    /// <summary>
    /// 在最后一波中死亡事件
    /// </summary>
    public Action<GameObject> LastZombieDieEvent;

    public ZombieType zombieType;

    [SerializeField] private bool waitingStart;
    public bool WaitingStart
    {
        get { return waitingStart; }
        set
        {
            waitingStart = value;
            Initialized();
            if (waitingStart)
            {
                WaitingEvent();
            }
        }
    }
    protected abstract void WaitingEvent();

    [Header("检测设置")]
    [SerializeField] protected Transform detectedPoint;
    /// <summary>
    /// 攻击距离
    /// </summary>
    protected float baseDetectRange = 0.05f;
    [SerializeField] protected float currentDetectRange;
    protected Vector3 detectedBoxSize;
    protected bool detectedTarget;
    // 内部状态
    [SerializeField] protected ZombieState currentState = ZombieState.Walking;
    /// <summary>
    /// 当前攻击目标
    /// </summary>
    protected GameObject target;
    /// <summary>
    /// 攻击伤害
    /// </summary>
    protected int damage = 50;
    /// <summary>
    /// 被烧死的标记
    /// </summary>
    public bool charred;
    /// <summary>
    /// 断手血量
    /// </summary>
    public int lossArmHP;
    /// <summary>
    /// 死亡血量
    /// </summary>
    public int deadHP;
    /// <summary>
    /// 掉头后每滴血失去的所需时间
    /// </summary>
    private readonly float rateOfBloodLoss = 0.032f;

    /// <summary>
    /// 是否处于攻击状态
    /// </summary>
    public bool attacking;

    [Header("手臂设置")]
    /// <summary>
    /// 判断僵尸是否断手
    /// </summary>
    [SerializeField] protected bool lossArm;
    [SerializeField] protected Sprite outerUpperArmSprite;
    [SerializeField] protected Sprite outerLowerArmSprite;
    [SerializeField] protected Sprite outerHandSprite;
    [SerializeField] protected Sprite innerUpperArmSprite;
    [SerializeField] protected Sprite innerLowerArmSprite;
    [SerializeField] protected Sprite innerHandSprite;

    [SerializeField] protected Sprite lossArmSprite;
    [SerializeField] protected Sprite outerEatingHandSprite;

    [SerializeField] protected SpriteRenderer outerUpperArm;
    [SerializeField] protected SpriteRenderer outerLowerArm;
    [SerializeField] protected SpriteRenderer outerHand;
    [SerializeField] protected SpriteRenderer innerUpperArm;
    [SerializeField] protected SpriteRenderer innerLowerArm;
    [SerializeField] protected SpriteRenderer innerHand;
    /// <summary>
    /// 对应的手臂预制体
    /// </summary>
    [SerializeField] private GameObject arm;
    /// <summary>
    /// 断手图片
    /// </summary>
    [SerializeField] private Sprite armSprite;
    [SerializeField] private float armScale = 1f;
    /// <summary>
    /// 待生成的手臂
    /// </summary>
    private GameObject lossArmObj;

    [SerializeField] protected SpriteRenderer headSpriteRenderer;
    [SerializeField] protected Sprite headSprite;

    public bool hasArmor;
    /// <summary>
    /// 是否有防具
    /// </summary>
    public Armor armor;
    /// <summary>
    /// 所属波次
    /// </summary>
    public int belongingWave;
    /// <summary>
    /// 生成器
    /// </summary>
    public ZombieSpawner spawner;

    [SerializeField] private ParticleSystem headDrop;

    protected int randomEatingSound;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        hasArmor = (armor != null);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        Initialized();
    }

    protected virtual void Initialized()
    {
        armor = GetComponent<Armor>();
        // 重置标记
        charred = false;
        IsDead = false;
        lossArm = false;
        flyable = false;
        if (upgradeCount != 2)
            Elite = false;
        controllable = !Elite;
        gameObject.layer = Util.GetFirstLayerIndex(zombieLayer);
        tag = ZOMBIE_TAG;
        enemyLayer = plantLayer;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        headSpriteRenderer.sprite = headSprite;
        randomEatingSound = UnityEngine.Random.Range(1, 4);
        detectedBoxSize = new Vector3(currentDetectRange, 2f);
        currentDetectRange = baseDetectRange;
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
        UpdateColor(new Color(1, 1, 1, 1));
        ChangeState(ZombieState.Walking);
    }

    protected override void Update()
    {
        base.Update();
        if (WaitingStart || IsDead)
            return;

        switch (currentState)
        {
            case ZombieState.Walking:
                attacking = false;
                UpdateWalking();
                break;
            case ZombieState.Attacking:
                attacking = true;
                UpdateAttacking();
                break;
        }
        UpdateAnimation();
    }

    protected override void OnDisable()
    {
        OnFearEvent -= OnFear;
        OnFearReliefEvent -= OnFearRelief;
        base.OnDisable();
    }

    public void ChangeState(ZombieState state)
    {
        currentState = state;
        animator.SetBool("Attacking", currentState == ZombieState.Attacking);
    }

    // 各状态更新方法（子类可重写）
    protected virtual void UpdateWalking()
    {
        if (transform.position.x > 12f)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (detectedTarget)
        {
            if (hit.collider == null)
                return;
            target = hit.collider.gameObject;
            ChangeState(ZombieState.Attacking);
        }
    }

    protected virtual void UpdateAttacking()
    {
        if (target == null || !target.activeInHierarchy)
        {
            target = null;
            ChangeState(ZombieState.Walking);
            return;
        }

        // 检查植物是否还在前方攻击范围内
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (hit.collider != null)
        {
            if (target != hit.collider)
            {
                target = hit.collider.gameObject;
            }
        }
        if (!detectedTarget)
        {
            target = null;
            ChangeState(ZombieState.Walking);
            return;
        }
    }

    /// <summary>
    /// 检测敌人存在（检测距离，检测层级，是否忽视特定植物）
    /// </summary>
    /// <param name="detectRange"></param>
    /// <param name="enemyLayer"></param>
    /// <param name="ignoreSomething"></param>
    /// <returns></returns>
    protected RaycastHit2D DetectedEnemy(float detectRange, LayerMask enemyLayer, bool ignoreSomething)
    {
        RaycastHit2D[] hits = Physics2D.BoxCastAll(detectedPoint.position, detectedBoxSize, 0, -transform.right, detectRange, enemyLayer);
        foreach (var hit in hits)
        {
            if (hit.collider != null && hit.collider.GetComponent<BaseCharacter>().row == row)
            {
                if (hit.collider.CompareTag("AbsoluteImmunity"))
                    return new RaycastHit2D();
                if (ignoreSomething)
                    if (hit.collider.CompareTag("ZombieIgnore"))
                        return new RaycastHit2D();
                detectedTarget = true;
                return hit;
            }
        }
        detectedTarget = false;
        return new RaycastHit2D();
    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (IsDead)
            return;

        if (IsInvincible)
            return;

        // 基类的为视觉效果
        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        TakeDamageEvent(attacker, damage, hitPoint, ignoreArmor, penetrate);
    }

    /// <summary>
    /// 子类具体实现（子类修改这个）
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="ignoreArmor"></param>
    /// <param name="penetrate"></param>
    protected virtual void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (getArmor)
            damage = (int)(damage / 1.5f);
        damage = (int)(damage / defence);
        if (Fragile)
            damage *= 2;
        damage = damage == 0 ? 1 : damage;
        // 如果有防具且伤害无法无视防具
        if (armor != null && !ignoreArmor)
        {
            bool block = armor.TakeDamage(attacker, damage, hitPoint, penetrate);
            // 优先对防具计算伤害
            OnDebuffGetter?.Invoke(!block);
            OnDebuffGetter = null;
        }
        else
        {
            if (IsDead)
                return;

            OnDebuffGetter?.Invoke(true);
            OnDebuffGetter = null;

            // 对波长的影响
            if (spawner != null)
            {
                if (belongingWave == spawner.wave)
                {
                    spawner.currentWaveHP -= Mathf.Min(damage, Health);
                }
            }
            Health -= damage;
            OnHealthBarUpdate?.Invoke();
            // 如果是僵尸没有被灰烬秒杀且未断手
            if (!charred && !lossArm)
            {
                // 如果血量小于断手血量
                if (Health <= lossArmHP)
                {
                    // 触发断手
                    lossArm = true;
                    StartCoroutine(LossArm());
                }
            }
            // 如果血量小于死亡血量
            if (Health <= deadHP)
            {
                // 触发死亡
                Dead(attacker);
                return;
            }
            charred = false;
        }
    }

    /// <summary>
    /// 死亡（包括魅惑）对波长的影响
    /// </summary>
    public void DeadInWaveInfluence()
    {
        if (spawner == null || !gameObject.activeInHierarchy)
            return;

        spawner.zombieList.Remove(gameObject.GetInstanceID());
        spawner.SetZombieRemainText();
        // 对波长的影响
        if (spawner != null)
        {
            if (belongingWave == spawner.wave)
            {
                spawner.currentWaveHP -= Health;
                if (armor != null)
                {
                    armor.BeCharred();
                }
            }
        }
        LastZombieDieEvent?.Invoke(gameObject);
    }

    public IEnumerator LossArm()
    {
        // 播放音效
        AudioManager.Instance.sfxPool.PlaySFX("loadingbar_flower");
        // 透明度临时变量
        float a = 1;
        // 获取手臂预制体
        lossArmObj = ObjectPool.Instance.GetFromPool(arm.name);
        lossArmObj.transform.localScale = Vector3.one * armScale;
        lossArmObj.GetComponent<SpriteRenderer>().sprite = this.armSprite;
        lossArmObj.transform.position = outerLowerArm.transform.position;
        // 获取手臂的 SpriteRenderer 组件
        SpriteRenderer armSprite = lossArmObj.GetComponent<SpriteRenderer>();
        armSprite.color = new Color(1, 1, 1, a);
        // 掉落手臂
        lossArmObj.transform.DOMoveY(lossArmObj.transform.position.y - 0.3f, 1f);
        lossArmObj.transform.DORotate(new Vector3(0, 0, lossArmObj.transform.rotation.z + 90), 1f);
        yield return new WaitForSeconds(1f);
        // 断手消失
        armSprite.DOColor(Color.clear, 1f).WaitForCompletion();
        GameEvents.OnReturnToPool(lossArmObj.name, lossArmObj);
    }

    /// <summary>
    /// 僵尸子类统一实现
    /// </summary>
    /// <param name="attacker"></param>
    protected override void Dead(GameObject attacker)
    {
        if (IsDead)
            return;

        base.Dead(attacker);
        DeadInWaveInfluence();
        DeadEvent();
        IsDead = true;
    }

    /// <summary>
    /// 子类具体实现（子类修改这个）
    /// </summary>
    protected virtual void DeadEvent()
    {
        StartCoroutine(DeadIEnumerator());
    }

    private IEnumerator DeadIEnumerator()
    {
        animator.speed = 1;
        // 如果不是被灰烬植物秒杀
        if (!charred)
        {
            headSpriteRenderer.sprite = null;
            // 播放掉头音效
            AudioManager.Instance.sfxPool.PlaySFX("limbs_pop");
            headDrop.Play();
            animator.SetTrigger("Dead");
        }
        else
        {
            if (inPool)
            {
                LastZombieDieEvent?.Invoke(gameObject);
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
                yield break;
            }
            else
            {
                animator.SetTrigger("BeCharred");
                yield return new WaitForSeconds(3f);
                LastZombieDieEvent?.Invoke(gameObject);
                GameEvents.OnReturnToPool(gameObject.name, gameObject);
                yield break;
            }
        }

        // 当血量到达掉头血量
        while (Health > 0)
        {
            Health -= 1;
            OnHealthBarUpdate?.Invoke();
            yield return new WaitForSeconds(rateOfBloodLoss);
        }
    }

    public void DeadAlpha()
    {
        StartCoroutine(DeadAlphaIEnumerator());
    }

    private IEnumerator DeadAlphaIEnumerator()
    {
        OnDebuffGetter = null;
        Bewitched = false;
        UpdateBuffStatus();
        gameObject.layer = Util.GetFirstLayerIndex(zombieLayer);
        tag = ZOMBIE_TAG;
        enemyLayer = plantLayer;

        float a = 1;
        Color color = propertyBlocks.GetColor(ColorID);
        color.a = a;
        while (a > 0)
        {
            UpdateColor(color);
            a -= Time.deltaTime;
            color.a = a;
            yield return null;
        }
        if (lossArmObj != null)
            if (lossArmObj.activeInHierarchy)
                GameEvents.OnReturnToPool(lossArmObj.name, lossArmObj);

        transform.rotation = Quaternion.Euler(0, 0, 0);
        LastZombieDieEvent?.Invoke(gameObject);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void ProperityUpgrade()
    {
        damage = (int)(damage * 1.1f);
    }

    public void InstantDead()
    {
        DeadInWaveInfluence();
        IsDead = true;
        if (lossArmObj != null)
            GameEvents.OnReturnToPool(lossArmObj.name, lossArmObj);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    // 在动画器上调用
    public virtual void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX("chomp" + randomEatingSound);

        if (target == null)
            return;

        if (target != null && target.GetComponent<BaseCharacter>().Pause)
        {
            return;
        }
        // 造成伤害
        target.GetComponent<BaseCharacter>().TakeDamage(gameObject, damage, transform.position, false, false);

        // 攻击后立即检查植物是否被摧毁
        if (!target.activeInHierarchy)
        {
            target = null;
            ChangeState(ZombieState.Walking);
        }
    }

    private void OnFear()
    {
        damageMagnification = 0.75f;
    }

    private void OnFearRelief()
    {
        damageMagnification = 1f;
    }

    /// <summary>
    /// 更新手臂动画
    /// </summary>
    protected virtual void UpdateAnimation()
    {
        if (IsDead) return;

        // 攻击动画要与其他动画区分开
        if (attacking)
        {
            // 断手
            if (lossArm)
                AttackingLostArmAnimation();
            // 没断手
            else
                AttackingAnimation();
        }
        else
        {
            // 正常动画---向外的手与手臂为原始图像，向内的手与手臂为原始图像
            if (!lossArm)
                MovingAnimation();
            // 断手动画---向外的手隐藏，上手臂显示断手，下手臂隐藏，向内不变
            else if (lossArm)
                MovingLostArmAnimation();
        }
    }

    /// <summary>
    /// 没断手时攻击动画
    /// </summary>
    protected virtual void AttackingAnimation()
    {
        if (outerUpperArmSprite == null || outerLowerArmSprite == null || outerEatingHandSprite == null || innerUpperArmSprite == null || innerLowerArmSprite == null || innerHandSprite == null)
            return;

        UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, outerEatingHandSprite, innerUpperArmSprite, innerLowerArmSprite, innerHandSprite);
    }

    /// <summary>
    /// 断手时攻击动画
    /// </summary>
    protected virtual void AttackingLostArmAnimation() => MovingLostArmAnimation();

    /// <summary>
    /// 没断手移动动画
    /// </summary>
    protected virtual void MovingAnimation()
    {
        if (outerUpperArmSprite == null || outerLowerArmSprite == null || outerHandSprite == null || innerUpperArmSprite == null || innerLowerArmSprite == null || innerHandSprite == null)
            return;

        UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, outerHandSprite, innerUpperArmSprite, innerLowerArmSprite, innerHandSprite);
    }

    /// <summary>
    /// 断手移动动画
    /// </summary>
    protected virtual void MovingLostArmAnimation()
    {
        if (lossArmSprite == null || innerUpperArmSprite == null || innerLowerArmSprite == null || innerHandSprite == null)
            return;

        UpdateArmSprite(lossArmSprite, null, null, innerUpperArmSprite, innerLowerArmSprite, innerHandSprite);
    }

    /// <summary>
    /// 更新手臂图像
    /// </summary>
    /// <param name="outerUpperArmSprite"></param>
    /// <param name="outerLowerArmSprite"></param>
    /// <param name="outerHandSprite"></param>
    /// <param name="innerUpperArmSprite"></param>
    /// <param name="innerLowerArmSprite"></param>
    /// <param name="innerHandSprite"></param>
    protected void UpdateArmSprite(Sprite outerUpperArmSprite, Sprite outerLowerArmSprite, Sprite outerHandSprite,
        Sprite innerUpperArmSprite, Sprite innerLowerArmSprite, Sprite innerHandSprite)
    {
        outerUpperArm.sprite = outerUpperArmSprite;
        outerLowerArm.sprite = outerLowerArmSprite;
        outerHand.sprite = outerHandSprite;
        innerUpperArm.sprite = innerUpperArmSprite;
        innerLowerArm.sprite = innerLowerArmSprite;
        innerHand.sprite = innerHandSprite;
    }

    public override void UpdateSortingLayer()
    {
        GetComponent<SortingGroup>().sortingOrder = row * 9 + 4;
    }

    private void OnDrawGizmos()
    {
        if (detectedPoint == null) return;

        // 移除 Application.isPlaying 限制，让编辑模式下也能显示
        // 注意：在编辑模式下需要使用序列化的值，而不是运行时动态变化的值

        // 使用序列化的字段值（这些在Inspector中可见）
        float currentDetectRange = this.currentDetectRange;
        Vector3 currentBoxSize = detectedBoxSize;

        // 如果detectedBoxSize还未初始化（比如值为零向量），设置一个默认值
        if (currentBoxSize == Vector3.zero)
        {
            currentBoxSize = new Vector3(0.1f, 1f, 0.01f);
        }

        // 计算整个扫描区域
        Vector3 scanBoxCenter = detectedPoint.position + (-transform.right) * (currentDetectRange * 0.5f);
        Vector3 scanBoxSize = new Vector3(currentBoxSize.x + currentDetectRange, currentBoxSize.y, 0.01f);

        // 在编辑模式下，detectedTarget没有实际值，所以根据是否有碰撞体来检测
        bool hasTarget = false;
        if (!Application.isPlaying)
        {
            // 编辑模式下实时检测（用于调试）
            RaycastHit2D[] hits = Physics2D.BoxCastAll(detectedPoint.position, currentBoxSize, 0, -transform.right, currentDetectRange, enemyLayer);
            foreach (var hit in hits)
            {
                if (hit.collider != null && hit.collider.GetComponent<BaseCharacter>() != null)
                {
                    hasTarget = true;
                    break;
                }
            }
        }
        else
        {
            hasTarget = detectedTarget;
        }

        // 设置颜色
        Gizmos.color = hasTarget ? Color.red : Color.green;

        // 绘制完整扫描区域的边框
        Gizmos.DrawWireCube(scanBoxCenter, scanBoxSize);

        // 绘制半透明填充（只在运行时显示，避免编辑器卡顿）
        if (Application.isPlaying)
        {
            Gizmos.color = hasTarget ? new Color(1, 0, 0, 0.15f) : new Color(0, 1, 0, 0.15f);
            Gizmos.DrawCube(scanBoxCenter, scanBoxSize);
        }

        // 绘制起点标记
        Vector3 boxSize3D = new Vector3(currentBoxSize.x, currentBoxSize.y, 0.01f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(detectedPoint.position, boxSize3D);

        // 绘制终点标记
        Vector3 endPoint = detectedPoint.position + (-transform.right) * currentDetectRange;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(endPoint, boxSize3D);

        // 绘制连接线
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(detectedPoint.position, endPoint);
    }
}
