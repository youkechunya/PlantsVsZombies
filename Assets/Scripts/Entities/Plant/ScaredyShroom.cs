using UnityEngine;

public class ScaredyShroom : PeaShooter
{
    protected override void Update()
    {
        base.Update();
        if (Elite)
            return;

        if (Fear)
            return;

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
            pea = projectile[1];
            return;
        }

        if (upgradeCount == 0)
        {
            pea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            pea = projectile[1];
        }
    }

    //public override void ShootCompleted()
    //{
    //    if (!Elite)
    //    {
    //        ReturnIdle();
    //    }
    //    else
    //    {
    //        // 检测前方是否有僵尸
    //        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, detectedRange, enemyLayer);
    //        if (hit.collider == null)
    //        {
    //            ReturnIdle();
    //        }
    //    }
    //}

    private void ReturnIdle()
    {
        shootCompleted = true;
        animator.SetBool("Action", false);
        ChangeState(PlantState.Idle);
    }

    protected override void OnFear()
    {
        animator.SetBool("Scared", true);
    }

    protected override void OnFearRelief()
    {
        animator.SetBool("Scared", false);
    }
}
