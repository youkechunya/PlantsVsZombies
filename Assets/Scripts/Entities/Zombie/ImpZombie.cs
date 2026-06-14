using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImpZombie : BaseZombie
{
    public GargantuarZombie gargantuar;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        if (gargantuar != null && gargantuar.gameObject.activeInHierarchy)
            gargantuar.Frenzied();
    }

    public void Moving() => animator.SetBool("Moving", true);

    public void Laugh()
    {
        int random = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX($"imp{random}");
    }
}
