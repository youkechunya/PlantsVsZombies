using UnityEngine;

public class LightPrism : StraightShotPlant
{
    [SerializeField] protected GameObject laser;

    protected int damage = 40;

    protected int scatteringTimes = 1;

    protected override void ProjectileInitialized()
    {

    }

    protected override void SpawnProjectile()
    {
        GameObject laser = ObjectPool.Instance.GetFromPool(this.laser.name);
        laser.GetComponent<Laser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, false, transform.right, gameObject, (int)(damage * damageMultiplier.GetValue()), null, scatteringTimes);
        AudioManager.Instance.sfxPool.PlaySFX("vpriatta");
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        damageMultiplier.AddModifier(new AttributeModifier(1.4f, ModifierType.Mutiple, null));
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
