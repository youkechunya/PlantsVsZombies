public class FragilePea : BaseProjectile
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        base.HitEvent(beHitObject);
        beHitObject.Fragile = true;
    }
}
