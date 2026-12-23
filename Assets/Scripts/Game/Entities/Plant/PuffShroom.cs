using UnityEngine;

public class PuffShroom : StraightShotPlant
{
    protected BaseShroom shroom;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
            return;
    }

    protected override void Update()
    {
        if (shroom != null && shroom.IsSleeping)
            return;

        base.Update();
        if (ShootCompleted)
            ShootDuration -= Time.deltaTime;
    }

}
