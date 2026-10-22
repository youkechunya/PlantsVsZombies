using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Õ∂ ÷÷≤ŒÔ
/// </summary>
public class Pult : AttackerPlant
{
    protected override bool DivingDetect => true;
    protected GameObject targetObj;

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
            if (targetObj != null)
            {
                Transform mainPoint = targetObj.GetComponent<BaseCharacter>().mainPoint;
                if (mainPoint != null)
                    throwPosition = mainPoint.position;
                else
                    throwPosition = targetObj.transform.position;
            }
            else
                throwPosition = shootPoint.position;
            projectile.InitializedProjectile(Row, gameObject, throwable: true, damageType: DamageType.Penetrate, startPosition: shootPoint.position, targetPosition: throwPosition);
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        List<BaseZombie> detectList = QueryTargets(dir);
        if (detectList == null || detectList.Count == 0)
        {
            targetObj = null;
            return false;
        }
        BaseZombie closest = detector.GetClosest(detectList, dir);
        targetObj = closest != null ? closest.gameObject : null;
        return targetObj != null;
    }
}
