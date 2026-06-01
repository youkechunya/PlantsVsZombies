public class Butter : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.Buttering = true;
        base.HitEvent(beHitObject);
    }
}
