using UnityEngine;

public class PaperZombie : BaseZombie
{
    protected bool paperExist = true;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        animator.SetBool("Angry", false);
        paperExist = true;
        OnArmorBreak += BreakPaper;
    }

    public override void ReturnToPool()
    {
        OnArmorBreak -= BreakPaper;
        base.ReturnToPool();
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
        animator.SetBool("Angry", true);
        masterSpeed.AddModifier(new AttributeModifier(3, ModifierType.Mutiple, null));
        UpdateSpeed();

        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"newspaper_rarrgh{randomSound}");

        if (!Elite)
            return;

        BasePlant[] plants = FindObjectsOfType<BasePlant>();
        foreach (var plant in plants)
        {
            plant.buffManager.AddBuff(BuffType.LongFear, this);
        }
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
