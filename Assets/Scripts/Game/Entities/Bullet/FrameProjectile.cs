using UnityEngine;

public class FrameProjectile : BaseBullet
{
    protected float existTime = 1f;
    protected float currentTime = 0;
    protected bool attacking;

    protected override void OnEnable()
    {
        base.OnEnable();
        attacking = false;
        directedAttack = true;
    }

    protected override void Update()
    {
        if (attacking)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0)
                GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
        }
        base.Update();
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        if (!attacking)
        {
            attacking = true;
            currentTime = existTime;
        }
        int damage = DamageCalculator(beHitObject);
        beHitObject.TakeDamage(shooter, damage, transform.position, damageType);
        HitSpecialEffect(beHitObject);
    }
}
