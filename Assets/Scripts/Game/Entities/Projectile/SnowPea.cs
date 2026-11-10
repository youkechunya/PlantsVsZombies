using UnityEngine;

public class SnowPea : BaseProjectile
{
    public bool canFrozen;

    protected override void OnEnable()
    {
        base.OnEnable();
        AudioManager.Instance.sfxPool.PlaySFX("snow_pea_sparkles");
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        if (BeBlockBuff(beHitObject))
        {
            base.HitEvent(beHitObject);
            return;
        }
        if (canFrozen)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= 10f)
            {
                beHitObject.buffManager.AddBuff(BuffType.Frozen, Shooter.GetComponent<BaseCharacter>());
            }
            else
            {
                beHitObject.buffManager.AddBuff(BuffType.Cold, Shooter.GetComponent<BaseCharacter>());
            }
        }
        else
        {
            beHitObject.buffManager.AddBuff(BuffType.Cold, Shooter.GetComponent<BaseCharacter>());
        }
        base.HitEvent(beHitObject);
    }
}
