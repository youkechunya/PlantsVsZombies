using UnityEngine;

public class FragilePea : BaseBullet
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        base.HitEvent(beHitObject);
        beHitObject.buffManager.AddBuff(BuffType.Fragile, Shooter.GetComponent<BaseCharacter>());
    }
}
