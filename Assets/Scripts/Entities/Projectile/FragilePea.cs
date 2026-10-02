using UnityEngine;

public class FragilePea : BaseProjectile
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        base.HitEvent(beHitObject);
        beHitObject.buffManager.AddBuff(BuffType.Fragile, Shooter.GetComponent<BaseCharacter>());
    }
}
