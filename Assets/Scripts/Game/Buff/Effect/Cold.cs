using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Cold")]
public class Cold : BuffEffectAsset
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
            if (buff.caster == null || buff.target == null)
                return;

            if (deceleratedPercent < 1)
            {
                if (deceleratedPercent <= 0.01f)
                {
                    buff.target.Frozen();
                    AudioManager.Instance.sfxPool.PlaySFX("frozen");
                }
                buff.target.buffManager.RemoveBuff(BuffType.Heatstroke);
            }
            deceleratedModifier = new(deceleratedPercent, modifierType, buff.caster.gameObject);
            buff.target.masterSpeed.AddModifier(deceleratedModifier);
            buff.target.UpdateSpeed();
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.masterSpeed.RemoveModifier(deceleratedModifier);
            buff.target.UpdateSpeed();

            if (deceleratedPercent <= 0.01f)
                buff.target.MeltFrozen(buff.caster);
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
