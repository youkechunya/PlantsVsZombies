using UnityEngine;

public class PuffShroom : PeaShooter
{
    private BaseShroom shroom;

    protected override void Awake()
    {
        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
        {
            Debug.LogError("铸币又忘了加脚本啦！");
            return;
        }
        base.Awake();
    }

    protected override void Update()
    {
        if (shroom.IsSleeping)
            return;

        base.Update();
        if (shootCompleted)
            shootDuration -= Time.deltaTime;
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
