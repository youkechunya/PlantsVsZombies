using UnityEngine;

public class SnorkelZombie : BaseZombie
{
    [SerializeField] bool isJump = false;

    [SerializeField] protected LayerMask poolLayer;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        isJump = false;
        animator.SetBool("Moving", true);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > deadEdge)
        {
            Dead(null);
        }

        if (!isJump)
        {
            diving = false;
            // 检查前方是否有水池
            RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
            if (hit.collider != null)
            {
                isJump = true;
                inPool = true;
                diving = true;
                Jump();
            }
        }
        else
        {
            // 检查前方是否有敌人
            RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
            if (hit.collider != null && hit.collider.GetComponent<BaseCharacter>().Row == Row && !hit.collider.CompareTag("ZombieIgnore"))
            {
                diving = false;
                targetEnemy = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
            else
            {
                diving = true;
            }
        }
    }

    protected void EnterWaterSound() =>  AudioManager.Instance.sfxPool.PlaySFX("zombiesplash");

    public void Jump() => animator.SetTrigger("Jump");

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
