using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CharredPlant : BasePlant
{
    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// ±¬Õ¨·¶Î§
    /// </summary>
    [SerializeField] protected float explodeRange;
    protected HashSet<int> effectRows = new();

    /// <summary>
    /// ±¬Õ¨Îï
    /// </summary>
    [SerializeField] protected GameObject explosive;
    /// <summary>
    /// ±¬Õ¨´¥·¢Æ÷
    /// </summary>
    [FormerlySerializedAs("explosion")]
    [SerializeField] protected GameObject explosionTrigger;
    /// <summary>
    /// ±¬Õ¨ÉùÒô
    /// </summary>
    [FormerlySerializedAs("sound")]
    [SerializeField] protected AudioClip explosionSound;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        explodeRange = baseExplodeRange;
        IsInvincible = true;
    }

    protected virtual void Boom()
    {
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.radiance = radiance;
        boomConfig.enemyLayer = enemyLayer;
        boomConfig.isCharred = true;
        boomConfig.isJalapeno = false;
        boomConfig.damage = 1800;
        boomConfig.effectRows = effectRows;
        boomConfig.BoomRadius = explodeRange;
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
        GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void UpdateIdle() { }

    protected override void UpdateAction() { }

    /// <summary>
    /// ×ÊÀúÌáÉýµÄÌØÊâ±ä»¯
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            explodeRange = 1.8f;
            return;
        }
        if (upgradeCount == 0)
        {
            explodeRange = baseExplodeRange;
        }
        else if (upgradeCount == 1)
        {
            explodeRange = 1.8f;
        }
    }
}
