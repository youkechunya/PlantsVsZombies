using DG.Tweening;
using UnityEngine;

public class Starfruit : StraightShotPlant
{
    [SerializeField] private Transform[] shootPointList;

    protected override void SpawnProjectile()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
            pea.transform.DOKill();
            Vector3 dir = (shootPointList[i].position - centerPoint.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            pea.transform.SetPositionAndRotation(shootPointList[i].position, Quaternion.Euler(0, 0, angle));
            StarProjectile projectile = pea.GetComponentInChildren<StarProjectile>(true);
            if (projectile != null)
            {
                projectile.StarType = StarType.Normal;
                if (Elite)
                {
                    int randomType = Random.Range(0, 7);
                    projectile.StarType = (StarType)randomType;
                }
                projectile.InitializedProjectile(-1, gameObject);
            }
        }
    }

    protected override bool Detected(Vector2 dir)
    {
        for (int i = 0; i < 5; i++)
        {
            Vector2 direction = (shootPointList[i].position - centerPoint.position).normalized;
            BaseCharacter closest = detector.FindClosestInBox(new DetectParams(
                transform.position, direction, detectedRange, row, enemyLayer,
                onlyAntiAir, DivingDetect, AntiAirAndGround));

            if (closest != null)
            {
                target = closest.gameObject;
                return true;
            }
        }

        target = null;
        return false;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }
}
