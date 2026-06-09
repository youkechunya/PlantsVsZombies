using System.Collections.Generic;
using UnityEngine;

public class PinkFirePea : FirePea
{
    private int attackCount = 0;

    private HashSet<BaseCharacter> attackList = new();

    protected override  void OnEnable()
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
        if (attackCount < 5)
            return;
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
