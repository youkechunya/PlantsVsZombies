using System.Collections.Generic;
using UnityEngine;

public class BlizzardShooter : StraightShotPlant
{
    [SerializeField] protected GameObject lase;
    protected BuffType assistedBuff;

    protected int damage = 16;

    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected GameObject frozenCloud;
    protected float frozenCloudRadius = 0.2f;
    protected int frozenCloudDamage = 10;
    protected float frozenCloudSpawnDuration = 0.5f;
    protected float frozenCloudTimer = 0f;

    protected override bool AntiAirAndGround => true;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        onlyAntiAir = true;
        shootDurationMin = 0.5f;
        shootDurationMax = 0.8f;
    }

    protected override void ProjectileInitialized()
    {

    }

    protected override void UpdateAction()
    {
        base.UpdateAction();
        if (frozenCloudTimer > 0)
        {
            frozenCloudTimer -= Time.deltaTime;
        }
    }

    protected override void OnAttackTriggered()
    {
        GameObject lase = ObjectPool.Instance.GetFromPool(this.lase.name);
        if (lase != null)
            lase.GetComponent<BuffLaser>().Initialized(shootPoint.position, detectedRange, enemyLayer, row, true,
                transform.right, gameObject, damage, null, assistedBuff, 0.1f);

        if (frozenCloudTimer <= 0)
        {
            frozenCloudTimer = frozenCloudSpawnDuration;
            GameObject frozenCloud = ObjectPool.Instance.GetFromPool(this.frozenCloud.name);
            Vector3 targetPosition;
            if (target.TryGetComponent(out BaseZombie zombie))
            {
                if (zombie.centerPoint != null)
                    targetPosition = zombie.centerPoint.transform.position;
                else
                {
                    targetPosition = zombie.transform.position;
                    targetPosition.x += detectedRange;
                }
            }
            else
                targetPosition = target.transform.position;
            frozenCloud.transform.position = targetPosition;
            InitializedExplosion(DamageType.Physics, targetPosition, frozenCloudDamage, frozenCloudRadius);
        }

        Refresh();
    }

    protected void InitializedExplosion(DamageType damageType, Vector3 position, int damage, float range)
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(range, gameObject, enemyLayer, new HashSet<int> { -1 }, damage: damage, damageType: damageType, false, blockable: true);
    }

    protected override void AttackMethod()
    {
        Attack();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            damage = 21;
            frozenCloudDamage = 20;
            shootDurationMin = 0.2f;
            shootDurationMax = 0.3f;
            return;
        }
        if (upgradeCount == 0)
        {
            damage = 16;
            frozenCloudDamage = 10;
            shootDurationMin = 0.5f;
            shootDurationMax = 0.8f;
        }
        else if (upgradeCount == 1)
        {
            damage = 21;
            frozenCloudDamage = 10;
            shootDurationMin = 0.5f;
            shootDurationMax = 0.8f;
        }
    }
}
