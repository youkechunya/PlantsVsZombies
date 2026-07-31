public class HotCabbage : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.HeatStrokeLayers++;
        base.HitEvent(beHitObject);
    }
}
