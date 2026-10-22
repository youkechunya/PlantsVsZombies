using DG.Tweening;
using UnityEngine;

public class ScaredyShroom : StraightShotPlant
{
    protected override void Update()
    {
        base.Update();

        if (Fear)
            return;

        if (Elite)
        {
            animator.SetBool("Scared", false);
            return;
        }


        Collider2D hit = Physics2D.OverlapCircle(transform.position, 1.2f, enemyLayer);
        if (hit != null)
        {
            animator.SetBool("Scared", true);
        }
        else
        {
            animator.SetBool("Scared", false);
        }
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
        }
        else if (upgradeCount == 1)
        {
            currentProjectile = projectile[1];
        }
    }

    protected override void FearEvent()
    {
        animator.SetBool("Scared", Fear);
    }
}
