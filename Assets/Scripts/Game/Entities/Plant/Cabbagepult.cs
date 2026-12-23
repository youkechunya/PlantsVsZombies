using UnityEngine;

public class Cabbagepult : Pult
{
    protected float hotCabbagePercent = 0f;

    protected override void SpawnProjectile()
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
        base.SpawnProjectile();
    }


}
