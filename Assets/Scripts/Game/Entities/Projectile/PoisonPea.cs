using UnityEngine;

public class PoisonPea : FirePea
{
    protected override void BeforeHitEffect(BaseCharacter beHitObject)
    {
        if (BeBlockBuff(beHitObject))
            return;

        beHitObject.buffManager.AddBuff(BuffType.Poison, Shooter.GetComponent<BaseCharacter>());
    }

    protected override void AfterHitEffect(BaseCharacter beHitObject)
    {

    }
}
