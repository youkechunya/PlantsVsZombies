public class SnowPeaShooter : PeaShooter
{
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            shootCount = 3;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            shootCount = 1;
            pea = projectile[0];
        }
        if (upgradeCount == 1)
        {
            shootCount = 3;
        }
    }
}
