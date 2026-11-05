using UnityEngine;

public class BratinoRocketPea : Pult
{
    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        shootDurationMin = 5.2f;
        shootDurationMax = 5.8f;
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

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[1];
            shootDurationMin = 6.2f;
            shootDurationMax = 6.8f;
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
            shootDurationMin = 7.2f;
            shootDurationMax = 7.8f;
        }
        else if (upgradeCount == 1)
        {
            currentProjectile = projectile[0];
            shootDurationMin = 6.2f;
            shootDurationMax = 6.8f;
        }
    }
}
