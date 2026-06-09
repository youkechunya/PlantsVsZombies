public class DoublePeaShooter : PeaShooter
{
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 4;
            currentProjectile = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 2;
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 4;
        }
    }
}
