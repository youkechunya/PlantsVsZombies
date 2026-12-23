using System.Collections.Generic;

public class StarProjectile : BaseBullet
{
    private readonly HashSet<BaseCharacter> attackList = new();

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        attackList.Clear();
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        int damage = DamageCalculator(beHitObject);
        beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Physics);
        HitSpecialEffect(beHitObject);
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
