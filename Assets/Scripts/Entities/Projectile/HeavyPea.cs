public class HeavyPea : BaseProjectile
{
    protected override int DamageCalculator(DamageableObject damageableObject)
    {
        int resultDamage = baseDamage;
        if (!Shooter.TryGetComponent<HeavyAttackTracker>(out var tracker))
            return resultDamage;
        resultDamage = baseDamage + (10 * tracker.attackCount);
        tracker.AttackEvent();
        return resultDamage;
    }
}
