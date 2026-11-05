using UnityEngine;

public class DolphinriderZombie : PolevaulterZombie
{
    [SerializeField] private LayerMask poolLayer;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        AudioManager.Instance.sfxPool.PlaySFX("dolphin_appears");
        jumpSoundName = "dolphin_before_jumping";
    }

    protected override void UpdateWalking()
    {
        RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, 0.1f, poolLayer);
        // 如果前方有水池
        if (hit.collider != null)
        {
            inPool = true;
            animator.SetBool("Swimming", true);
        }
        // 如果前方无水池
        else
        {
            inPool = false;
            animator.SetBool("Swimming", false);
            return;
        }

        if (inPool)
            base.UpdateWalking();
    }

    public void JumpBlock()
    {
        transform.position += new Vector3(1.2f, 0, 0);
    }


    protected override void DeadEvent()
    {
        base.DeadEvent();
        if (!isJump)
        {
            transform.position += new Vector3(1f, 0);
        }
    }
}
