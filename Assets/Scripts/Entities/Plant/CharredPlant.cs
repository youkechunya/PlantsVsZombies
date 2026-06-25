using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Serialization;

public class CharredPlant : BasePlant
{
    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange;
    protected HashSet<int> effectRows = new();

    /// <summary>
    /// 爆炸物
    /// </summary>
    [SerializeField] protected GameObject explosive;
    /// <summary>
    /// 爆炸触发器
    /// </summary>
    [FormerlySerializedAs("explosion")]
    [SerializeField] protected GameObject explosionTrigger;
    /// <summary>
    /// 爆炸声音
    /// </summary>
    [FormerlySerializedAs("sound")]
    [SerializeField] protected AudioClip explosionSound;

    /// <summary>
    /// 确定爆炸
    /// </summary>
    protected bool readyExplosion;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        explodeRange = baseExplodeRange;
        IsInvincible = true;
        readyExplosion = false;
    }

    protected virtual void Boom()
    {
        readyExplosion = true;
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explodeRange, gameObject, enemyLayer, effectRows, radiance: Radiance);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
        GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
        if (baseGroundPlant != null)
            baseGroundPlant.RemoveFromBaseGroundPlant();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void UpdateIdle() { }

    protected override void UpdateAction() { }

    /// <summary>
    /// 资历提升的特殊变化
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

    public override void InstantDead()
    {
        if (!readyExplosion)
        {
            Boom();
        }
    }
}
