using UnityEngine;

public class Garlic : WallNut
{
    protected bool upgradeAdd;

    protected AttributeModifier damageUpgrade;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        attack.baseValue = 0;
        damageUpgrade = new(20, ModifierType.Add, gameObject);
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (attacker != null && attacker.TryGetComponent(out BaseZombie zombie))
        {
            if (zombie is GargantuarZombie || zombie is ZamboniZombie)
            {
                base.TakeDamage(attacker, damage, hitPoint, damageType);
                return;
            }
        }
        damage = 15;
        base.TakeDamage(attacker, damage, hitPoint, damageType);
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
            zombie.buffManager.AddBuff(BuffType.Poison, this);
        }
        else
        {
            zombie.TakeDamage(gameObject, (int)attack.GetValue(), transform.position, DamageType.True);
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            if (upgradeAdd)
                return;
            upgradeAdd = true;
            attack.AddModifier(damageUpgrade);
            return;
        }
        if (upgradeCount == 0)
        {
            attack.RemoveModifier(damageUpgrade);
        }
        else if (upgradeCount == 1)
        {
            upgradeAdd = true;
            attack.AddModifier(damageUpgrade);
        }
    }
}
