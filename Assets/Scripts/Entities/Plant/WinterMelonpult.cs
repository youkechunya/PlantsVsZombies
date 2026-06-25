using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinterMelonpult : Pult
{
    protected int attackCount = 0;

    public override void Attack()
    {
        if (upgradeCount >= 1)
        {
            if (attackCount % 5 == 0 )
            {
                currentProjectile = projectile[1];
            }
            else
            {
                currentProjectile = projectile[0];
            }
        }
        if (elite)
        {
            if (attackCount % 10 == 0)
            {
                for (int i = 0; i < 30; i++)
                {
                    GameObject bullet = ObjectPool.Instance.GetFromPool(this.projectile[0].name);
                    BaseProjectile projectile = bullet.GetComponentInChildren<BaseProjectile>(true);
                    if (projectile != null)
                    {
                        Vector3 throwPosition;
                        float startX = -2.7f;
                        if (targetObj != null)
                            startX = targetObj.transform.position.x;
                        float ranX = Random.Range(startX, 4.25f);
                        float ranY = Random.Range(-2.5f, 2f);
                        throwPosition = new(ranX, ranY);
                        projectile.InitializedProjectile(row, gameObject, throwable: true, radiance: Radiance, penetrate: true, startPosition: shootPoint.position, targetPosition: throwPosition);
                    }
                }
            }
        }
        base.Attack();
        attackCount++;
    }
}
