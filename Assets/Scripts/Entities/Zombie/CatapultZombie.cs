public class CatapultZombie : BaseZombie
{
    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        animator.SetBool("Moving", true);
    }

    protected override void UpdateWalking()
    {
        base.UpdateWalking();
    }
}
