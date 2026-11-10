using DG.Tweening;
using System.Linq;
using UnityEngine;

public class Cactus : StraightShotPlant
{
    protected bool stretch;
    protected int projectileAttackableCount = 1;
    protected override bool AntiAirAndGround => true;

    protected override void SpawnProjectile()
    {
        GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        CactusProjectile projectile = pea.GetComponentInChildren<CactusProjectile>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(Row, gameObject, antiAir: onlyAntiAir);
            projectile.attackableCount = projectileAttackableCount;
        }
    }

    protected override void UpdateIdle()
    {
        UpdateStretchAnimation();
        base.UpdateIdle();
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
        int count = detector.DetectInBox(new DetectParams(transform.position, transform.right, detectedRange, row, enemyLayer, true, DivingDetect, AntiAirAndGround), detectedListCache);
        if (count == 0)
            return;
        bool hasAirZombie = detectedListCache.Any(z => z != null && z.flying);
        stretch = hasAirZombie;
        onlyAntiAir = stretch;
        animator.SetBool("Stretch", stretch);
    }

    protected void AntiAir() => onlyAntiAir = true;

    protected void NonAntiAir() => onlyAntiAir = false;
}
