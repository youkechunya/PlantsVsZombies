using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public abstract class BaseZombie : BaseCharacter, IPreviewObject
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

    /// <summary>
    /// 贴地射线缓冲。
    /// 每只僵尸每帧都要校正到地面上（GroundUpdater），用 NonAlloc 配复数组避免每帧分配。
    /// static 安全：查询同步执行，中间不插入其他查询。
    /// </summary>
    private static readonly RaycastHit2D[] groundHitBuffer = new RaycastHit2D[16];

    /// <summary>
    /// 前方目标检测缓冲
    /// </summary>
    private static readonly RaycastHit2D[] enemyHitBuffer = new RaycastHit2D[16];
    private int lastDetectFrame = -1;
    private RaycastHit2D lastDetectHit;
    private float lastDetectRange;
    private LayerMask lastDetectLayer;
    private bool lastDetectIgnore;
    private bool lastDetected;


    private bool waitingStart;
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
    protected float currentDetectRange;
    protected Vector3 detectedBoxSize;
    protected bool detectedTarget;
    // 内部状态
    protected ZombieState currentState = ZombieState.Walking;
    /// <summary>
    /// 当前攻击目标
    /// </summary>
    protected GameObject targetEnemy;
    /// <summary>
    /// 被烧死的标记
    /// </summary>
    [HideInInspector] public bool charred;

    [Header("头部配置")]
    [SerializeField] protected Sprite headSprite;
    [SerializeField] protected float headSize;
    [SerializeField] protected Transform headTransform;

    /// <summary>
    /// 断手血量
    /// </summary>
    protected int lossArmHP;
    /// <summary>
    /// 死亡血量
    /// </summary>
    [HideInInspector] public int deadHP;
    /// <summary>
    /// 掉头后每滴血失去的所需时间
    /// </summary>
    private readonly float rateOfBloodLoss = 0.032f;

    /// <summary>
    /// 是否处于攻击状态
    /// </summary>
    public bool attacking;

    [Header("手臂设置")]
    [SerializeField] protected bool lossArm;
    [SerializeField] protected Transform armTransform;
    [SerializeField] private float armScale = 1f;
    [SerializeField] private Sprite armSprite;
    protected readonly string armLayerName = "Arm";
    protected readonly int lostArmHash = Animator.StringToHash("LostArm");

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
    [HideInInspector] public ZombieSpawner spawner;

    protected int randomEatingSound;

    public bool rotate;
    public bool needTurnRowAnimation;
    public float roofExtraOffset = 0f;

    [HideInInspector] public Transform groundDetectedPosition;

    protected string attackSound;

    public ZombieData zombieData;

    protected Coroutine deadCoroutine;
    protected float deadEdge;

    private bool playerSpawn;
    public bool PlayerSpawn
    {
        get => playerSpawn;
        set
        {
            playerSpawn = value;
        }
    }

    /// <summary>
    /// 是否无视梯子
    /// </summary>
    protected virtual bool IgnoreLadder => false;

    public override bool IsAtLimit() => GameState.IsZombieAtLimit(zombieType);

    protected override void SurvivalPause()
    {
        if (!waitingStart)
            Pause = true;
    }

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

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        attack.baseValue = 50;

        armor = GetComponent<Armor>();
        // 重置标记
        charred = false;
        lossArm = false;
        flying = false;

        int armLayer = animator.GetLayerIndex(armLayerName);
        if (armLayer != -1)
            animator.SetLayerWeight(armLayer, 1);

        if (Util.HasParameter(animator, armLayerName))
            animator.SetBool(lostArmHash, false);

        if (characterConfig.hasCriticalHealth)
        {
            lossArmHP = (int)(maxHealth.GetValue() * 2 / 3);
            deadHP = (int)(maxHealth.GetValue() / 3);
        }

        gameObject.layer = Util.GetFirstLayerIndex(Util.zombieLayer);
        tag = Util.zombieTag;
        enemyLayer = Util.plantLayer;

        transform.rotation = Quaternion.Euler(0, 0, 0);

        randomEatingSound = UnityEngine.Random.Range(1, 4);

        currentDetectRange = baseDetectRange;
        detectedBoxSize = new Vector3(currentDetectRange, 3f);

        UpdateColor(new Color(1, 1, 1, 1));

        ChangeState(ZombieState.Walking);

        attackSound = "chomp" + randomEatingSound;

        deadEdge = LevelManager.Instance.levelConfig.gridConfig.grids[0].bottomRightCorner.y;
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
        // 隔帧错开，每只僵尸两帧才查一次地面
        if (((Time.frameCount + GetInstanceID()) & 1) != 0)
            return;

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
        int count = Physics2D.RaycastNonAlloc(groundDetectedPosition.position, direction, groundHitBuffer, Mathf.Infinity, Util.groundLayer);
        for (int i = 0; i < count; i++)
        {
            Collider2D collider = groundHitBuffer[i].collider;
            if (collider == null)
                continue;

            if (!collider.TryGetComponent(out GroundRow groundRow))
                continue;

            if (groundRow.row == Row)
                return groundHitBuffer[i];
        }
        return new RaycastHit2D();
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
        if (transform.position.x > deadEdge)
        {
            Dead(null);
        }

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedCondition();
        if (detectedTarget)
        {
            if (hit.collider == null)
                return;
            if (hit.collider.TryGetComponent(out BasePlant plant))
            {
                if (!IgnoreLadder && GridManager.Instance.GetLadder(plant.CellPosition) != null)
                    return;
            }
            targetEnemy = hit.collider.gameObject;
            DetectedEvent();
        }
    }

    protected virtual void DetectedEvent()
    {
        ChangeState(ZombieState.Attacking);
    }

    protected virtual RaycastHit2D DetectedCondition()
    {
        return DetectedEnemy(currentDetectRange, enemyLayer, true);
    }

    protected virtual void UpdateAttacking()
    {
        if (targetEnemy == null || !targetEnemy.activeInHierarchy)
        {
            ResetToWalking();
            return;
        }

        // 检查敌人是否还在前方攻击范围内
        RaycastHit2D hit = DetectedCondition();
        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out BasePlant plant))
            {
                // 如果存在梯子就跳过
                if (!IgnoreLadder && GridManager.Instance.GetLadder(plant.CellPosition) != null)
                {
                    ResetToWalking();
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
            ResetToWalking();
            return;
        }
    }

    protected void ResetToWalking()
    {
        targetEnemy = null;
        ChangeState(ZombieState.Walking);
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
        // 同一只僵尸同一组参数，两帧才真查一次，中间那帧用上次结果
        if (lastDetectFrame >= 0
            && Time.frameCount - lastDetectFrame < 2
            && Mathf.Approximately(lastDetectRange, detectRange)
            && lastDetectLayer == enemyLayer
            && lastDetectIgnore == ignoreSomething)
        {
            detectedTarget = lastDetected;
            return lastDetectHit;
        }

        RaycastHit2D hit = DetectedEnemyRaw(detectRange, enemyLayer, ignoreSomething);

        lastDetectFrame = Time.frameCount;
        lastDetectRange = detectRange;
        lastDetectLayer = enemyLayer;
        lastDetectIgnore = ignoreSomething;
        lastDetectHit = hit;
        lastDetected = detectedTarget;
        return hit;
    }

    private RaycastHit2D DetectedEnemyRaw(float detectRange, LayerMask enemyLayer, bool ignoreSomething)
    {
        if (detectedPoint == null)
            return new RaycastHit2D();

        int count = Physics2D.BoxCastNonAlloc(detectedPoint.position, detectedBoxSize, 0, -transform.right, enemyHitBuffer, detectRange, enemyLayer);
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = enemyHitBuffer[i];
            Collider2D collider = hit.collider;
            if (collider == null)
                continue;

            if (!collider.TryGetComponent(out DamageableObject damageableObject))
                continue;

            if (damageableObject.Row != Row)
                continue;

            if (ignoreSomething)
                if (collider.CompareTag("ZombieIgnore"))
                    continue;

            detectedTarget = true;
            return hit;
        }
        detectedTarget = false;
        return new RaycastHit2D();
    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (waitingStart)
            return;

        if (!gameObject.activeInHierarchy)
            return;

        if (IsDead)
            return;

        // 基类的为视觉效果
        base.TakeDamage(attacker, damage, hitPoint, damageType);
        TakeDamageEvent(attacker, damage, hitPoint, damageType);
    }

    /// <summary>
    /// 子类具体实现（子类修改这个）
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="damage"></param>
    /// <param name="hitPoint"></param>
    /// <param name="ignoreArmor"></param>
    /// <param name="penetrate"></param>
    protected virtual void TakeDamageEvent(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        damage = DamageCalculate(damage);
        // 如果有防具且伤害无法无视防具
        if (armor != null && damageType != DamageType.True)
        {
            armor.TakeDamage(attacker, damage, hitPoint, damageType);
        }
        else
        {
            if (IsDead)
                return;

            // 对波长的影响
            if (spawner != null)
            {
                if (belongingWave == spawner.Wave)
                {
                    int lostWaveHP = Mathf.Min(damage, Health);
                    spawner.DeductCurrentWaveHP(lostWaveHP);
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
                    if (armSprite != null)
                    {
                        animator.SetBool(lostArmHash, lossArm);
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
            if (belongingWave == spawner.Wave)
            {
                int deductHealth = (int)MathF.Max(health, 0);
                spawner.DeductCurrentWaveHP(deductHealth);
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
        SpawnParticle(ObjectName.Arm, armTransform, armSprite, armScale);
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
        int armLayer = animator.GetLayerIndex(armLayerName);
        if (armLayer != -1)
            animator.SetLayerWeight(armLayer, 0);
        if (Util.HasParameter(animator, armLayerName))
            animator.SetBool(lostArmHash, false);

        DeadInWaveInfluence();
        DeadInfluentToLevel(attacker);
        DeadEvent();

        if (ZombieRules.limitExistZombie.ContainsKey(zombieType))
            GameState.RemoveLimitExistZombie(zombieType);
    }

    /// <summary>
    /// 子类具体实现（子类修改这个）
    /// </summary>
    protected virtual void DeadEvent()
    {
        if (!gameObject.activeInHierarchy || !isActiveAndEnabled)
            return;

        if (deadCoroutine != null)
            StopCoroutine(deadCoroutine);

        deadCoroutine = StartCoroutine(DeadIEnumerator());
    }

    private IEnumerator DeadIEnumerator()
    {
        if (animator == null || animator.speed <= 0f)
            masterSpeed.ResetValue();

        if (Util.HasParameter(animator, "Nauseous"))
        {
            int nauseousLayer = animator.GetLayerIndex("Nauseous");
            if (nauseousLayer != -1)
                animator.SetLayerWeight(nauseousLayer, 0);
        }
        // 如果不是被灰烬植物秒杀
        if (!charred)
        {
            // 播放掉头音效
            AudioManager.Instance.sfxPool.PlaySFX("limbs_pop");
            SpawnParticle(ObjectName.Head, headTransform, headSprite, headSize);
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

    protected void FallDownSound()
    {
        int random = UnityEngine.Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX("zombie_falling_" + random);
    }

    public void DeadAlpha()
    {
        StartCoroutine(DeadAlphaIEnumerator());
    }

    private IEnumerator DeadAlphaIEnumerator()
    {
        gameObject.layer = Util.GetFirstLayerIndex(Util.zombieLayer);
        tag = Util.zombieTag;
        enemyLayer = Util.plantLayer;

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

        transform.rotation = Quaternion.Euler(0, 0, 0);
        LastZombieDieEvent?.Invoke(gameObject);
        if (gameObject.activeInHierarchy)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }


    public override void InstantDead(GameObject caster)
    {
        base.InstantDead(caster);
        DeadInWaveInfluence();
        IsDead = true;
        DeadInfluentToLevel(caster);
        if (gameObject.activeInHierarchy)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void DeadInfluentToLevel(GameObject _)
    {
        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.RemoveZombie(Row, this);
    }

    // 在动画器上调用
    public virtual void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX(attackSound);

        if (targetEnemy == null)
            return;

        DamageableObject damageableObject = targetEnemy.GetComponent<DamageableObject>();
        if (targetEnemy == null || damageableObject == null)
            return;

        int damage = (int)attack.GetValue();

        if (damageableObject is BasePlant plant)
        {
            if (plant is not Pumpkin)
            {
                BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), plant.CellPosition);
                if (pumpkin != null)
                {
                    pumpkin.TakeDamage(gameObject, damage, transform.position, DamageType.Physics);
                    return;
                }
            }
        }

        // 造成伤害
        damageableObject.TakeDamage(gameObject, damage, transform.position, DamageType.Physics);

        // 攻击后立即检查植物是否被摧毁
        if (!targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
            ChangeState(ZombieState.Walking);
        }
    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = row * Util.eachRowSortingOrder + 4;
    }

    public void GarlicChangeRow()
    {
        if (this is GargantuarZombie)
            return;

        if (row == 0)
        {
            row += 1;
        }
        else if (row == LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].bottomRightCorner.x)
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
        }).SetLink(gameObject);
    }

    public override void BounceOff(GameObject caster)
    {
        bungi = false;
        transform.DOKill();
        StopAllCoroutines();
        transform.DOMoveY(launchHeight, launchDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => InstantDead(caster))
            .SetLink(gameObject);
    }

    public bool IsArmorBlockBuff(Vector2 hitPoint)
    {
        if (armor == null)
            return false;

        return armor.IsBlockBuff(hitPoint);
    }

    private void SpawnParticle(string name, Transform spawnPoint, Sprite sprite, float size)
    {
        if (spawnPoint == null)
            return;
        if (sprite == null)
            return;
        var obj = ObjectPool.Instance.GetFromPool(name);
        if (obj == null)
            return;
        obj.transform.position = spawnPoint.position;
        if (!obj.TryGetComponent<ParticleSystem>(out var particle))
            return;
        particle.textureSheetAnimation.SetSprite(0, sprite);
        if (spawner != null)
            particle.collision.SetPlane(0, LevelManager.Instance.rows[Row].transform);
        if (particle.TryGetComponent<ParticleSystemRenderer>(out var particleSystemRenderer))
            particleSystemRenderer.sortingOrder = sortingGroup.sortingOrder + 1;
        var mainParticle = particle.main;
        mainParticle.startSize = size;
        particle.Play();
    }
}
