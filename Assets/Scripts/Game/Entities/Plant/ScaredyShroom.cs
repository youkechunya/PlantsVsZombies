using DG.Tweening;
using UnityEngine;

public class ScaredyShroom : StraightShotPlant
{
    protected override void Update()
    {
        base.Update();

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

}
