using UnityEngine;

public class BalloonZombie : BaseZombie
{
    [SerializeField] protected LayerMask poolLayer;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        flying = true;
        AudioManager.Instance.sfxPool.PlaySFX("ballooninflate");
        OnArmorBreak += BreakArmor;
        animator.SetBool("Moving", true);
    }

    public override void ReturnToPool()
    {
        OnArmorBreak -= BreakArmor;
        base.ReturnToPool();
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void UpdateWalking()
    {
        if (flying)
            return;

        base.UpdateWalking();
    }

    private void BreakArmor()
    {
        if (IsDead) return;

        flying = false;
        AudioManager.Instance.sfxPool.PlaySFX("balloon_pop");
        RaycastHit2D checkPool = Physics2D.Raycast(detectedPoint.position + new Vector3(0, -0.2f, 0), -transform.right, 9f, poolLayer);
        if (checkPool.collider != null)
            InstantDead(checkPool.collider.gameObject);
        else
            animator.SetTrigger("Popped");
    }

}
