using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TwinSunFlower : SunFlower
{
    /// <summary>
    /// 光芒效果影响范围
    /// </summary>
    protected float effectRange = 1f;

    protected List<Collider2D> units = new();
    protected List<Collider2D> newUnits = new();

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        produceCount = 2;
    }

    protected override void UpdateAction()
    {
        base.UpdateAction();

        if (upgradeCount >= 1)
        {
            newUnits = Physics2D.OverlapCircleAll(transform.position, effectRange, Util.plantLayer).ToList();

            // 添加新加入的物体
            foreach (var coll in newUnits)
            {
                if (!units.Contains(coll))
                {
                    units.Add(coll);
                    if (coll.TryGetComponent(out BaseCharacter character))
                        character.radiance = true;
                }
            }

            List<Collider2D> temp = units.ToList();
            // 移除出范围的物体
            foreach (var coll in temp)
            {
                if (!newUnits.Contains(coll))
                {
                    units.Remove(coll);
                    if (coll.TryGetComponent(out BaseCharacter character))
                        character.radiance = false;
                }
            }
        }
    }

    protected override void PauseEvent()
    {
        RemoveAllEffect();
    }

    protected void RemoveAllEffect()
    {
        List<Collider2D> temp = units.ToList();
        // 移除出范围的物体
        foreach (var coll in temp)
        {
            units.Remove(coll);
            if (coll.TryGetComponent(out BaseCharacter character))
                character.radiance = false;
        }
    }

    public override void ReturnToPool()
    {
        RemoveAllEffect();
        base.ReturnToPool();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            produceCount = 8;
            return;
        }
        if (upgradeCount == 0)
        {
            produceCount = 2;
        }
        else if (upgradeCount == 1)
        {
            produceCount = 2;
        }
    }

}
