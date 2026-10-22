using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Poison")]
public class Poison : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new PercentDamage()
        {
            percent = parameter.value,
            damageType = parameter.damageType
        };
    }

    /// <summary>
    /// 百分比伤害
    /// </summary>
    private class PercentDamage : IBuffEffect
    {
        /// <summary>
        /// 百分比
        /// </summary>
        public float percent;
        public DamageType damageType;

        public void OnAdd(BaseBuff buff)
        {

        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {

        }

        public void OnTick(BaseBuff buff)
        {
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

            int damage = (int)(buff.target.maxHealth.GetValue() * percent);

            buff.target.TakeDamage(buff.caster != null ? buff.caster.gameObject : null,
                damage,
                buff.target.transform.position,
                damageType);
        }
    }
}
