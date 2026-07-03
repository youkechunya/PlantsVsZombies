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
            else
            {
                StartEvent();
            }
        }
    }
    protected abstract void WaitingEvent();
    protected virtual void StartEvent()
    {
        bungi = false;
    }

    [Header("检测设置")]
    [SerializeField] protected Transform detectedPoint;
    /// <summary>
    /// 攻击距离
    /// </summary>
    [SerializeField] protected float baseDetectRange = 0.05f;
    [SerializeField] protected float currentDetectRange;
    protected Vector3 detectedBoxSize;
    protected bool detectedTarget;
    // 内部状态
    [SerializeField] protected ZombieState currentState = ZombieState.Walking;
    /// <summary>
    /// 当前攻击目标
    /// </summary>
    protected GameObject targetEnemy;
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
    [SerializeField] protected Transform lostArmPosition;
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

    public bool rotate;
    public bool needTurnRowAnimation;
    protected float roofExtraOffset = 0f;

    private Transform groundDetectedPosition;

    protected string attackSound;

    [SerializeField] protected ZombieData zombieData;

    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
        hasArmor = (armor != null);
        roofExtraOffset = zombieType switch
        {
            ZombieType.JackboxZombie or ZombieType.Zamboni => 0.4f,
            ZombieType.BungiZombie => 0.8f,
            ZombieType.CatapultZombie => 0.5f,
            _ => 0f,
        };
        groundDetectedPosition = transform.Find("GroundDetectedPosition");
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
        lossArm = false;
        flyable = false;

        if (Util.HasParameter(animator, "LostArm"))
            animator.SetBool("LostArm", false);

        if (upgradeCount != 2)
            Elite = false;
        controllable = !Elite;

        gameObject.layer = Util.GetFirstLayerIndex(Util.ZOMBIE_LAYER);
        tag = Util.ZOMBIE_TAG;
        enemyLayer = Util.PLANT_LAYER;

        transform.rotation = Quaternion.Euler(0, 0, 0);

        randomEatingSound = UnityEngine.Random.Range(1, 4);

        detectedBoxSize = new Vector3(currentDetectRange, 2f);
        currentDetectRange = baseDetectRange;

        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;

        UpdateColor(new Color(1, 1, 1, 1));

        ChangeState(ZombieState.Walking);

        attackSound = "chomp" + randomEatingSound;
    }

    protected override void Update()
    {
        base.Update();
        UpdateEvent();
    }

    protected virtual void UpdateEvent()
    {
        if (WaitingStart || IsDead)
            return;

        if (needTurnRowAnimation)
        {
            ChangeState(ZombieState.Walking);
            return;
        }

        if (groundDetectedPosition != null)
        {
            GroundUpdater();
        }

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
    }

    protected void GroundUpdater()
    {
        float moveSpeed = 5f;

        // 向下检测
        RaycastHit2D checkDown = GetRowGround(-transform.up);
        if (checkDown.collider != null)
        {
            float distanceToGround = checkDown.distance;
            if (distanceToGround > 0.01f)
            {
                float moveDistance = Mathf.Min(moveSpeed * Time.deltaTime, distanceToGround);
                transform.position += Vector3.down * moveDistance;
            }
            return;
        }

        // 向下没检测到，向上检测（在地板下面）
        RaycastHit2D checkUp = GetRowGround(transform.up);
        if (checkUp.collider != null)
        {
            float distanceToGround = checkUp.distance;
            if (distanceToGround > 0.01f)
            {
                float moveDistance = Mathf.Min(moveSpeed * Time.deltaTime, distanceToGround);
                transform.position += Vector3.up * moveDistance;
            }
            return;
        }
    }

    protected RaycastHit2D GetRowGround(Vector3 direction)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(groundDetectedPosition.position, direction, Mathf.Infinity, Util.GROUND_LAYER);
        foreach(RaycastHit2D hit in hits)
        {
            GroundRow groundRow = hit.collider.GetComponent<GroundRow>();
            if (groundRow != null && groundRow.row == row)
                return hit;
        }
        return new RaycastHit2D();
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
        if (Util.HasParameter(animator, "Attacking"))
            animator.SetBool("Attacking", currentState == ZombieState.Attacking);
    }

    // 各状态更新方法（子类可重写）
    protected virtual void UpdateWalking()
    {
        if (transform.position.x > 12f)
        {
            DeadInWaveInfluence();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedCondition();
        if (detectedTarget)
        {
            if (hit.collider == null)
                return;
            if (hit.collider.TryGetComponent(out BasePlant plant))
            {
                if (plant.bePlaceLadder)
                    return;
            }
            targetEnemy = hit.collider.gameObject;
            ChangeState(ZombieState.Attacking);
        }
    }

    protected virtual RaycastHit2D DetectedCondition()
    {
        return DetectedEnemy(currentDetectRange, enemyLayer, true);
    }

    protected virtual void UpdateAttacking()
    {
        if (targetEnemy == null || !targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
            ChangeState(ZombieState.Walking);
            return;
        }

        // 检查植物是否还在前方攻击范围内
        RaycastHit2D hit = DetectedCondition();
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out BasePlant plant))
            {
                if (plant.bePlaceLadder)
                {
                    targetEnemy = null;
                    ChangeState(ZombieState.Walking);
                    return;
                }
            }
            if (targetEnemy != hit.collider)
            {
                targetEnemy = hit.collider.gameObject;
            }
        }
        if (!detectedTarget)
        {
            targetEnemy = null;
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
        if (waitingStart)
            return;

        if (IsDead)
            return;

        if (ForceProtecting)
            return;

        if (IsInvincible)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }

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
        damage = DamageCalculate(damage);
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
                    if (arm != null)
                    {
                        animator.SetBool("LostArm", lossArm);
                        LossArm();
                    }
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

    public void LossArm()
    {
        // 播放音效
        AudioManager.Instance.sfxPool.PlaySFX("loadingbar_flower");
        // 透明度临时变量
        float a = 1;
        // 获取手臂预制体
        lossArmObj = ObjectPool.Instance.GetFromPool(arm.name);
        lossArmObj.transform.localScale = Vector3.one * armScale;
        lossArmObj.GetComponent<SpriteRenderer>().sprite = this.armSprite;
        lossArmObj.transform.position = lostArmPosition.position;
        // 获取手臂的 SpriteRenderer 组件
        SpriteRenderer armSprite = lossArmObj.GetComponent<SpriteRenderer>();
        armSprite.color = new Color(1, 1, 1, a);
        // 掉落手臂
        lossArmObj.transform.DOMoveY(lossArmObj.transform.position.y - 0.3f, 1f);
        lossArmObj.transform.DORotate(new Vector3(0, 0, lossArmObj.transform.rotation.z + 90), 1f);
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
        if (Util.HasParameter(animator, "Nauseous"))
        {
            int nauseousLayer = animator.GetLayerIndex("Nauseous");
            animator.SetLayerWeight(nauseousLayer, 0);
        }
        animator.speed = 1;
        // 如果不是被灰烬植物秒杀
        if (!charred)
        {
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
                LastZombieDieEvent?.Invoke(gameObject);
                yield return new WaitForSeconds(3f);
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
        gameObject.layer = Util.GetFirstLayerIndex(Util.ZOMBIE_LAYER);
        tag = Util.ZOMBIE_TAG;
        enemyLayer = Util.PLANT_LAYER;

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

    public override void InstantDead()
    {
        base.InstantDead();
        DeadInWaveInfluence();
        IsDead = true;
        if (lossArmObj != null)
            GameEvents.OnReturnToPool(lossArmObj.name, lossArmObj);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    // 在动画器上调用
    public virtual void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX(attackSound);

        if (targetEnemy == null)
            return;

        if (targetEnemy != null && targetEnemy.GetComponent<BaseCharacter>().Pause)
        {
            return;
        }

        if (targetEnemy.TryGetComponent(out BasePlant plant))
        {
            if (plant is not Pumpkin)
            {
                BasePlant pumpkin = GridManager.Instance.GetStackablePlant(plant.cellPosition, typeof(Pumpkin));
                if (pumpkin != null)
                {
                    pumpkin.TakeDamage(gameObject, damage, transform.position, false, false);
                    return;
                }
            }
        }

        // 造成伤害
        targetEnemy.GetComponent<BaseCharacter>().TakeDamage(gameObject, damage, transform.position, false, false);

        // 攻击后立即检查植物是否被摧毁
        if (!targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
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

    public override void UpdateSortingLayer()
    {
        GetComponent<SortingGroup>().sortingOrder = row * 9 + 4;
    }

    public void GarlicChangeRow()
    {
        if (this is GargantuarZombie)
            return;

        if (row == 0)
        {
            row += 1;
        }
        else if (row == LevelManager.Instance.totalRow - 1)
        {
            row -= 1;
        }
        else
        {
            float randomMove = UnityEngine.Random.Range(0.0f, 100.0f);
            if (randomMove < 50.0f)
            {
                row += 1;
            }
            else
            {
                row -= 1;
            }
        }
        needTurnRowAnimation = true;
        int randomSound = UnityEngine.Random.Range(1, 3);
        if (Util.HasParameter(animator, "Nauseous"))
        {
            int nauseousLayer = animator.GetLayerIndex("Nauseous");
            animator.SetLayerWeight(nauseousLayer, 1);
            animator.SetBool("Nauseous", true);
        }
        AudioManager.Instance.sfxPool.PlaySFX("yuck" + randomSound);
        float y = Util.CalculateRoofYOffset(transform.position.x, row, roofExtraOffset);
        transform.DOMoveY(y, 2f).OnComplete(() =>
        {
            needTurnRowAnimation = false;

            if (Util.HasParameter(animator, "Nauseous"))
            {
                animator.SetBool("Nauseous", false);
            }
        });
    }
    public override void BounceOff()
    {
        bungi = false;
        transform.DOKill();
        StopAllCoroutines();
        transform.DOMoveY(launchHeight, launchDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => InstantDead());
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
        Vector3 scanBoxSize = new(currentBoxSize.x + currentDetectRange, currentBoxSize.y, 0.01f);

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
        Vector3 boxSize3D = new(currentBoxSize.x, currentBoxSize.y, 0.01f);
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
