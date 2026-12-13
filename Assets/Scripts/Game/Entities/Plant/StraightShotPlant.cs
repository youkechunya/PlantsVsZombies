using DG.Tweening;
using UnityEngine;

/// <summary>
/// 平射植物
/// </summary>
public class StraightShotPlant : AttackerPlant
{
    protected override void ProjectileInitialized()
    {
        currentProjectile = projectile[0];
    }

    protected override void SpawnProjectile()
    {
        GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.InitializedProjectile(Row, gameObject, antiAirAndGround: AntiAirAndGround);
        }
    }
}
