using DG.Tweening;
using UnityEngine;

public class Cattail : StraightShotPlant
{
    protected override bool Detected(Vector2 dir)
    {
        var list = detector.DetectInCircle(
            new DetectParams(transform.position, transform.right, detectedRange, -1, enemyLayer, false, DivingDetect, AntiAirAndGround),
            belongMap);
        return list != null && list.Count != 0;
    }

    protected override void SpawnProjectile()
    {
        if (currentShootCount >= 2 && Elite)
            currentProjectile = this.projectile[1];
        else
            currentProjectile = this.projectile[0];
        GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(-1, gameObject, track: true, antiAirAndGround: true);
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 4;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 2;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 4;
        }
    }
}
