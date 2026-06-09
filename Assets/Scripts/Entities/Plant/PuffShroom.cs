using UnityEngine;

public class PuffShroom : PeaShooter
{
    private BaseShroom shroom;

    protected override void OnEnable()
    {
        base.OnEnable();
        shootSpeed = 1.0f;
        currentProjectile = projectile[0];
        detectedRange = baseDetectedRange;

        shroom = GetComponent<BaseShroom>();
        if (shroom == null)
        {
            Debug.LogError("铸币又忘了加脚本啦！");
            return;
        }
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
