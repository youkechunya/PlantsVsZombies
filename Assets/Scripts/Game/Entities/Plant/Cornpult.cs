using UnityEngine;

public class Cornpult : Pult
{
    protected float butterPercent = 25f;
    protected float cobPercent = 0f;

    protected override void SpawnProjectile()
    {
        base.SpawnProjectile();
        RandomBullet();
    }

    protected void RandomBullet()
    {
        float random = Random.Range(0, 100.0f);
        if (random < cobPercent)
        {
            animator.SetBool("Butter", false);
            currentProjectile = projectile[2];
        }
        else if (random < butterPercent)
        {
            animator.SetBool("Butter", true);
            currentProjectile = projectile[1];
        }
        else
        {
            animator.SetBool("Butter", false);
            currentProjectile = projectile[0];
        }
    }

}
