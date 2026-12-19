using System.Collections.Generic;
using UnityEngine;

public class PrismTower : StraightShotPlant
{
    [SerializeField] protected GameObject laser;

    protected int damage = 200;

    /// <summary>
    /// 搜索周围光棱塔的半径
    /// </summary>
    protected float detectedTowerRange = 2f;

    /// <summary>
    /// 每多一座连锁塔，主光束伤害增加的比例。1 = 每座翻一倍
    /// </summary>
    protected float damageBonusPerLink = 0.25f;

    /// <summary>
    /// 最多连锁几层，0 = 只自己打
    /// </summary>
    protected int maxChainDepth = 2;

    /// <summary>
    /// "最多连锁几座塔（含主塔）
    /// </summary>
    protected int maxChainCount = 9;

    /// <summary>
    /// 当前被哪个主塔拉进连锁。null = 没被占用
    /// </summary>
    private PrismTower linkedBy;

    /// <summary>
    /// 连锁关系的剩余时间，到期自动解除占用
    /// </summary>
    private float linkedTimer;

    // 扫描缓冲做成静态的，避免多座塔同时索敌时互相覆盖
    private static readonly Collider2D[] scanBuffer = new Collider2D[32];

    /// <summary>
    /// 场上所有光棱塔，用来判断「我是不是离僵尸最近的那座」
    /// </summary>
    private static readonly List<PrismTower> allTowers = new();

    private readonly List<PrismTower> chainBuffer = new();
    private readonly HashSet<PrismTower> visitedBuffer = new();

    // 排序用的原点，只在一次攻击内部有效
    private static Vector3 sortOrigin;

    /// <summary>
    /// 本次攻击真正接受的连锁塔，攻击起手时收集，动画事件那一帧才用
    /// </summary>
    private readonly List<PrismTower> linkedBuffer = new();

    /// <summary>
    /// 自己正在执行一次攻击的剩余时间。这段时间内不能被别人拉进连锁。
    /// </summary>
    private float primaryTimer;

    protected override void ProjectileInitialized() { }

    protected override void ExtraInitialized()
    {
        shootDurationMin = 3.86f;
        shootDurationMax = 4f;
        base.ExtraInitialized();

        if (!allTowers.Contains(this))
            allTowers.Add(this);
    }

    private void OnDisable()
    {
        allTowers.Remove(this);
        linkedBy = null;
        linkedTimer = 0f;
    }

    protected override void Update()
    {
        if (primaryTimer > 0f)
            primaryTimer -= Time.deltaTime;

        if (linkedTimer > 0f)
        {
            linkedTimer -= Time.deltaTime;
            if (linkedTimer <= 0f)
            {
                linkedTimer = 0f;
                linkedBy = null;
            }
        }

        base.Update();
    }

    protected override void UpdateAction()
    {
        // 被连锁期间不参与攻击，也不改变状态
        if (linkedTimer > 0f)
            return;

        base.UpdateAction();
    }

    protected override bool CanRunAttackAction() => linkedTimer <= 0f && target != null;

    protected override void AttackMethod()
    {
        // 从起手那一刻就算正在攻击，别人不能在这段时间把我拉走
        primaryTimer = (shootDurationMin + shootDurationMax) * 0.5f / shootSpeed;
        AudioManager.Instance.sfxPool.PlaySFX("bpripow");
        base.AttackMethod();

        // 在同一帧把连锁塔的动作也拉起来，两边动画才会同步。
        // 子弹要等动画事件，所以光束留到 SpawnProjectile 里再发。
        linkedBuffer.Clear();
        chainBuffer.Clear();
        visitedBuffer.Clear();
        visitedBuffer.Add(this);
        CollectChain(0, chainBuffer, visitedBuffer);

        sortOrigin = transform.position;
        chainBuffer.Sort(CompareByDistance);

        int limit = maxChainCount - 1;
        if (chainBuffer.Count > limit)
            chainBuffer.RemoveRange(limit, chainBuffer.Count - limit);

        for (int i = 0; i < chainBuffer.Count; i++)
        {
            PrismTower tower = chainBuffer[i];
            if (tower == null)
                continue;

            if (tower.BeginLink(this))
                linkedBuffer.Add(tower);
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        // 被连锁期间不索敌
        if (linkedTimer > 0f)
        {
            target = null;
            return false;
        }

        // 只打自己这一行
        if (!base.Detected(dir))
        {
            // 本行没有僵尸：自己不开火，只等着被别的塔串联当节点
            target = null;
            return false;
        }

        // 同行里还有更靠近僵尸的塔，就让那座打，自己退成连锁节点
        if (!IsClosestToTarget(target.transform.position))
        {
            target = null;
            return false;
        }

        return true;
    }

    /// <summary>
    /// 自己是不是同行里离 target 最近的光棱塔。
    /// </summary>
    private bool IsClosestToTarget(Vector3 targetPos)
    {
        float mySqr = (targetPos - transform.position).sqrMagnitude;

        for (int i = allTowers.Count - 1; i >= 0; i--)
        {
            PrismTower other = allTowers[i];

            if (other == null)
            {
                allTowers.RemoveAt(i);
                continue;
            }

            if (other == this || other.Row != Row)
                continue;

            if (!other.isActiveAndEnabled)
                continue;

            float otherSqr = (targetPos - other.transform.position).sqrMagnitude;

            if (otherSqr < mySqr)
                return false;

            if (Mathf.Approximately(otherSqr, mySqr) && other.GetInstanceID() < GetInstanceID())
                return false;
        }

        return true;
    }

    protected override void SpawnProjectile()
    {
        if (target == null)
        {
            linkedBuffer.Clear();
            return;
        }

        int accepted = linkedBuffer.Count;
        for (int i = 0; i < accepted; i++)
        {
            PrismTower tower = linkedBuffer[i];
            if (tower != null)
                tower.Series(this);
        }

        int totalDamage = (int)(damage * damageMultiplier.GetValue() * (1f + damageBonusPerLink * accepted));

        GameObject laserObj = ObjectPool.Instance.GetFromPool(this.laser.name);
        laserObj.GetComponent<Laser>().Initialized(shootPoint.position, row, gameObject, totalDamage, target);
        AudioManager.Instance.sfxPool.PlaySFX("bpriat1a");
        linkedBuffer.Clear();
    }

    private static int CompareByDistance(PrismTower a, PrismTower b)
    {
        if (ReferenceEquals(a, b))
            return 0;
        if (a == null)
            return 1;
        if (b == null)
            return -1;

        float da = (a.transform.position - sortOrigin).sqrMagnitude;
        float db = (b.transform.position - sortOrigin).sqrMagnitude;
        return da.CompareTo(db);
    }

    /// <summary>
    /// 递归收集范围内的光棱塔。只收同一行的，数量上限交给外层排序后截断。
    /// </summary>
    private void CollectChain(int depth, List<PrismTower> result, HashSet<PrismTower> visited)
    {
        if (depth >= maxChainDepth)
            return;

        int count = Physics2D.OverlapCircleNonAlloc(
            transform.position, detectedTowerRange, scanBuffer, Util.plantLayer);

        int start = result.Count;
        for (int i = 0; i < count; i++)
        {
            Collider2D coll = scanBuffer[i];
            if (coll == null)
                continue;

            if (!coll.TryGetComponent(out PrismTower tower))
                continue;

            if (!visited.Add(tower))
                continue;

            result.Add(tower);
        }

        int end = result.Count;
        for (int i = start; i < end; i++)
        {
            if (result[i] != null)
                result[i].CollectChain(depth + 1, result, visited);
        }
    }

    /// <summary>
    /// 主塔起手时调用：占位，成为连锁节点。返回 false 表示不接受。
    /// </summary>
    public bool BeginLink(PrismTower source)
    {
        // 自己这一行有僵尸，就自己打，不接别人的连锁
        if (HasTargetInOwnRow())
            return false;

        // 正在攻击的塔不能被抢
        if (primaryTimer > 0f)
            return false;

        if (linkedTimer > 0f && linkedBy != null && linkedBy != source)
            return false;

        linkedBy = source;
        linkedTimer = (shootDurationMin + shootDurationMax) * 0.5f / shootSpeed;

        return true;
    }

    /// <summary>
    /// 自己这一行有没有僵尸
    /// </summary>
    private bool HasTargetInOwnRow()
    {
        BaseCharacter closest = detector.FindClosestInBox(new DetectParams(
            transform.position, transform.right, detectedRange, Row, enemyLayer,
            onlyAntiAir, DivingDetect, AntiAirAndGround));

        if (closest == null)
            return false;

        // 同行里有更靠近目标的塔时，那座塔会开火；
        // 自己虽然也看得到目标，但按 IsClosestToTarget 不会出手，应该允许被拉进连锁
        return IsClosestToTarget(closest.transform.position);
    }

    /// <summary>
    /// 动画事件那一帧调用：发连锁光束
    /// </summary>
    public void Series(PrismTower source)
    {
        GameObject laserObj = ObjectPool.Instance.GetFromPool(this.laser.name);
        laserObj.GetComponent<Laser>().Initialized(shootPoint.position, row, gameObject, 0, source.gameObject);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        damageMultiplier.AddModifier(new AttributeModifier(1.2f, ModifierType.Mutiple, null));
    }
}
