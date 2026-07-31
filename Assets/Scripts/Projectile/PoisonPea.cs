public class PoisonPea : FirePea
{
    protected override void BeforeHitEffect(BaseCharacter beHitObject)
    {
        beHitObject.OnDebuffGetter += beHitObject.TryPoisoning;
    }
}
