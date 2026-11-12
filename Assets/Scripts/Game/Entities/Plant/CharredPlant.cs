using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CharredPlant : BasePlant, IAttackableCharacter
{
    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange;
    public float ExplodeRange
    {
        get { return explodeRange; }
        set { explodeRange = value; }
    }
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
    protected string explosionSound;

    [SerializeField] protected int damage = 1800;

    /// <summary>
    /// 确定爆炸
    /// </summary>
    protected bool readyExplosion;

    [field: SerializeField]
    public DamageModifier DamageModifier { get; set; }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        explodeRange = baseExplodeRange;
        IsInvincible = true;
        readyExplosion = false;
        explosionSound = "cherrybomb";
    }

    protected virtual void Boom()
    {
        readyExplosion = true;
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(explosive.name);
        boomParticle.transform.position = transform.position;
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explodeRange, gameObject, enemyLayer, effectRows, radiance: false, damage: damage);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        RemoveFromField();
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

    protected override void Dead(GameObject attacker)
    {
        if (!readyExplosion)
        {
            Boom();
        }
    }

    public override void InstantDead(GameObject attacker)
    {
        if (!readyExplosion)
        {
            Boom();
        }
    }
}
