using UnityEngine;

public class BalloonZombie : BaseZombie
{
    public bool flying;
    [SerializeField] protected LayerMask poolLayer;

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        flyable = true;
        flying = true;
        slowable = true;
        frozenable = false;
        AudioManager.Instance.sfxPool.PlaySFX("ballooninflate");
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        OnArmorBreak += BreakArmor;
    }

    protected override void OnDisable()
    {
        OnArmorBreak -= BreakArmor;
        base.OnDisable();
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
        flyable = false;
        AudioManager.Instance.sfxPool.PlaySFX("balloon_pop");
        slowable = true;
        frozenable = true;
        RaycastHit2D checkPool = Physics2D.Raycast(detectedPoint.position + new Vector3(0, -0.2f, 0), -transform.right, 9f, poolLayer);
        if (checkPool.collider != null)
            InstantDead();
        else
            animator.SetTrigger("Popped");
    }

}
