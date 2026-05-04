public class SeaShroom : PuffShroom
{
    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            shootCount = 2;
            pea = projectile[1];
            return;
        }
        if (upgradeCount == 0)
        {
            shootCount = 1;
            pea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            shootCount = 2;
        }
    }
}
