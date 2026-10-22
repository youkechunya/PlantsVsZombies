using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/Bewitched")]
public class Bewitched : BuffEffectAsset
{
    public override IBuffEffect CreateInstance(BuffEffectParam parameter)
    {
        return new Betrayal();
    }

    private class Betrayal : IBuffEffect
    {
        public void OnAdd(BaseBuff buff)
        {
            buff.target.Betrayal();
        }

        public void OnLayerIncrease(BaseBuff buff)
        {

        }

        public void OnRemove(BaseBuff buff)
        {

        }

        public void OnTick(BaseBuff buff)
        {

        }
    }
}
