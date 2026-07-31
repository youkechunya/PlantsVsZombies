using UnityEngine;

public class YetiZombie : BaseZombie
{
    float randomBackTime;
    float currentTime;
    bool isBack;

    protected override void Initialized()
    {
        isBack = false;
        randomBackTime = Random.Range(5f, 12f);
        currentTime = randomBackTime;
        base.Initialized();
        animator.SetBool("Moving", true);
    }

    protected override void Update()
    {
        base.Update();

        if (isBack)
            return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }

        isBack = true;
        transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }
}
