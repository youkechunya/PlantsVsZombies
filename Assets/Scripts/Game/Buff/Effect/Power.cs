using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Power")]
public class Power : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new DamageMultipleModifier()
        {
            multipleValue = parameter.value,
            modifierType = parameter.modifierType
        };
    }

    private class DamageMultipleModifier : IBuffEffect
    {
        public float multipleValue;
        public ModifierType modifierType;

        private AttributeModifier modifier;

        public void OnAdd(BaseBuff buff)
        {
            modifier = new AttributeModifier(multipleValue, modifierType,
                buff.caster == null ? null : buff.caster.gameObject);
            buff.target.damageMultiplier.AddModifier(modifier);
            buff.target.GetPowerBuff();
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.damageMultiplier.RemoveModifier(modifier);
            buff.target.LostPowerBuff();
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
