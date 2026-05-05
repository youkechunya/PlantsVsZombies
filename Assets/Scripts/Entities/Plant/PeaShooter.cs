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
    [SerializeField] protected GameObject pea;
    /// <summary>
    /// 发射点
    /// </summary>
    [SerializeField] protected Transform shootPoint;
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] protected float shootDuration = 1.4f;
    protected readonly float shootDurationMin = 1.36f - 0.2f;
    protected readonly float shootDurationMax = 1.5f - 0.2f;
    protected bool shootCompleted = true;
    protected float shootSpeed = 1.0f;
    /// <summary>
    /// 一次射击数量
    /// </summary>
    [SerializeField] protected int shootCount = 1;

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
        pea = projectile[0];
        detectedRange = baseDetectedRange;
    }

    public virtual void Attack()
    {
        float x = shootPoint.position.x;
        for (int i = 0; i < shootCount; i++)
        {
            // 发射豌豆
            GameObject pea = ObjectPool.Instance.GetFromPool(this.pea.name);
            pea.transform.DOKill();
            pea.transform.SetPositionAndRotation(new Vector2(x, shootPoint.position.y), Quaternion.identity);
            BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
            if (projectile != null)
            {
                projectile.antiAir = false;
                projectile.Row = row;
                projectile.needChangeRow = false;
                projectile.Shooter = gameObject;
            }
            x -= 0.3f;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
    }

    protected override void UpdateAction()
    {
        if (!DetectedRay(transform.position, false, transform.right))
        {
            shootCompleted = true;
            animator.SetLayerWeight(1, 0f);
            ChangeState(PlantState.Idle);
        }
    }

    protected override void UpdateIdle()
    {
        if (!DetectedRay(transform.position, false, transform.right))
            return;

        shootCompleted = false;
        animator.SetLayerWeight(1, 1f);
        ChangeState(PlantState.Action);
    }

    protected bool DetectedRay(Vector2 detectedPoint, bool antiAir, Vector3 dir,bool globalFind = false)
    {
        // 检测前方是否有僵尸
        RaycastHit2D[] hits = Physics2D.RaycastAll(detectedPoint, dir, detectedRange, enemyLayer);
        if (hits.Length == 0)
            return false;

        zombies.Clear();
        foreach (var hit in hits)
        {
            var character = hit.collider.GetComponent<BaseCharacter>();
            if (character != null)
            {
                if (globalFind && character.row == row)
                    continue;
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (antiAir || (!antiAir && !zombie.flyable))
                        zombies.Add(zombie);
                }
            }
        }
        if (zombies.Count == 0)
            return false;

        if (shootDuration > 0)
            return false;

        return true;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            shootCount = 2;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            pea = projectile[0];
            shootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            shootCount = 2;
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
