using UnityEngine;

public class FirePea : BaseProjectile
{
    float rotation = 0;

    protected override void OnEnable()
    {
        base.OnEnable();
        hitParticleScale = 0.3f;
        rotation = 0;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected override void Update()
    {
        base.Update();
        rotation += Time.deltaTime * 200;
        transform.rotation = Quaternion.Euler(0, 0, rotation);
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        base.HitEvent(beHitObject);
        SpecialCase(beHitObject);
    }

    protected virtual void SpecialCase(BaseCharacter beHitObject)
    {
        beHitObject.CancelFrozenAndSlowed();
    }
}
