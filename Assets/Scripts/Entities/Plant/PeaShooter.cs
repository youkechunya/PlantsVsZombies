using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 豌豆射手，基本上所有平射植物都是继承自豌豆射手
/// </summary>
public class PeaShooter : BasePlant
{
    /// <summary>
    /// 可发射子弹
    /// </summary>
    [SerializeField] protected GameObject[] projectile;
    /// <summary>
    /// 子弹
    /// </summary>
    [SerializeField] protected GameObject currentProjectile;
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform shootPoint;
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] protected float shootDuration = 1.4f;
    protected float shootDurationMin = 1.36f;
    protected float shootDurationMax = 1.5f;
    protected float shootSpeed = 1.0f;
    protected bool readyToShoot = false;
    protected bool shootCompleted = false;
    /// <summary>
    /// 一次射击数量
    /// </summary>
    [SerializeField] private int shootCount = 1;

    protected int ShootCount
    {
        get => shootCount;
        set
        {
            shootCount = value;
            if (Util.HasParameter(animator, "ShootCount"))
                animator.SetInteger("ShootCount", shootCount);
        }
    }
    [SerializeField] protected int currentShootCount = 0;

    [SerializeField] protected float baseDetectedRange = 8f;
    [SerializeField] protected float detectedRange;

    [SerializeField] protected AudioClip[] shootSound;

    public int attackCount = 0;
    protected Coroutine resetCoroutine;

    protected HashSet<BaseZombie> zombies = new();

    protected GameObject target;

    protected readonly int attackHash = Animator.StringToHash("Attack");

    protected override void Initialized()
    {
        detectedRange = baseDetectedRange;
        shootSpeed = 1.0f;
        AttackableInitialized();
        Refresh();
        base.Initialized();
    }

    protected virtual void AttackableInitialized()
    {
        currentProjectile = projectile[0];
    }

    protected override void Update()
    {
        base.Update();

        // 攻击冷却计时器
        if (!readyToShoot && shootCompleted && shootDuration > 0)
        {
            shootDuration -= Time.deltaTime;
            return;
        }
        if (shootDuration <= 0)
            readyToShoot = true;
    }

    public virtual void Attack()
    {
        // 发射豌豆
        GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(Row, gameObject);
        }
        if (shootSound.Length > 0)
        {
            // 播放声音
            int randomSound = Random.Range(0, shootSound.Length);
            AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        }
        currentShootCount++;
        // 刷新冷却时间
        if (currentShootCount == ShootCount)
        {
            Refresh();
        }
    }

    protected virtual void Refresh()
    {
        shootCompleted = true;
        currentShootCount = 0;
    }

    protected override void UpdateIdle()
    {
        // 如果没有检测到敌人就空放
        if (!DetectedCondition())
            return;

        // 检测到敌人进入攻击状态
        ChangeState(PlantState.Action);
    }

    protected override void UpdateAction()
    {
        // 如果攻击冷却完成就进行一次攻击
        if (readyToShoot)
        {
            animator.SetTrigger(attackHash);
            readyToShoot = false;
            shootCompleted = false;
            shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            return;
        }

        // 如果检测到敌人
        if (DetectedCondition())
            return;

        target = null;
        ChangeState(PlantState.Idle);
    }

    protected virtual bool DetectedCondition()
    {
        return Detected(transform.position, false, transform.right);
    }

    protected virtual bool Detected(Vector2 detectedPoint, bool antiAir, Vector2 dir, bool globalFind = false, int detectedRow = -1)
    {
        // 检测前方是否有僵尸
        Vector2 boxCenter = detectedPoint + dir * (detectedRange / 2f);
        Vector2 boxSize = new(detectedRange, 1f);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, angle, enemyLayer);
        if (hits.Length == 0)
            return false;

        zombies.Clear();
        foreach (var hit in hits)
        {
            if (hit == null) continue;
            if (hit.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && Row != zombie.Row)
                        continue;
                    if (zombie.diving)
                        continue;

                    if (zombie is DiggerZombie digger && digger.digging)
                        continue;

                    if (globalFind && detectedRow != -1)
                        if (detectedRow != zombie.Row)
                            continue;

                    if (antiAir || (!antiAir && !zombie.flying))
                        zombies.Add(zombie);

                    if (target == null)
                        target = zombie.gameObject;
                }
            }
        }
        if (zombies.Count == 0)
            return false;

        return true;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }

    protected override void ProperityUpgrade()
    {
        shootSpeed *= 1.4f;
    }

    protected override void UnitSpeedUpgrade()
    {
        shootSpeed *= 1.2f;
    }

    public void AttackEvent()
    {
        if (resetCoroutine != null)
            StopCoroutine(resetCoroutine);
        resetCoroutine = StartCoroutine(ResetDamage());
        if (attackCount < 48)
            attackCount++;
    }

    protected IEnumerator ResetDamage()
    {
        yield return new WaitForSeconds(3f);
        attackCount = 0;
    }
}