using DG.Tweening;
using System.Linq;
using UnityEngine;

public class Cactus : PeaShooter
{
    private bool stretch;
    private int projectileAttackableCount = 1;

    public override void Attack()
    {
        GameObject pea = ObjectPool.Instance.GetFromPool(this.pea.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        CactusProjectile projectile = pea.GetComponentInChildren<CactusProjectile>(true);
        if (projectile != null)
        {
            projectile.radiance = Radiance;
            projectile.antiAir = stretch;
            projectile.attackableCount = projectileAttackableCount;
            projectile.Row = row;
            projectile.needChangeRow = false;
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
            animator.SetLayerWeight(1, 0f);
            ChangeState(PlantState.Idle);
        }
    }

    protected override void UpdateIdle()
    {
        stretch = false;
        if (!DetectedCondition())
        {
            animator.SetBool("Stretch", stretch);
            return;
        }

        bool hasAirZombie = zombies.Any(z => z != null && z.flyable);
        stretch = hasAirZombie;
        animator.SetBool("Stretch", stretch);

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    protected override bool DetectedCondition()
    {
        return DetectedRay(transform.position, true, transform.right);
    }

    protected override void UpdateAction()
    {
        bool hasAirZombie = zombies.Any(z => z != null && z.flyable);
        stretch = hasAirZombie;
        animator.SetBool("Stretch", stretch);
        base.UpdateAction();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            projectileAttackableCount = 3;
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            projectileAttackableCount = 1;
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            projectileAttackableCount = 1;
            ShootCount = 2;
        }
    }
}
