using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Lock")]
public class Lock : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new ReduceDefense()
        {
            deceleratedPercent = parameter.value,
            modifierType = parameter.modifierType,
        };
    }

    private class ReduceDefense : IBuffEffect
    {
        public float deceleratedPercent;
        public ModifierType modifierType;

        private AttributeModifier deceleratedModifier;

        public void OnAdd(BaseBuff buff)
        {
            deceleratedModifier = new(deceleratedPercent, modifierType, null);
            buff.target.defense.AddModifier(deceleratedModifier);
            if (deceleratedPercent < 0)
                buff.target.BeLocked();
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.defense.RemoveModifier(deceleratedModifier);
            if (deceleratedPercent < 0)
                buff.target.CancelLocked();
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
