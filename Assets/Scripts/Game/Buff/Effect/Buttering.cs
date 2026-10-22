using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Buttering")]
public class Buttering : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new SpeedChanger
        {
            deceleratedPercent = parameter.value,
            modifierType = parameter.modifierType
        };
    }

    private class SpeedChanger : IBuffEffect
    {
        public float deceleratedPercent;
        public ModifierType modifierType;

        private AttributeModifier deceleratedModifier;

        public void OnAdd(BaseBuff buff)
        {
            deceleratedModifier = new(deceleratedPercent, modifierType, null);
            buff.target.masterSpeed.AddModifier(deceleratedModifier);
            buff.target.UpdateSpeed();
            buff.target.BeButtering();
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.masterSpeed.RemoveModifier(deceleratedModifier);
            buff.target.UpdateSpeed();
            buff.target.RemoveButter();
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
