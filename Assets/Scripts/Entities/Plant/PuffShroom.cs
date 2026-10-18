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

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            detectedRange = 8f;
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            detectedRange = baseDetectedRange;
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            detectedRange = 8f;
        }
    }
}
