public class PeaShooter : StraightShotPlant
{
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
            currentProjectile = projectile[0];
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }
}