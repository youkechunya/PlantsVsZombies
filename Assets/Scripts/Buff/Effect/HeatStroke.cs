using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/HeatStroke")]
public class HeatStroke : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new LayerDamage
        {
            damage = (int)parameter.value,
            damageType = parameter.damageType
        };
    }

    private class LayerDamage : IBuffEffect
    {
        public int damage;
        public DamageType damageType;

        public void OnAdd(BaseBuff buff)
        {

        }

        public void OnLayerIncrease(BaseBuff buff)
        {
            if (buff.Layer < 5)
                return;
            else if (buff.Layer <= 10)
                buff.buffData.tickInterval = 0.25f;
            else if (buff.Layer <= 20)
                buff.buffData.tickInterval = 0.1f;
            else
                buff.buffData.tickInterval = Time.deltaTime;
        }

        public void OnRemove(BaseBuff buff)
        {

        }

        public void OnTick(BaseBuff buff)
        {
            if (buff.Layer < 5)
                return;
            if (buff == null)
            {
                Debug.LogWarning("[Poison] 警告：Poison 传入的 Buff 为空！");
                return;
            }
            if (buff.target == null)
            {
                Debug.LogWarning("[Poison] 警告：Poison 传入的 Buff.target 为空！");
                return;
            }

            buff.target.TakeDamage(buff.caster != null ? buff.caster.gameObject : null,
                damage,
                buff.target.transform.position,
                damageType);
        }
    }
}
