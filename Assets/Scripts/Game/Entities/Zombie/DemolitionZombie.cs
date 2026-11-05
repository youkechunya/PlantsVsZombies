using System.Collections.Generic;
using UnityEngine;

public class DemolitionZombie : BaseZombie
{

    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange;

    /// <summary>
    /// 爆炸物
    /// </summary>
    [SerializeField] protected GameObject explosion;
    /// <summary>
    /// 爆炸触发器
    /// </summary>
    [SerializeField] protected GameObject explosionTrigger;
    /// <summary>
    /// 爆炸声音
    /// </summary>
    protected string explosionSound = "vdemdiea";
    protected string startSound = "vdemsea";

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        explodeRange = baseExplodeRange;
        animator.SetBool("Moving", true);
        AudioManager.Instance.sfxPool.PlaySFX(startSound);
        masterSpeed.AddModifier(new AttributeModifier(3, ModifierType.Mutiple, null));
    }

    protected override void DetectedEvent()
    {
        Explosion();
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected virtual void Explosion()
    {
        if (!gameObject.activeInHierarchy)
            return;
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(explosion.name);
        boomParticle.transform.position = transform.position;
        InitializedExplosion(DamageType.True, 100, explodeRange);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
        InstantDead(gameObject);
    }

    protected void InitializedExplosion(DamageType damageType, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(range, gameObject, enemyLayer, new HashSet<int> { -1 }, damage: damage, damageType: damageType, radiance: false, blockable: true);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        explodeRange *= 1.2f;
    }
}
