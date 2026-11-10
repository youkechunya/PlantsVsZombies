using System.Collections.Generic;
using UnityEngine;

public class JackboxZombie : BaseZombie
{
    /// <summary>
    /// 早爆(1)还是晚爆(2)
    /// </summary>
    protected int explosionIndex;
    /// <summary>
    /// 爆炸时间
    /// </summary>
    public float explosionTime;
    // 额外适配值（因为出场位置的问题，必须在原版基础上加点适配值，不然还没进场就爆了）
    private readonly float adjustedValue = 4f;

    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange;
    protected float hugeExplodeRange = 3.25f;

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
    protected string explosionSound = "explosion";
    /// <summary>
    /// 惊吓声音
    /// </summary>
    protected string[] surpriseSound = new string[2] { "jack_surprise", "jack_surprise2" };
    protected string startSound = "jackinthebox";

    [SerializeField] protected bool hasBox;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        explodeRange = baseExplodeRange;
        animator.SetBool("Moving", true);
        hasBox = true;
        int lostBoxLayer = animator.GetLayerIndex("LostBox");
        animator.SetLayerWeight(lostBoxLayer, 0);
        OnIronItemLost += OnBoxLost;
        float randomExplosioonIndex = Random.Range(0.0f, 100.0f);
        if (randomExplosioonIndex <= 75.0f)
            explosionIndex = 2;
        else
            explosionIndex = 1;

        if (explosionIndex == 1)
            explosionTime = Random.Range(4.4f, 7.54f);
        else
            explosionTime = Random.Range(13.22f, 22.68f);
        explosionTime += adjustedValue;
        AudioManager.Instance.sfxPool.PlaySFX(startSound);
    }

    protected override void Update()
    {
        base.Update();

        if (!hasBox)
            return;

        if (buffManager.ExistBuff(BuffType.Frozen) || buffManager.ExistBuff(BuffType.Buttering))
            return;

        if (explosionTime > 0)
        {
            explosionTime -= Time.deltaTime;
            return;
        }
        animator.SetTrigger("Explosion");
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    public override void ReturnToPool()
    {
        OnIronItemLost -= OnBoxLost;
        base.ReturnToPool();
    }

    protected virtual void Explosion()
    {
        if (!gameObject.activeInHierarchy)
            return;
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ObjectPool.Instance.GetFromPool(explosion.name);
        boomParticle.transform.position = transform.position;
        InitializedExplosion(DamageType.True, 999999, explodeRange);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
        if (upgradeCount == 1)
        {
            InitializedExplosion(DamageType.Physics, 50, hugeExplodeRange);
        }
        else if (Elite)
        {
            InitializedExplosion(DamageType.Physics, 100, hugeExplodeRange);
        }
        InstantDead(gameObject);
    }

    protected void InitializedExplosion(DamageType damageType, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(range, gameObject, enemyLayer, new HashSet<int> { -1 }, damage: damage, damageType: damageType, radiance: false, blockable: true);
    }

    protected void Surprise()
    {
        int random = Random.Range(0, surpriseSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(surpriseSound[random]);
    }

    protected override void ProperityUpgrade()
    {
        base.ProperityUpgrade();
        explodeRange *= 1.2f;
    }

    private void OnBoxLost()
    {
        hasBox = false;
        int lostBoxLayer = animator.GetLayerIndex("LostBox");
        animator.SetLayerWeight(lostBoxLayer, 1);
    }
}
