using DG.Tweening;
using UnityEngine;

public class ArcherZombie : BaseZombie
{
    protected float remoteDectectRange = 4f;

    [SerializeField] protected GameObject arrow;
    [SerializeField] protected Transform shootPoint;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
    }

    protected override RaycastHit2D DetectedCondition()
    {
        if (!lossArm)
            return DetectedEnemy(remoteDectectRange, enemyLayer, true);
        else
            return base.DetectedCondition();
    }

    public override void Attack()
    {
        if (!lossArm)
        {
            if (targetEnemy == null)
                return;

            GameObject arrow = ObjectPool.Instance.GetFromPool(this.arrow.name);
            arrow.transform.DOKill();
            arrow.transform.SetPositionAndRotation(shootPoint.position, Quaternion.Euler(0, 0, 180));
            BaseProjectile projectile = arrow.GetComponentInChildren<BaseProjectile>(true);
            if (projectile != null)
            {
                projectile.InitializedProjectile(Row, gameObject, antiAir: true);
            }

            // 攻击后立即检查植物是否被摧毁
            if (!targetEnemy.activeInHierarchy)
            {
                targetEnemy = null;
                ChangeState(ZombieState.Walking);
            }
        }
        else
            base.Attack();
    }
}
