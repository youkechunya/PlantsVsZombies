using UnityEngine;

public class ImpZombie : BaseZombie
{
    public GargantuarZombie gargantuar;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        flying = false;
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        if (gargantuar != null && gargantuar.gameObject.activeInHierarchy)
            gargantuar.Frenzied();
    }

    public void Laugh()
    {
        int random = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"imp{random}");
        flying = true;
    }

    public void EndFly() => flying = false;

    public void BeThrowed() => animator.SetTrigger("BeThrowed");
}
