using System.Collections.Generic;

public class PinkFirePea : FirePea
{
    private int attackCount = 0;

    private readonly HashSet<BaseCharacter> attackList = new();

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
        int damage = DamageCalculator(beHitObject);
        beHitObject.TakeDamage(shooter, damage, transform.position, DamageType.Penetrate);
        attackCount++;
        if (attackCount < 5)
            return;
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
