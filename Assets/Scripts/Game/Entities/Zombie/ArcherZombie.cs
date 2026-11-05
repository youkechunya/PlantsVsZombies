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

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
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
            arrow.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
            Arrow projectile = arrow.GetComponentInChildren<Arrow>(true);
            if (projectile != null)
            {
                projectile.SetInitialAngle(-6.931f);
                projectile.InitializedProjectile(Row, gameObject, antiAirAndGround: true, startPosition: shootPoint.position, targetObj: targetEnemy, targetPosition: targetEnemy.transform.position);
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
