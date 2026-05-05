public class SeaShroom : PuffShroom
{
    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
            pea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }
}
