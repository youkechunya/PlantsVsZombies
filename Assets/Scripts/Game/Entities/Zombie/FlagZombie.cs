using System.Collections.Generic;
using UnityEngine;

public class FlagZombie : RegularZombie
{
    protected HashSet<BaseCharacter> buffGetter = new();

    private float scanTimer;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        buffGetter.Clear(); 
    }
    protected override void UpdateEvent()
    {
        if (IsDead)
            return;

        base.UpdateEvent();

        scanTimer -= Time.deltaTime;
        if (scanTimer > 0f)
            return;
        scanTimer = 0.5f;

        if (ZombieSpawner.Instance == null)
            return;

        buffGetter.RemoveWhere(z => z == null || !z.gameObject.activeInHierarchy);

        foreach (var kv in ZombieSpawner.Instance.zombieList)
        {
            GameObject obj = kv.Value;
            if (obj == null || !obj.activeInHierarchy)
                continue;

            if (!obj.TryGetComponent(out BaseZombie zombie))
                continue;

            if (zombie == this) continue;
            if (zombie.BelongMap != BelongMap) continue;
            if (zombie.IsDead) continue;

            buffGetter.Add(zombie);
        }

        foreach (var getter in buffGetter)
        {
            getter.buffManager.AddBuff(BuffType.FlagZombieCheer, this);
            getter.buffManager.AddBuff(BuffType.FlagZombieDefence, this);
        }
    }

    public override void InstantDead(GameObject caster)
    {
        ClearBuff();
        base.InstantDead(caster);
    }

    protected override void DeadEvent()
    {
        base.DeadEvent();
        ClearBuff();
    }

    private void ClearBuff()
    {
        foreach (var getter in buffGetter)
        {
            if (getter == null)
                continue;

            getter.buffManager.RemoveBuff(BuffType.FlagZombieCheer);
            getter.buffManager.RemoveBuff(BuffType.FlagZombieDefence);
        }
        buffGetter.Clear();
    }
}
