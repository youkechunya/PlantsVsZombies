using UnityEngine;

public class HotCabbage : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.buffManager.AddBuff(BuffType.Heatstroke, Shooter.GetComponent<BaseCharacter>());
        base.HitEvent(beHitObject);
    }
}
