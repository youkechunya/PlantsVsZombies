using UnityEngine;

public class CharredPlant : BasePlant
{
    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// ±¬Õ¨·¶Î§
    /// </summary>
    [SerializeField] protected float explodeRange;

    /// <summary>
    /// ±¬Õ¨Îï
    /// </summary>
    [SerializeField] protected GameObject explosive;
    /// <summary>
    /// ±¬Õ¨´¥·¢Æ÷
    /// </summary>
    [SerializeField] protected GameObject explosion;
    /// <summary>
    /// ±¬Õ¨ÉùÒô
    /// </summary>
    [SerializeField] protected AudioClip sound;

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

    protected override void OnDisable()
    {
        base.OnDisable();
        GetComponent<BeforePlace>().enabled = true;
    }

    protected virtual void Boom()
    {
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosion.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.radiance = radiance;
        boomConfig.enemyLayer = enemyLayer;
        boomConfig.isCharred = true;
        boomConfig.isJalapeno = false;
        boomConfig.damage = 1800;
        boomConfig.row = 10;
        boomConfig.BoomRadius = explodeRange;
        AudioManager.Instance.sfxPool.PlaySFX(sound.name);
        GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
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
