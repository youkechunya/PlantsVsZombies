public class HotCabbage : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.HotLayers++;
        base.HitEvent(beHitObject);
    }
}
