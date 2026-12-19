using System.Collections;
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

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        basketballRemain = basketballCount;
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 5f)
            return;

        if (transform.position.x > deadEdge)
        {
            Dead(null);
        }

        // 远程攻击检测
        BasketballCheck();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isDead)
            return;
        if (collision != null)
        {
            if (collision.TryGetComponent(out BasePlant plant))
            {
                if (plant.Row != row)
                    return;

                if (plant is Caltrop)
                    TakeDamage(null, (int)maxHealth.GetValue(), transform.position, DamageType.Physics);
                plant.TakeDamage(null, (int)plant.maxHealth.GetValue(), transform.position, DamageType.Physics);
                return;
            }
        }
    }

    private void BasketballCheck()
    {
        if (basketballRemain > 0)
        {
            for (int i = -6; i <= 2; i++)
            {
                Vector3Int cell = new(i, Row);
                targetObj = GridManager.Instance.GetPlant(cell);
                if (targetObj != null)
                {
                    if (targetObj.CompareTag("ZombieIgnore"))
                        return;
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
        if (targetEnemy == null || !targetEnemy.activeInHierarchy || (targetEnemy.TryGetComponent(out BaseCharacter baseCharacter) && baseCharacter.Pause))
        {
            for (int i = 0; i <= 8; i++)
            {
                Vector3Int cell = new(i, Row);
                targetObj = GridManager.Instance.GetPlant(cell);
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
        GameObject explosion = ObjectPool.Instance.GetFromPool(this.explosion.name);
        explosion.transform.position = transform.position;
        AudioManager.Instance.sfxPool.PlaySFX("explosion");
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public override void Attack()
    {
        GameObject bullet = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        BaseBullet projectile = bullet.GetComponentInChildren<BaseBullet>(true);
        if (projectile != null)
        {
            Vector3 throwPosition;
            GameObject targetObj;
            if (this.targetObj != null)
            {
                throwPosition = this.targetObj.transform.position + new Vector3(0.3f, -0.5f);
                targetObj = this.targetObj.gameObject;
            }
            else
            {
                throwPosition = shootPoint.position;
                targetObj = null;
                ChangeState(ZombieState.Walking);
            }
            projectile.InitializedProjectile(Row, gameObject, damageType: DamageType.Penetrate, throwable: true, startPosition: shootPoint.position, targetObj: targetObj, targetPosition: throwPosition);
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
