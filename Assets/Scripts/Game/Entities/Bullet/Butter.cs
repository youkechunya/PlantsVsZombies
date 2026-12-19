public class Butter : Cabbage
{
    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.buffManager.AddBuff(BuffType.Buttering, Shooter.GetComponent<BaseCharacter>());
        base.HitEvent(beHitObject);
    }
}
