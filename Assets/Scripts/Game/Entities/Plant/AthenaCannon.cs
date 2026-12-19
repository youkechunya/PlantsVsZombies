using UnityEngine;

public class AthenaCannon : StraightShotPlant
{
    [SerializeField] protected ParticleSystem indicator;

    [SerializeField] protected GameObject mercuryStrike;

    [SerializeField] protected int damage = 175;
    protected float explosionRange = 0.3f;

    [SerializeField] protected GameObject powerTip;

    protected override void Awake()
    {
        base.Awake();
        GameObject powerTip = ObjectPool.Instance.GetFromPool(this.powerTip.name);
        this.powerTip = powerTip;
        powerTip.transform.position = transform.position;
        powerTip.transform.SetParent(transform);
        powerTip.SetActive(false);
    }

    protected override bool Detected(Vector2 dir)
    {
        var list = detector.DetectInCircle(
            new DetectParams(transform.position, transform.right, detectedRange, -1, enemyLayer, false, DivingDetect, AntiAirAndGround),
            belongMap);
        target = null;
        if (list != null && list.Count != 0)
        {
            float minDistance = Mathf.Infinity, minDoorDistance = Mathf.Infinity;
            GameObject nearDoorTarget = null, nearTransfromTarget = null;
            foreach (var obj in list)
            {
                if (obj.transform.position.x < 1.28f)
                {
                    // 离家门的距离
                    float doorDistance = obj.transform.position.x + 3.5f;
                    if (doorDistance < minDoorDistance)
                    {
                        nearDoorTarget = obj.gameObject;
                        minDoorDistance = doorDistance;
                    }
                }
                else
                {
                    float distance = Vector2.Distance(obj.transform.position, transform.position);
                    if (distance < minDistance)
                    {
                        nearTransfromTarget = obj.gameObject;
                        minDistance = distance;
                    }
                }
            }
            if (minDoorDistance != Mathf.Infinity && nearDoorTarget != null)
                target = nearDoorTarget;
            else if (nearTransfromTarget != null)
                target = nearTransfromTarget;
        }
        return target != null;
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        shootDurationMin = 5.2f;
        shootDurationMax = 5.8f;
    }

    protected override void ProjectileInitialized()
    {

    }

    protected override void AttackMethod()
    {
        Attack();
    }

    protected override void OnAttackTriggered()
    {
        indicator.gameObject.SetActive(true);
        indicator.Play();
        GameObject mercuryStrike = ObjectPool.Instance.GetFromPool(this.mercuryStrike.name);
        if (elite && attackCount % 10 == 0)
            mercuryStrike.GetComponent<MercuryStrike>().Initialized(null, enemyLayer);
        else
            mercuryStrike.GetComponent<MercuryStrike>().Initialized(gameObject, enemyLayer, (int)(damage * damageMultiplier.GetValue()), explosionRange);
        if (target != null)
        {
            if (target.TryGetComponent(out BaseZombie zombie))
            {
                if (zombie.groundDetectedPosition != null)
                    mercuryStrike.transform.position = zombie.groundDetectedPosition.position;
                else
                    mercuryStrike.transform.position = target.transform.position;
            }
            else
                mercuryStrike.transform.position = target.transform.position;
        }
        else
            mercuryStrike.transform.position = transform.position;
    }

    public override void GetPowerBuff()
    {
        if (buffManager.ExistBuff(BuffType.MercuryPower))
        {
            if (powerTip != null)
            {
                powerTip.SetActive(true);
            }
        }
    }

    public override void LostPowerBuff()
    {
        if (buffManager.ExistBuff(BuffType.MercuryPower))
            if (powerTip != null)
                powerTip.SetActive(false);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            damage = 200;
            return;
        }
        if (upgradeCount == 0)
        {
            damage = 175;
        }
        else if (upgradeCount == 1)
        {
            damage = 200;
        }
    }
}
