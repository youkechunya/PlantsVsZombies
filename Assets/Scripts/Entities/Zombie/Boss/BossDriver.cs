using UnityEngine;

public class BossDriver : BaseZombie
{
    protected float actionDuration = 4f;
    protected float currentTime = 0f;

    protected override void WaitingEvent()
    {

    }

    protected override void UpdateEvent()
    {
        if (WaitingStart || IsDead)
            return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        Action();
        currentTime = actionDuration;
    }

    protected void Action()
    {

    }

    protected void ResetState()
    {
        animator.SetBool("SpawnZombie", false);
        animator.SetBool("Trample", false);
        animator.SetBool("Bungi", false);
    }
}
