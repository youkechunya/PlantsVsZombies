public class AloneCherryBomb : CharredPlant
{
    protected int spawnSunValue = 50;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        IsInvincible = false;
    }

    protected override void Boom()
    {
        effectRows = new System.Collections.Generic.HashSet<int> { row };
        base.Boom();
        Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, 50);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            spawnSunValue = 150;
            damage = 900;
            return;
        }
        if (upgradeCount == 0)
        {
            spawnSunValue = 50;
            damage = 500;
        }
        else if (upgradeCount == 1)
        {
            spawnSunValue = 75;
        }
    }

}
