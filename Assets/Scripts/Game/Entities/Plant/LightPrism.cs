using UnityEngine;

public class LightPrism : StraightShotPlant
{
    [SerializeField] protected GameObject lase;

    protected int damage = 40;

    protected int scatteringTimes = 1;

    protected override void ProjectileInitialized()
    {

    }

    protected override void SpawnProjectile()
    {
        GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
        lase.GetComponent<Laser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false, transform.right, gameObject, damage, null, scatteringTimes);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        damage = (int)(1.4f * damage);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            scatteringTimes = 5;
            return;
        }
        if (upgradeCount == 0)
        {
            scatteringTimes = 1;
        }
        else if (upgradeCount == 1)
        {
            scatteringTimes = 2;
        }
    }
}
