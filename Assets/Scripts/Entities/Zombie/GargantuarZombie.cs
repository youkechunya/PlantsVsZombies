using DG.Tweening;
using UnityEngine;

public class GargantuarZombie : BaseZombie
{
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
    [SerializeField] protected AudioClip explosionSound;
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange = 1f;
    [SerializeField] protected Transform explosionPosition;

    [SerializeField] protected GameObject impPrefab;
    protected bool throwedImp;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        attackSound = "gargantuar_thump";
        throwedImp = false;
    }

    protected override void Update()
    {
        base.Update();

        if (transform.position.x <= 1.75f)
            return;
        if (throwedImp)
            return;
        if (health < MaxHealth / 2)
        {
            throwedImp = true;
            animator.SetTrigger("Throw");
        }
    }

    protected override void DeadEvent()
    {
        animator.speed = 1;
        // 如果不是被灰烬植物秒杀
        if (!charred)
        {
            animator.SetTrigger("Dead");
            AudioManager.Instance.sfxPool.PlaySFX("gargantudeath");
        }
        else
        {
            animator.SetTrigger("BeCharred");
            LastZombieDieEvent?.Invoke(gameObject);
        }
    }

    public override void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX(attackSound);

        if (targetEnemy == null)
            return;

        if (targetEnemy != null && targetEnemy.GetComponent<BaseCharacter>().Pause)
        {
            return;
        }

        if (targetEnemy.TryGetComponent(out BasePlant plant))
        {
            // 先检测南瓜
            if (plant is not Pumpkin)
            {
                BasePlant pumpkin = GridManager.Instance.GetStackablePlant(plant.cellPosition, typeof(Pumpkin));
                if (pumpkin != null)
                {
                    pumpkin.TakeDamage(gameObject, pumpkin.Health, transform.position, false, false);
                    return;
                }
            }
            // 对地刺的伤害判定
            if (plant is SpikeRock)
                plant.TakeDamage(gameObject, plant.Health, transform.position, false, false);

            // 对格子所有植物的伤害判定
            BasePlant plants = GridManager.Instance.GetCellAnyPlant(plant.cellPosition);
            do
            {
                if (plants != null && plants is not SpikeRock)
                {
                    // 造成伤害
                    plants.TakeDamage(gameObject, plant.Health, transform.position, false, false);
                    plants = GridManager.Instance.GetCellAnyPlant(plant.cellPosition);
                }
            } while (plants != null && plants is not SpikeRock);

            if (Elite)
            {
                ScreenShake.Instance.Shake(0.15f, 0.2f);
                GameObject boomParticle = ParticlePool.Instance.GetFromPool(explosion.name);
                boomParticle.transform.position = explosionPosition.position;
                AudioManager.Instance.sfxPool.PlaySFX(explosionSound.name);
                InitializedExplosion(false, 250, explodeRange);
            }
        }


        // 攻击后立即检查植物是否被摧毁
        if (!targetEnemy.activeInHierarchy)
        {
            targetEnemy = null;
            ChangeState(ZombieState.Walking);
        }
    }

    protected override RaycastHit2D DetectedCondition()
    {
        return DetectedEnemy(currentDetectRange, enemyLayer, false);
    }

    protected void InitializedExplosion(bool directExplosion, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = explosionPosition.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.enemyLayer = enemyLayer;
        boomConfig.isCharred = directExplosion;
        boomConfig.isJalapeno = false;
        boomConfig.damage = damage;
        boomConfig.effectRows = new System.Collections.Generic.HashSet<int> { 0, 1, 2, 3, 4, 5 };
        boomConfig.blockable = true;
        boomConfig.BoomRadius = range;
    }

    public void SpawnImp()
    {
        GameObject zombie = ObjectPool.Instance.GetFromPool(impPrefab.name);
        Vector3 spawnPoint = transform.position + new Vector3(-2.2f, 0.35f);
        spawner.OnSpawnNewZombie(zombie);
        ImpZombie zombieConfig = zombie.GetComponent<ImpZombie>();
        zombieConfig.UpdateSortingLayer();
        zombieConfig.row = row;
        zombieConfig.OriginRank = GetRank();
        zombieConfig.WaitingStart = false;
        zombieConfig.Bewitched = Bewitched;
        if (upgradeCount >= 1)
            zombieConfig.gargantuar = this;
        zombie.transform.position = spawnPoint;
        float offset = Random.Range(-0.25f, 0.25f);
        zombie.transform.DOMoveX(transform.position.x - 3.75f + offset, 1f);
        animator.SetBool("ThrowedImp", throwedImp);
    }

    public void Frenzied()
    {
        masterSpeed *= 2f;
        UpdateBuffStatus();
    }

    protected override void OnHealthChanged()
    {
        base.OnHealthChanged();
        if (health < maxHealth / 3)
        {
            animator.SetTrigger("SecondWound");
        }
        else if (health < maxHealth / 3 * 2)
        {
            animator.SetTrigger("FirstWound");
        }
    }
}
