using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CatapultZombie : BaseZombie
{
    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private Transform shootPoint;

    private readonly int basketballCount = 20;
    [SerializeField] private int basketballRemain = 20;

    /// <summary>
    /// 可发射子弹
    /// </summary>
    [SerializeField] protected GameObject[] projectile;
    /// <summary>
    /// 子弹
    /// </summary>
    [SerializeField] protected GameObject currentProjectile;

    private BasePlant targetObj;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        basketballRemain = basketballCount;
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 5f)
            return;

        if (transform.position.x > 12f)
        {
            DeadInWaveInfluence();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }

        // 近战检测
        RaycastHit2D meleeHit = DetectedEnemy(0.02f, enemyLayer, false);
        if (meleeHit.collider != null)
        {
            if (meleeHit.collider.TryGetComponent(out BasePlant plant))
            {
                if (plant is Caltrop)
                    TakeDamage(null, MaxHealth, transform.position);
                plant.TakeDamage(null, plant.MaxHealth, transform.position);
                return;
            }
        }

        // 远程攻击检测
        if (basketballRemain > 0)
        {
            for (int i = -6; i <= 2; i++)
            {
                Vector3Int cell = new(i, LevelManager.Instance.totalRow - row - 4);
                targetObj = GridManager.Instance.GetCellAnyPlant(cell);
                if (targetObj != null)
                {
                    targetEnemy = targetObj.gameObject;
                    ChangeState(ZombieState.Attacking);
                    break;
                }
            }
        }
    }

    protected override void UpdateAttacking()
    {
        if (basketballRemain == 0)
        {
            ChangeState(ZombieState.Walking);
            return;
        }
        if (targetEnemy == null || !targetEnemy.activeInHierarchy)
        {
            for (int i = -6; i <= 2; i++)
            {
                Vector3Int cell = new(i, LevelManager.Instance.totalRow - row - 4);
                targetObj = GridManager.Instance.GetCellAnyPlant(cell);
                if (targetObj != null)
                {
                    targetEnemy = targetObj.gameObject;
                    ChangeState(ZombieState.Attacking);
                    break;
                }
            }
            if (targetEnemy == null)
            {
                ChangeState(ZombieState.Walking);
                return;
            }
        }
    }

    protected override void DeadEvent()
    {
        StartCoroutine(DeadIEnumerator());
    }

    private IEnumerator DeadIEnumerator()
    {
        IsDead = true;
        if (!charred)
        {
            animator.SetTrigger("Dead");
        }
        // 如果是被灰烬烧死
        else
        {
            animator.SetTrigger("BeCharred");
            yield return new WaitForSeconds(3f);
            LastZombieDieEvent?.Invoke(gameObject);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
    }

    public void Explosion()
    {
        GameObject explosion = ParticlePool.Instance.GetFromPool(this.explosion.name);
        explosion.transform.position = transform.position;
        AudioManager.Instance.sfxPool.PlaySFX("explosion");
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void Attack()
    {
        GameObject bullet = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        BaseProjectile projectile = bullet.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.penetrate = true;
            projectile.throwable = true;
            projectile.startPosition = shootPoint.position;
            if (targetObj != null)
            {
                projectile.targetPosition = targetObj.transform.position + new Vector3(0.5f, -0.2f);
                projectile.targetObj = targetObj.gameObject;
            }
            else
            {
                projectile.targetPosition = shootPoint.position;
                projectile.targetObj = null;
            }
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.Row = row;
            projectile.needChangeRow = false;
            projectile.enemyLayer = enemyLayer;
            projectile.Shooter = gameObject;
        }
        basketballRemain--;
        AudioManager.Instance.sfxPool.PlaySFX("basketball");
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
        }
    }
}
