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
        BeforeHitEffect(beHitObject);
        base.HitEvent(beHitObject);
        AfterHitEffect(beHitObject);
    }

    protected virtual void BeforeHitEffect(BaseCharacter beHitObject)
    {

    }

    protected virtual void AfterHitEffect(BaseCharacter beHitObject)
    {
        beHitObject.CancelFrozenAndSlowed();
    }
}
