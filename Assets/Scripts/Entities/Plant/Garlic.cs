using UnityEngine;

public class Garlic : WallNut
{
    protected bool upgradeAdd;

    protected AttributeModifier damageUpgrade;

    protected override void Initialized()
    {
        damage.baseValue = 0;
        damageUpgrade = new(20, ModifierType.Add, gameObject);
        base.Initialized();
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        if (attacker != null && attacker.TryGetComponent(out BaseZombie zombie))
        {
            if (zombie is GargantuarZombie || zombie is ZamboniZombie)
            {
                base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
                return;
            }
        }
        damage = 15;
        base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
    }

    protected override void OnHealthChanged(GameObject attacker)
    {
        base.OnHealthChanged(attacker);

        if (attacker == null)
            return;

        if (!attacker.TryGetComponent(out BaseZombie zombie))
            return;

        zombie.GarlicChangeRow();
        if (Elite)
        {
            zombie.OnDebuffGetter += zombie.TryPoisoning;
            zombie.OnDebuffGetter?.Invoke(true);
        }
        else
        {
            zombie.TakeDamage(gameObject, (int)damage.GetValue(), transform.position, true, true);
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            if (upgradeAdd)
                return;
            upgradeAdd = true;
            damage.AddModifier(damageUpgrade);
            return;
        }
        if (upgradeCount == 0)
        {
            damage.RemoveModifier(damageUpgrade);
        }
        else if (upgradeCount == 1)
        {
            upgradeAdd = true;
            damage.AddModifier(damageUpgrade);
        }
    }
}
