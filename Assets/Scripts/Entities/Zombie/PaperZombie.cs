using UnityEngine;

public class PaperZombie : BaseZombie
{
    [SerializeField] protected Sprite angryHead;
    [SerializeField] protected Sprite pickPaperHand;

    [SerializeField] protected SpriteRenderer head;
    [SerializeField] protected GameObject leftEye;
    [SerializeField] protected GameObject rightEye;

    protected bool paperExist = true;

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        paperExist = true;
        head.sprite = headSprite;
        leftEye.SetActive(true);
        rightEye.SetActive(true);
        OnArmorBreak += BreakPaper;
    }

    protected override void OnDisable()
    {
        OnArmorBreak -= BreakPaper;
    }

    private void LossPaper() => animator.SetTrigger("LossPaperTrigger");

    private void BreakPaper()
    {
        if (!paperExist)
            return;

        paperExist = false;
        AudioManager.Instance.sfxPool.PlaySFX("newspaper_rip");
        LossPaper();
    }

    public void Angry()
    {
        head.sprite = angryHead;
        leftEye.SetActive(false);
        rightEye.SetActive(false);
        masterSpeed *= 3f;
        UpdateBuffStatus();

        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"newspaper_rarrgh{randomSound}");

        if (!Elite)
            return;

        BasePlant[] plants = FindObjectsOfType<BasePlant>();
        foreach (var plant in plants)
        {
            plant.fearDuration = 12.0f;
            plant.Fear = true;
        }
    }

    protected override void AttackingAnimation() => MovingAnimation();

    protected override void MovingAnimation()
    {
        if (paperExist)
            UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, pickPaperHand, innerUpperArmSprite, innerLowerArmSprite, null);
        else
            UpdateArmSprite(outerUpperArmSprite, outerLowerArmSprite, outerHandSprite, innerUpperArmSprite, innerLowerArmSprite, innerHandSprite);
    }

    protected override void MovingLostArmAnimation()
    {
        UpdateArmSprite(lossArmSprite, null, null, innerUpperArmSprite, innerLowerArmSprite, innerHandSprite);
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
