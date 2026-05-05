public class SnowPeaShooter : PeaShooter
{
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 3;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
            pea = projectile[0];
        }
        if (upgradeCount == 1)
        {
            ShootCount = 3;
        }
    }
}
