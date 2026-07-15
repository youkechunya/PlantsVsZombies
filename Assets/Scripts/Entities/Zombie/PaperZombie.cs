using UnityEngine;

public class PaperZombie : BaseZombie
{
    protected bool paperExist = true;

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        animator.SetBool("Angry", false);
        paperExist = true;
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
        animator.SetBool("Angry", true);
        masterSpeed.AddModifier(new AttributeModifier(3, ModifierType.Mutiple, null));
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

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
