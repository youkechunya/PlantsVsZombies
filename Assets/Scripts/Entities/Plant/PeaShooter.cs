using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 豌豆射手，基本上所有可攻击植物都是继承自豌豆射手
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
    protected readonly float shootDurationMin = 1.36f;
    protected readonly float shootDurationMax = 1.5f;
    protected bool shootCompleted = true;
    protected float shootSpeed = 1.0f;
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

    protected override void OnEnable()
    {
        base.OnEnable();
        Initial();
        OnFearEvent += OnFear;
        OnFearReliefEvent += OnFearRelief;
    }

    protected override void Update()
    {
        base.Update();
        if (shootCompleted)
            shootDuration -= Time.deltaTime;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        OnFearEvent -= OnFear;
        OnFearReliefEvent -= OnFearRelief;
    }

    protected virtual void Initial()
    {
        shootSpeed = 1.0f;
        currentProjectile = projectile[0];
        detectedRange = baseDetectedRange;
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
            projectile.throwable = false;
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.Row = row;
            projectile.needChangeRow = false;
            projectile.enemyLayer = enemyLayer;
            projectile.Shooter = gameObject;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        currentShootCount++;
        // 刷新冷却时间
        if (currentShootCount == ShootCount)
        {
            shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            currentShootCount = 0;
            shootCompleted = true;
            int attackLayer = animator.GetLayerIndex("Attack");
            animator.SetLayerWeight(attackLayer, 0);
            ChangeState(PlantState.Idle);
        }
    }

    protected override void UpdateAction()
    {
        if (DetectedCondition())
            return;

        shootCompleted = true;
        int attackLayer = animator.GetLayerIndex("Attack");
        if (attackLayer != -1)
            animator.SetLayerWeight(attackLayer, 0);
        ChangeState(PlantState.Idle);
    }

    protected virtual bool DetectedCondition()
    {
        return DetectedBox(transform.position, false);
    }

    protected override void UpdateIdle()
    {
        if (!DetectedCondition())
            return;

        shootCompleted = false;
        int attackLayer = animator.GetLayerIndex("Attack");
        if (attackLayer != -1)
            animator.SetLayerWeight(attackLayer, 1);
        ChangeState(PlantState.Action);
    }

    protected virtual bool DetectedRay(Vector2 detectedPoint, bool antiAir, Vector3 dir, bool globalFind = false)
    {
        if (shootDuration > 0)
            return false;

        // 检测前方是否有僵尸
        RaycastHit2D[] hits = Physics2D.RaycastAll(detectedPoint, dir, detectedRange, enemyLayer);
        if (hits.Length == 0)
            return false;

        zombies.Clear();
        foreach (var hit in hits)
        {
            if (hit.collider == null) continue;
            if (hit.collider.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && row != zombie.row)
                        continue;
                    if (zombie.diving)
                        continue;
                    if (antiAir || (!antiAir && !zombie.flyable))
                        zombies.Add(zombie);
                }
            }
        }
        if (zombies.Count == 0)
            return false;

        return true;
    }

    protected virtual bool DetectedBox(Vector2 detectedPoint, bool antiAir, bool globalFind = false)
    {
        if (shootDuration > 0)
            return false;

        // 检测前方是否有僵尸
        RaycastHit2D[] hits = Physics2D.BoxCastAll(detectedPoint, new Vector2(1f, 4f), 0f, transform.right, detectedRange, enemyLayer);
        if (hits.Length == 0)
            return false;

        zombies.Clear();
        foreach (var hit in hits)
        {
            if (hit.collider.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.flyable)
                        continue;

                    // 如果不需要全局查找则如果僵尸不在当前行就跳过
                    if (!globalFind && row != zombie.row)
                        continue;

                    zombies.Add(zombie);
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

    protected virtual void OnFear()
    {
        damageMagnification = 0.75f;
    }

    protected virtual void OnFearRelief()
    {
        damageMagnification = 1f;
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
