using UnityEngine;

public class SnorkleZombie : BaseZombie
{
    [SerializeField] bool isJump = false;

    [SerializeField] protected LayerMask poolLayer;

    protected override void Initialized()
    {
        base.Initialized();
        isJump = false;
        animator.SetBool("Moving", true);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 12f)
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);

        if (!isJump)
        {
            // 检查前方是否有水池
            RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
            if (hit.collider != null)
            {
                isJump = true;
                inPool = true;
                Jump();
            }
        }
        else
        {
            // 检查前方是否有敌人
            RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
            if (hit.collider != null && hit.collider.GetComponent<BaseCharacter>().row == row && !hit.collider.CompareTag("ZombieIgnore"))
            {
                target = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
        }
    }

    public void Jump() => animator.SetTrigger("Jump");

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
