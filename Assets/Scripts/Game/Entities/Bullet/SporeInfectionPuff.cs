using UnityEngine;

public class SporeInfectionPuff : BaseBullet
{
    [SerializeField] protected BuffType sporeInfection;

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        beHitObject.buffManager.AddBuff(sporeInfection, beHitObject);
        base.HitEvent(beHitObject);
    }
}
