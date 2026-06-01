using UnityEngine;

public class Cornpult : Pult
{
    protected float butterPercent = 25f;
    protected float cobPercent = 0f;

    protected bool nextBulletReady = false;

    protected override void UpdateAction()
    {
        if (shootDuration <= 0 && !nextBulletReady)
        {
            RandomBullet();
        }
        base.UpdateAction();
    }

    protected override void UpdateIdle()
    {
        if (shootDuration <= 0 && !nextBulletReady)
        {
            RandomBullet();
        }
        base.UpdateIdle();
    }

    public override void Attack()
    {
        base.Attack();
        nextBulletReady = false;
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
        nextBulletReady = true;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            cobPercent = 5f;
            butterPercent = 100f;
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            butterPercent = 25f;
            cobPercent = 0f;
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            butterPercent = 100f;
            cobPercent = 1f;
            currentProjectile = projectile[1];
        }
    }
}
