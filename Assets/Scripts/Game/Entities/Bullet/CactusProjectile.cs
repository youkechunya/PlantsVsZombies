using System.Collections.Generic;

public class CactusProjectile : BaseBullet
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

        int damage = DamageCalculator(beHitObject);
        attackList.Add(beHitObject);
        HitSpecialEffect(beHitObject);
        if (spike && beHitObject is ZamboniZombie)
            beHitObject.TakeDamage(shooter, beHitObject.Health, transform.position, DamageType.Physics);
        else
            beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
        attackCount++;
        if (attackCount < attackableCount)
            return;
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
