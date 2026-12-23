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
        currentProjectile = this.projectile[0];
        GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseBullet projectile = pea.GetComponentInChildren<BaseBullet>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(-1, gameObject, track: true, antiAirAndGround: true);
        }
    }

}
