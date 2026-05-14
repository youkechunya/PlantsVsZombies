using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YetiZombie : BaseZombie
{
    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        animator.SetBool("Moving", true);
    }
}
