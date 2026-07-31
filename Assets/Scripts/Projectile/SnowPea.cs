using UnityEngine;

public class SnowPea : BaseProjectile
{
    public bool canFrozen;

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        if (canFrozen)
        {
            if (!beHitObject.Frozen)
            {
                float random = Random.Range(0.0f, 100.0f);
                if (random <= 10f)
                {
                    beHitObject.OnDebuffGetter += beHitObject.TryFrozen;
                }
                else
                {
                    beHitObject.OnDebuffGetter += beHitObject.TrySlowed;
                }
            }
            else
            {
                beHitObject.OnDebuffGetter += beHitObject.TrySlowed;
            }
        }
        else
        {
            beHitObject.OnDebuffGetter += beHitObject.TrySlowed;
        }
        base.HitEvent(beHitObject);
    }
}
