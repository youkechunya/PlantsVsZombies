using System.Collections.Generic;
using UnityEngine;

public class CactusProjectile : BaseProjectile
{
    public int attackableCount = 1;
    private int attackCount = 0;

    private readonly HashSet<BaseCharacter> attackList = new();

    private void OnEnable()
    {
        attackCount = 0;
        attackList.Clear();
    }

    protected override void HitEvent(BaseCharacter beHitObject)
    {
        if (attackList.Contains(beHitObject))
            return;

        attackList.Add(beHitObject);
        if (hitParticle != null)
        {
            GameObject hitParticle = ParticlePool.Instance.GetFromPool(this.hitParticle.name);
            if (hitParticle != null)
                hitParticle.transform.position = transform.position;
            else
            {
                hitParticle = ObjectPool.Instance.GetFromPool(this.hitParticle.name);
                hitParticle.transform.position = transform.position;
            }
            hitParticle.transform.localScale = Vector3.one * hitParticleScale;
        }
        int randomSound = Random.Range(0, soundClips.Length);
        AudioManager.Instance.sfxPool.PlaySFX(soundClips[randomSound].name);
        beHitObject.TakeDamage(shooter, damage, transform.position);
        attackCount++;
        if (attackCount < attackableCount)
            return;
        GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);
    }
}
