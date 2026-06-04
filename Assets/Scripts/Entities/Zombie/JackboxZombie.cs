using UnityEngine;

public class JackboxZombie : BaseZombie
{
    /// <summary>
    /// Ôç±¬(1)»¹ÊÇÍí±¬(2)
    /// </summary>
    protected int explosionIndex;
    /// <summary>
    /// ±¬Õ¨Ê±¼ä
    /// </summary>
    public float explosionTime;
    private readonly float adjustedValue = 4f;

    [SerializeField] protected float baseExplodeRange = 1.18f;
    /// <summary>
    /// ±¬Õ¨·¶Î§
    /// </summary>
    [SerializeField] protected float explodeRange;

    /// <summary>
    /// ±¬Õ¨Îï
    /// </summary>
    [SerializeField] protected GameObject explosion;
    /// <summary>
    /// ±¬Õ¨´¥·¢Æ÷
    /// </summary>
    [SerializeField] protected GameObject explosionTrigger;
    /// <summary>
    /// ±¬Õ¨ÉùÒô
    /// </summary>
    [SerializeField] protected AudioClip explosionSound;
    /// <summary>
    /// ¾ªÏÅÉùÒô
    /// </summary>
    [SerializeField] protected AudioClip[] surpriseSound;
    [SerializeField] protected AudioClip startSound;

    [SerializeField] protected bool hasBox;

    protected override void Initialized()
    {
        base.Initialized();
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
        AudioManager.Instance.sfxPool.PlaySFX(startSound.name);
    }

    protected override void Update()
    {
        base.Update();

        if (Frozen || !hasBox)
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

    protected override void OnDisable()
    {
        base.OnDisable();
        OnIronItemLost -= OnBoxLost;
    }

    protected virtual void Explosion()
    {
        ScreenShake.Instance.Shake(0.15f, 0.2f);
        GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosion.name);
        boomParticle.transform.position = transform.position;
        InitializedExplosion(true, 1800, explodeRange);
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
        if (upgradeCount == 1)
        {
            InitializedExplosion(false, 50, 999);
        }
        else if (Elite)
        {
            InitializedExplosion(false, 100, 999);
        }
        InstantDead();
    }

    protected void InitializedExplosion(bool directExplosion, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.enemyLayer = enemyLayer;
        boomConfig.isCharred = directExplosion;
        boomConfig.isJalapeno = false;
        boomConfig.damage = damage;
        boomConfig.effectRows = new System.Collections.Generic.HashSet<int> { 0, 1, 2, 3, 4, 5 };
        boomConfig.blockable = true;
        boomConfig.BoomRadius = range;
    }

    protected void Surprise()
    {
        int random = Random.Range(0, surpriseSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(surpriseSound[random].name);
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
