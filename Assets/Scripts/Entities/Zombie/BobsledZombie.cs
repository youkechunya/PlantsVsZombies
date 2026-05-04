using UnityEngine;
using UnityEngine.Rendering;

public class BobsledZombie : BaseZombie
{
    [SerializeField] private Sprite pushingInnerHand;
    [SerializeField] private Sprite pushingOuterHand;

    private bool pushing = true;
    private int pushingCount = 0;

    public Bobsled bobsled;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        pushing = true;
        pushingCount = 0;
    }

    public void LostBobsled()
    {
        animator.SetTrigger("LostBobsled");
        UpdateSortingLayer();
        pushing = false;
    }

    public void JumpToCart()
    {
        if (pushingCount == 2)
        {
            animator.SetTrigger("Jump");
            bobsled.bePushing = false;
            UpdateSortingLayer();
        }
        pushingCount++;
    }

    protected override void MovingAnimation()
    {
        if (pushing)
            UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, pushingOuterHand, innerUpperArmSprite, innerLowerArmSprite, pushingInnerHand);
        else
            base.MovingAnimation();
    }
}
