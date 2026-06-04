using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatapultZombie : BaseZombie
{
    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private Transform shootPoint;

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
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 5f)
            return;
        base.UpdateWalking();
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
        Vector3Int cell = new();
        for (int i = -6; i <= 2; i++)
        {
            cell = new Vector3Int(i, LevelManager.Instance.totalRow - row - 4);
            targetObj = GridManager.Instance.GetCellAnyPlant(cell);
            if (targetObj != null)
                break;
        }
        GameObject bullet = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        BaseProjectile projectile = bullet.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.penetrate = true;
            projectile.throwable = true;
            projectile.startPosition = shootPoint.position;
            if (targetObj != null)
                projectile.targetPosition = targetObj.transform.position + new Vector3(1, 0);
            else
                projectile.targetPosition = shootPoint.position;
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.Row = row;
            projectile.needChangeRow = false;
            projectile.enemyLayer = enemyLayer;
            projectile.Shooter = gameObject;
        }
        //AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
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
