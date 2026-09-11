using DG.Tweening;
using System.Linq;
using UnityEngine;

public class Cactus : PeaShooter
{
    protected bool stretch;
    protected int projectileAttackableCount = 1;
    protected bool antiAir;

    public override void Attack()
    {
        GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        CactusProjectile projectile = pea.GetComponentInChildren<CactusProjectile>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(Row, gameObject, antiAir: antiAir);
            projectile.attackableCount = projectileAttackableCount;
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
            ChangeState(PlantState.Idle);
        }
    }

    protected override void UpdateIdle()
    {
        if (!DetectedCondition())
        {
            animator.SetBool("Stretch", stretch);
            return;
        }

        UpdateStretchAnimation();

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    protected override bool DetectedCondition()
    {
        return Detected(transform.position, true, transform.right);
    }

    protected override void UpdateAction()
    {
        UpdateStretchAnimation();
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

    private void UpdateStretchAnimation()
    {
        bool hasAirZombie = zombies.Any(z => z != null && z.flying);
        stretch = hasAirZombie;
        animator.SetBool("Stretch", stretch);
    }

    protected void AntiAir() => antiAir = true;

    protected void NonAntiAir() => antiAir = false;
}
