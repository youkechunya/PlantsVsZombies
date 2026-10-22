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
            ShootCount = 2;
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
            currentProjectile = projectile[0];
        }
    }
}
