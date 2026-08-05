using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Fragile")]
public class Fragile : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new FragileUpdater();
    }

    private class FragileUpdater : IBuffEffect
    {
        public void OnAdd(BaseBuff buff)
        {
            buff.target.fragile = true;
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {
            buff.target.fragile = false;
        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
