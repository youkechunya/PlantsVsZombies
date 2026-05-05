using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiggerZombie : BaseZombie
{
    protected bool digging = true;

    protected override void Initialized()
    {
        base.Initialized();
        digging = true;
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 12f)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);

        if (digging)
        {
            if (transform.position.x > 2.7f)
                return;

            digging = false;
            animator.SetTrigger("Unearthed");
        }
        else
        {
            // 检查前方是否有敌人
            RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
            if (detectedTarget)
            {
                if (hit.collider == null)
                    return;
                target = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
        }
    }

    public void RotationMyself()
    {
        Vector3 transformRotate = transform.eulerAngles;
        transformRotate.y = (transformRotate.y + 180) % 360;
        transform.eulerAngles = transformRotate;
    }
}
