using UnityEngine;

public class AloneCherryBomb : CharredPlant
{
    protected int spawnSunValue = 25;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        IsInvincible = false;
    }

    protected override void Boom()
    {
        effectRows = new System.Collections.Generic.HashSet<int> { row };
        base.Boom();
        var colls = new Collider2D[32];
        int hitCount = Physics2D.OverlapCircleNonAlloc(transform.position, explodeRange, colls);
        Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, spawnSunValue * hitCount);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            spawnSunValue = 75;
            damage = 900;
            return;
        }
        if (upgradeCount == 0)
        {
            spawnSunValue = 25;
            damage = 500;
        }
        else if (upgradeCount == 1)
        {
            spawnSunValue = 50;
        }
    }

}
