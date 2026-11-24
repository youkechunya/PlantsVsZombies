using DG.Tweening;
using System.Collections.Generic;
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
    protected string explosionSound = "cherrybomb";
    /// <summary>
    /// 爆炸范围
    /// </summary>
    [SerializeField] protected float explodeRange = 1f;
    [SerializeField] protected Transform explosionPosition;

    [SerializeField] protected GameObject impPrefab;
    protected bool throwedImp;

    [SerializeField] protected SpriteRenderer telephonepole;
    [SerializeField] protected Sprite[] telephonepoleSprite;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        attackSound = "gargantuar_thump";
        targetEnemy = null;
        throwedImp = false;
        int impLayer = animator.GetLayerIndex("Imp");
        animator.SetLayerWeight(impLayer, 1);
        int randomTelephonepole = Random.Range(0, telephonepoleSprite.Length);
        telephonepole.sprite = telephonepoleSprite[randomTelephonepole];
    }

    protected override void Update()
    {
        base.Update();

        if (transform.position.x <= 2.25f)
            return;
        if (throwedImp)
            return;
        if (health < maxHealth.GetValue() / 2)
        {
            throwedImp = true;
            animator.SetTrigger("Throw");
        }
    }

    protected override void DeadEvent()
    {
        if (!throwedImp)
        {
            int nauseousLayer = animator.GetLayerIndex("Imp");
            animator.SetLayerWeight(nauseousLayer, 0);
        }
        // 如果是被灰烬植物秒杀
        if (charred)
        {
            animator.SetTrigger("BeCharred");
            LastZombieDieEvent?.Invoke(gameObject);
        }
        else
        {
            animator.SetTrigger("Dead");
            AudioManager.Instance.sfxPool.PlaySFX("gargantudeath");
        }
    }

    public override void Attack()
    {
        AudioManager.Instance.sfxPool.PlaySFX(attackSound);
        if (targetEnemy == null)
            return;

        DamageableObject damageableObject = targetEnemy.GetComponent<BaseCharacter>();
        if (targetEnemy == null || damageableObject == null)
            return;

        if (damageableObject is BasePlant plant)
        {
            // 对格子所有植物的伤害判定
            BasePlant basePlant = GridManager.Instance.GetAnyPlant(plant.CellPosition);
            do
            {
                if (basePlant == null)
                    break;
                if (basePlant.IsInvincible)
                    break;
                if (basePlant.ForceProtecting)
                    break;

                if (basePlant is CharredPlant || basePlant is IceShroom)
                {
                    basePlant.InstantDead(gameObject);
                }
                else
                {
                    basePlant.TakeDamage(gameObject, basePlant.Health, transform.position, DamageType.Physics);
                }
                basePlant = GridManager.Instance.GetAnyPlant(plant.CellPosition);
            } while (basePlant != null);

            if (Elite)
            {
                ScreenShake.Instance.Shake(0.15f, 0.2f);
                GameObject boomParticle = ObjectPool.Instance.GetFromPool(explosion.name);
                boomParticle.transform.position = explosionPosition.position;
                AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
                InitializedExplosion(DamageType.Physics, 250, explodeRange);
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

    protected void InitializedExplosion(DamageType damageType, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = explosionPosition.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(range, gameObject, enemyLayer, new HashSet<int> { -1 }, damage: damage, damageType: damageType, false, blockable: true);
    }

    public virtual void SpawnImp()
    {
        GameObject zombie = ObjectPool.Instance.GetFromPool(impPrefab.name);
        Vector3 spawnPoint = transform.position + new Vector3(-2.2f, 0.35f);
        spawner.OnSpawnNewZombie(zombie);
        ImpZombie zombieConfig = zombie.GetComponent<ImpZombie>();
        zombieConfig.BeThrowed();
        zombieConfig.UpdateSortingLayer();
        zombieConfig.Row = Row;
        zombieConfig.OriginRank = GetRank();
        zombieConfig.WaitingStart = false;
        if (upgradeCount >= 1)
            zombieConfig.gargantuar = this;
        zombie.transform.position = spawnPoint;
        float offset = Random.Range(-0.25f, 0.1f);
        zombie.transform.DOMoveX(transform.position.x - 3.75f + offset, 0.5f).SetLink(gameObject);
        animator.SetBool("ThrowedImp", throwedImp);
    }

    public void Frenzied()
    {
        masterSpeed.AddModifier(new AttributeModifier(2, ModifierType.Mutiple, null));
    }

    protected override void OnHealthChanged()
    {
        base.OnHealthChanged();
        if (health < maxHealth.GetValue() / 3)
        {
            animator.SetTrigger("SecondWound");
        }
        else if (health < maxHealth.GetValue() / 3 * 2)
        {
            animator.SetTrigger("FirstWound");
        }
    }
}
