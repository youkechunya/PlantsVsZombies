using UnityEngine;

public class Cabbagepult : Pult
{
    protected float hotCabbagePercent = 0f;

    public override void Attack()
    {
        if (!Elite)
        {
            float random = Random.Range(0, 100.0f);
            if (random < hotCabbagePercent)
            {
                currentProjectile = projectile[1];
            }
            else
            {
                currentProjectile = projectile[0];
            }
        }
        base.Attack();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
            hotCabbagePercent = 0f;
        }
        else if (upgradeCount == 1)
        {
            hotCabbagePercent = 30f;
        }
    }

}
