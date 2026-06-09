using System.Collections.Generic;
using UnityEngine;

public class CactusProjectile : BaseProjectile
{
    public int attackableCount = 1;
    private int attackCount = 0;

    private readonly HashSet<BaseCharacter> attackList = new();

    protected override void OnEnable()
    {
        base.OnEnable();
        attackCount = 0;
        attackList.Clear();
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        if (attackList.Contains(beHitObject))
            return;

        attackList.Add(beHitObject);
        HitSpecialEffect();
        beHitObject.TakeDamage(shooter, damage, transform.position);
        attackCount++;
        if (attackCount < attackableCount)
            return;
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
