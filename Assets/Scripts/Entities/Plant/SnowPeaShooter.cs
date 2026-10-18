public class SnowPeaShooter : StraightShotPlant
{
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 3;
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
            currentProjectile = projectile[0];
        }
        if (upgradeCount == 1)
        {
            ShootCount = 3;
        }
    }
}
