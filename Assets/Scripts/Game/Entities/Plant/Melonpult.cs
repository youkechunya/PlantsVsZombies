using UnityEngine;

public class Melonpult : Pult
{
    protected override void SpawnProjectile()
    {
        if (upgradeCount == 1)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= 25.0f)
                currentProjectile = projectile[2];
            else
                currentProjectile = projectile[1];
        }
        base.SpawnProjectile();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[2];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            currentProjectile = projectile[1];
        }
    }
}
