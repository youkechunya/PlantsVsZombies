using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class BaseBullet : MonoBehaviour, IReturnable
{
    public Action<BaseBullet> OnReturnToPool;

    protected Rigidbody2D rb;

    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected int baseDamage = 20;

    /// <summary>
    /// 敌人层级
    /// </summary>
    public LayerMask enemyLayer;

    [SerializeField] protected AudioClip[] soundClips;

    [SerializeField] protected GameObject hitParticle;
    public float hitParticleScale = 1f;

    public bool throwable;
    public Vector3 startPosition;
    public Vector3 targetPosition;

    // 目标缓存
    private GameObject targetObjCache;
    private BaseCharacter targetCharacter;
    public GameObject TargetObj
    {
        get => targetObjCache;
        set
        {
            targetObjCache = value;
            targetCharacter = value != null ? value.GetComponent<BaseCharacter>() : null;
        }
    }

    private GameObject throwTargetObj;

    /// <summary>
    /// 物理查询缓冲。
    /// 子弹每帧都要检测命中，用 NonAlloc 配复用数组，避免每颗子弹每帧分配一个 Collider2D[]。
    /// 声明为 static：物理查询是同步的，中间不会插入别的查询（命中雪橇后立即 return）。
    /// </summary>
    private static readonly Collider2D[] detectBuffer = new Collider2D[64];

    public DamageType damageType;

    [SerializeField] protected GameObject shooter;
    public GameObject Shooter
    {
        get => shooter;
        set
        {
            shooter = value;
        }
    }

    [SerializeField] protected int row;
    public int Row
    {
        get { return row; }
        set
        {
            row = value;
            belongMap = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig, shooter.GetComponent<BaseCharacter>());
            var maps = LevelManager.Instance.levelConfig.mapConfig.maps[belongMap];
            top = maps.top;
            bottom = maps.bottom;
            left = maps.left;
            right = maps.right;
        }
    }
    protected int belongMap;

    [SerializeField] protected float detectRadius = 0.3f;
    public bool needChangeRow;
    public float changeRowY;
    public float changeRowPosition;
    protected bool changingRow;

    protected bool antiAir;
    protected bool antiAirAndGround;

    public bool unchangeable;

    /// <summary>
    /// 光辉效果
    /// </summary>
    protected bool radiance;
    protected bool hasSpawnSun;

    /// <summary>
    /// 追踪效果
    /// </summary>
    protected bool track;
    // 每秒最多转多少度
    public float turnSpeed = 360f;
    /// <summary>
    /// 追踪直接攻击
    /// </summary>
    protected bool directedAttack;

    protected bool needRotate;

    protected bool spike;

    protected bool initialized;

    protected Coroutine parabolicMotionCoroutine;

    protected float top;
    protected float bottom;
    protected float left;
    protected float right;

    protected virtual void Awake()
    {
        rb = GetComponentInParent<Rigidbody2D>();
    }

    protected virtual void OnEnable()
    {
        needChangeRow = false;
        initialized = false;
        transform.parent.DOKill();
        changingRow = true;
    }

    protected virtual void Update()
    {
        if (!initialized)
            return;

        // 边界检测
        if (transform.position.x > right || transform.position.x < left ||
            transform.position.y > top || transform.position.y < bottom)
        {
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
            return;
        }

        if (track)
        {
            rb.velocity = moveSpeed * transform.parent.right;
            if (TargetObj == null || !TargetObj.activeInHierarchy || targetCharacter == null || targetCharacter.IsDead)
                TargetObj = DetectedEnemy();
            if (TargetObj != null)
            {
                // 获取目标物体与自身的距离
                Vector2 direction = TargetObj.transform.position - transform.parent.position;
                // 获取目标物体与自身的方向
                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                // 获取当前角度
                float currentAngle = transform.parent.eulerAngles.z;
                // 获取每帧最大旋转速度
                float maxRotate = turnSpeed * Time.deltaTime;
                // 旋转角度
                float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, maxRotate);
                transform.parent.rotation = Quaternion.Euler(0, 0, newAngle);
            }
        }
        BaseCharacter target = CheckEnemyBeHitInRange();
        if (target != null)
        {
            TryHit(target);
        }
        else
        {
            if (!LevelManager.Instance.levelConfig.mapConfig.maps[belongMap].onRoof)
                return;

            if (changingRow)
                return;

            GroundRow row = CheckGroundBeHitInRange();
            if (row != null)
            {
                HitSpecialEffect(null);
                GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
            }
        }
    }

    private void OnDisable()
    {
        TargetObj = null;
        throwTargetObj = null;
    }

    /// <summary>
    /// 检测圆形范围内的敌人
    /// </summary>
    protected virtual BaseCharacter CheckEnemyBeHitInRange()
    {
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, detectRadius, detectBuffer, enemyLayer);

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = detectBuffer[i];
            if (collider == null) continue;

            // 跳过发射者自己
            if (collider.gameObject == shooter) continue;

            if (track && TargetObj != null && TargetObj.activeInHierarchy && !directedAttack)
            {
                if (collider.gameObject != TargetObj)
                    continue;
            }

            // 检查是否是雪橇
            if (collider.TryGetComponent(out Bobsled bobsled))
            {
                if (row == bobsled.row || row == -1)
                {
                    HitEvent(bobsled);
                    return null; // 已经处理了雪橇，返回null避免重复处理
                }
                else
                {
                    continue;
                }
            }

            // 角色判定
            if (collider.TryGetComponent(out BaseCharacter character))
            {
                // 允许子弹跳过已经命中过的目标（穿透型子弹用）
                if (ShouldSkipTarget(character))
                    continue;

                return character;
            }
        }

        return null;
    }

    /// <summary>
    /// 检测到该目标时是否跳过。默认不跳，穿透型子弹可以重写
    /// </summary>
    protected virtual bool ShouldSkipTarget(BaseCharacter character)
    {
        return false;
    }

    /// <summary>
    /// 检测地板
    /// </summary>
    protected virtual GroundRow CheckGroundBeHitInRange()
    {
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, detectRadius, detectBuffer, Util.groundLayer);

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = detectBuffer[i];
            if (collider == null) continue;

            // 角色判定
            if (collider.TryGetComponent(out GroundRow groundRow))
            {
                // 行数判定
                if (groundRow.row == row)
                    return groundRow;
            }
        }

        return null;
    }

    protected virtual GameObject DetectedEnemy()
    {
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, 99f, detectBuffer, enemyLayer);

        float minDistance = Mathf.Infinity, minDoorDistance = Mathf.Infinity;
        GameObject nearDoorTarget = null, nearTransformTarget = null;

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = detectBuffer[i];
            if (collider == null) continue;
            if (!collider.TryGetComponent(out BaseCharacter character)) continue;

            // 绝对免疫判定
            if (collider.CompareTag("AbsoluteImmunity"))
                continue;

            // 不锁潜水和在地下的矿工
            if (character.diving || (character is DiggerZombie digger && digger.digging))
                continue;

            if (character.BelongMap != belongMap)
                continue;

            GameObject obj = character.gameObject;
            Vector3 objPos = obj.transform.position;

            if (objPos.x < 1.28f)
            {
                // 离家门的距离
                float doorDistance = objPos.x + 3.5f;
                if (doorDistance < minDoorDistance)
                {
                    nearDoorTarget = obj;
                    minDoorDistance = doorDistance;
                }
            }
            else
            {
                float distance = Vector2.Distance(objPos, transform.position);
                if (distance < minDistance)
                {
                    nearTransformTarget = obj;
                    minDistance = distance;
                }
            }
        }

        if (nearDoorTarget != null)
            return nearDoorTarget;

        return nearTransformTarget;
    }

    protected virtual int DamageCalculator(DamageableObject beHitObject)
    {
        int resultDamage = baseDamage;
        // 攻击者的独立伤害乘区
        if (shooter != null)
            resultDamage = (int)(baseDamage * shooter.GetComponent<BaseCharacter>().damageMultiplier.GetValue());

        // 伤害修正比
        if (shooter.TryGetComponent<IAttackableCharacter>(out var attacker))
            if (attacker.DamageModifier != null)
            {
                resultDamage = (int)(resultDamage * attacker.DamageModifier.GetModifier(beHitObject.armorType));
            }

        return resultDamage;
    }

    protected void TryHit(BaseCharacter beHitObject)
    {
        if (beHitObject == null)
            return;

        if (!(antiAirAndGround || (antiAir && beHitObject.flying) || (!antiAir && !beHitObject.flying)))
            return;

        // 潜水的也打不到
        if (beHitObject.diving && !throwable)
            return;

        if (beHitObject is DiggerZombie digger && digger.digging)
            return;

        if (throwTargetObj != null && beHitObject != throwTargetObj)
            return;

        if (beHitObject.Row == row || row == -1 || beHitObject.Row == -1)
        {
            HitEvent(beHitObject);
        }
    }

    protected virtual void HitEvent(BaseCharacter beHitObject)
    {
        int damage = DamageCalculator(beHitObject);
        beHitObject.TakeDamage(shooter, damage, transform.position, damageType);
        HitSpecialEffect(beHitObject);
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    protected virtual void HitEvent(Bobsled bobsled)
    {
        int damage = baseDamage;
        bobsled.TakeDamage(damage);
        HitSpecialEffect(null);
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    /// <summary>
    /// 攻击特效
    /// </summary>
    protected virtual void HitSpecialEffect(BaseCharacter beHitObject)
    {
        if (beHitObject == null)
            return;

        if (radiance && !hasSpawnSun)
        {
            if (!beHitObject.TryGetComponent(out BaseConstruction _))
            {
                hasSpawnSun = true;

                if (ObjectPool.Instance != null)
                    Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, 5);
            }
        }

        if (hitParticle != null && ObjectPool.Instance != null)
        {
            GameObject hitParticle = ObjectPool.Instance.GetFromPool(this.hitParticle.name);

            if (hitParticle != null)
            {
                hitParticle.transform.position = transform.position;
                hitParticle.transform.localScale = Vector3.one * hitParticleScale;
            }
        }

        if (soundClips != null && soundClips.Length > 0)
        {
            int randomSound = UnityEngine.Random.Range(0, soundClips.Length);
            AudioClip clip = soundClips[randomSound];

            if (clip == null)
            {
                Debug.LogWarning($"[弹道音效] {name}: 第 {randomSound} 个音效为空", this);
            }
            else if (AudioManager.Instance != null && AudioManager.Instance.sfxPool != null)
            {
                AudioManager.Instance.sfxPool.PlaySFX(clip.name);
            }
        }
    }

    protected IEnumerator ParabolicMotion(Vector3 startPosition, Vector3 endPosition, float height)
    {
        // 计算控制点（抛物线顶点）
        Vector3 peakPoint = new(
            (startPosition.x + endPosition.x) / 2,
            Mathf.Max(startPosition.y, endPosition.y) + height,
            0
        );

        // 计算总弧长（近似）
        float arcLength = 0f;
        Vector3 prevPoint = startPosition;

        // 采样计算弧长
        for (int i = 1; i <= 100; i++)
        {
            float t = i / 100f;
            float x = Mathf.Lerp(Mathf.Lerp(startPosition.x, peakPoint.x, t), Mathf.Lerp(peakPoint.x, endPosition.x, t), t);
            float y = Mathf.Lerp(Mathf.Lerp(startPosition.y, peakPoint.y, t), Mathf.Lerp(peakPoint.y, endPosition.y, t), t);
            Vector3 currentPoint = new(x, y, 0);
            arcLength += Vector3.Distance(prevPoint, currentPoint);
            prevPoint = currentPoint;
        }

        // 恒定速度决定总时长
        float constantSpeed = moveSpeed * 1.5f;
        float totalDuration = arcLength / constantSpeed;

        if (arcLength < 0.01f)
        {
            // 直接命中
            transform.parent.position = endPosition;
            HitSpecialEffect(null);
            if (TargetObj != null)
            {
                DamageableObject target = TargetObj.GetComponent<BaseCharacter>();
                int damage = DamageCalculator(target);
                target.TakeDamage(shooter, damage, transform.position, damageType);
            }
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
            yield break;
        }

        float elapsedTime = 0f;

        while (elapsedTime < totalDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / totalDuration;
            t = Mathf.Clamp01(t);

            // 二次贝塞尔曲线
            float x = Mathf.Lerp(Mathf.Lerp(startPosition.x, peakPoint.x, t), Mathf.Lerp(peakPoint.x, endPosition.x, t), t);
            float y = Mathf.Lerp(Mathf.Lerp(startPosition.y, peakPoint.y, t), Mathf.Lerp(peakPoint.y, endPosition.y, t), t);

            transform.parent.position = new Vector3(x, y, 0);

            yield return null;
        }

        transform.parent.position = endPosition;
        HitSpecialEffect(null);
        if (TargetObj != null)
        {
            DamageableObject damageableObject = TargetObj.GetComponent<DamageableObject>();
            int damage = DamageCalculator(damageableObject);
            damageableObject.TakeDamage(shooter, damage, transform.position, damageType);
        }
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }

    public virtual void ReturnToPool()
    {
        transform.DOKill();
        OnReturnToPool?.Invoke(this);
        StopAllCoroutines();
    }

    public virtual void InitializedProjectile(int row, GameObject shooter,
        bool throwable = false, bool antiAir = false, bool antiAirAndGround = false,
        DamageType damageType = DamageType.Physics, bool needRotate = false, float rotation = 0, bool spike = false,
        Vector3 startPosition = new(), GameObject targetObj = null, Vector3 targetPosition = new(), bool track = false,
        bool needChangeRow = false, float changeRowY = 0, float changeRowPosition = 0)
    {
        initialized = false;
        this.shooter = shooter;
        Row = row;
        this.throwable = throwable;
        radiance = shooter.GetComponent<BaseCharacter>().radiance;
        hasSpawnSun = false;
        this.antiAir = antiAir;
        this.antiAirAndGround = antiAirAndGround;
        this.needChangeRow = needChangeRow;
        this.damageType = damageType;
        this.needRotate = needRotate;
        this.spike = spike;
        this.startPosition = startPosition;
        TargetObj = targetObj;
        this.targetPosition = targetPosition;
        this.track = track;

        changingRow = true;
        if (needChangeRow)
        {
            this.changeRowY = changeRowY;
            this.changeRowPosition = changeRowPosition;
            transform.parent.DOMoveY(changeRowPosition, 0.3f).OnComplete(() => changingRow = false).SetLink(gameObject);
        }
        else
            changingRow = false;

        enemyLayer = shooter.GetComponent<BaseCharacter>().enemyLayer;

        if (hitParticle != null)
            hitParticle.SetActive(true);

        if (throwable)
        {
            throwTargetObj = targetObj;
            //float distance = targetPosition.x - shooter.transform.position.x;
            // 解释：地图总长度为 7 ，后续如果扩大地图要改为变量赋值，距离 / 总长度获取到修正比，0.4 是自己写的距离限制，-0.4 为贴脸修正
            //float fixedOffset = distance / 7f * 0.4f - 0.4f;
            if (parabolicMotionCoroutine != null)
                StopCoroutine(parabolicMotionCoroutine);
            parabolicMotionCoroutine = StartCoroutine(ParabolicMotion(startPosition, targetPosition + new Vector3(-0.1f, 0.25f), 3f));
        }
        else
        {
            if (needRotate)
            {
                transform.parent.DORotate(new Vector3(0, 0, 360 + rotation), 0.5f, RotateMode.LocalAxisAdd)
                    .OnComplete(() => rb.velocity = moveSpeed * transform.parent.right)
                    .SetLink(gameObject);
            }
            else
            {
                rb.velocity = moveSpeed * transform.parent.right;
            }
        }
        SortingGroup sortingGroup = GetComponentInParent<SortingGroup>();
        if (row == -1)
            sortingGroup.sortingOrder = shooter.GetComponent<BaseCharacter>().Row * Util.eachRowSortingOrder + 4;
        else
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 4;
        initialized = true;
    }

    protected bool BeBlockBuff(BaseCharacter beHitObject)
    {
        if (beHitObject is BaseZombie zombie)
        {
            return zombie.IsArmorBlockBuff(transform.position);
        }
        return false;
    }

    public EndlessData.BulletData CaptureData()
    {
        if (!initialized)
            return null;

        BasePlant shooterPlant = shooter != null ? shooter.GetComponent<BasePlant>() : null;

        return new EndlessData.BulletData
        {
            prefabName = transform.parent.name.Replace("(Clone)", "").Trim(),
            position = transform.parent.position,
            rotation = transform.parent.eulerAngles.z,
            row = row,
            throwable = throwable,
            antiAir = antiAir,
            antiAirAndGround = antiAirAndGround,
            damageType = damageType,
            needRotate = needRotate,
            spike = spike,
            startPosition = startPosition,
            targetPosition = targetPosition,
            track = track,
            needChangeRow = needChangeRow,
            changeRowY = changeRowY,
            changeRowPosition = changeRowPosition,
            shooterPrefabName = shooterPlant != null ? shooterPlant.name.Replace("(Clone)", "").Trim() : null,
            shooterCell = shooterPlant != null ? shooterPlant.CellPosition : Vector3Int.zero,
        };
    }

    public void RestoreData(EndlessData.BulletData data, GameObject shooterObj)
    {
        transform.parent.SetPositionAndRotation(data.position, Quaternion.Euler(0, 0, data.rotation));
        InitializedProjectile(
            data.row, shooterObj,
            data.throwable, data.antiAir, data.antiAirAndGround, data.damageType,
            data.needRotate, data.rotation, data.spike,
            data.startPosition, null, data.targetPosition, data.track,
            data.needChangeRow, data.changeRowY, data.changeRowPosition);
    }
}
