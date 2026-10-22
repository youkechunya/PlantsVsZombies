using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Fear")]
public class Fear : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new AttackChanger()
        {
            percent = parameter.value,
            modifierType = parameter.modifierType,
        };
    }

    private class AttackChanger : IBuffEffect
    {
        public float percent;
        public ModifierType modifierType;

        private AttributeModifier modifier;

        public void OnAdd(BaseBuff buff)
        {
            modifier = new(percent, modifierType, buff.caster.gameObject);
            buff.target.attack.AddModifier(modifier);
            buff.target.Fear = true;
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.attack.RemoveModifier(modifier);
            buff.target.Fear = false;
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
