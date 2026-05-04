public class PoisonPea : FirePea
{
    protected override void SpecialCase(BaseCharacter beHitObject)
    {
        beHitObject.OnDebuffGetter += beHitObject.TryPoisoning;
        beHitObject.OnDebuffGetter?.Invoke(true);
    }
}
