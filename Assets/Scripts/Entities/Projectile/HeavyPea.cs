public class HeavyPea : BaseProjectile
{
    protected override void DamageCalculator()
    {
        PeaShooter shooter = Shooter.GetComponent<PeaShooter>();
        damage = baseDamage + (10 * shooter.attackCount);
        shooter.AttackEvent();
    }
}
