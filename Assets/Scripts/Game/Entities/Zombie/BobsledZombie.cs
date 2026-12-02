public class BobsledZombie : BaseZombie
{
    private int pushingCount = 0;

    public Bobsled bobsled;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        pushingCount = 0;
    }

    public void LostBobsled()
    {
        animator.SetTrigger("LostBobsled");
        UpdateSortingLayer();
    }

    public void JumpToCart()
    {
        if (pushingCount == 2)
        {
            animator.SetTrigger("Jump");
            if (bobsled != null)
                bobsled.bePushing = false;
            sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 6;
        }
        pushingCount++;
    }
}
