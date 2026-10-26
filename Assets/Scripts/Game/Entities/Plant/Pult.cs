using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 投手植物
/// </summary>
public class Pult : AttackerPlant
{
    protected override bool DivingDetect => true;

    protected override void ProjectileInitialized()
    {
        currentProjectile = projectile[0];
    }

    protected override void SpawnProjectile()
    {
        GameObject bullet = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        BaseProjectile projectile = bullet.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            Vector3 throwPosition;
            if (target != null)
            {
                Transform mainPoint = target.GetComponent<BaseCharacter>().mainPoint;
                if (mainPoint != null)
                    throwPosition = mainPoint.position;
                else
                {
                    throwPosition = target.transform.position;
                }
            }
            else
                throwPosition = shootPoint.position;
            throwPosition.y -= 0.1f;
            projectile.InitializedProjectile(Row, gameObject, throwable: true, damageType: DamageType.Penetrate, startPosition: shootPoint.position, targetPosition: throwPosition);
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        BaseZombie closest = detector.FindClosestInBox(new DetectParams(
            transform.position, dir, detectedRange, row, enemyLayer,
            onlyAntiAir, DivingDetect, AntiAirAndGround));

        target = closest != null ? closest.gameObject : null;
        return target != null;
    }
}
