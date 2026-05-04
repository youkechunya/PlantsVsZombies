public class DoublePeaShooter : PeaShooter
{
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            shootCount = 4;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            shootCount = 2;
            pea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            shootCount = 4;
        }
    }
}
