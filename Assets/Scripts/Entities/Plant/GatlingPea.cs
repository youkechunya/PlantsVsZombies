using DG.Tweening;
using UnityEngine;

public class GatlingPea : StraightShotPlant
{
    protected override void SpawnProjectile()
    {
        if (Elite)
        {
            float angle = 45f;
            for (int i = 0; i < 5; i++)
            {
                // ·¢ÉäÍã¶¹
                GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
                pea.transform.DOKill();
                pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.Euler(0, 0, angle));
                BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
                if (projectile != null)
                {
                    projectile.InitializedProjectile(-1, gameObject, antiAir: false, needChangeRow: false);
                }
                angle -= 22.5f;
            }
        }
        else
        {
            if (upgradeCount >= 1)
            {
                int randomPea = Random.Range(0, projectile.Length);
                currentProjectile = projectile[randomPea];
            }
            base.SpawnProjectile();
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[^1];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {

        }
    }
}
