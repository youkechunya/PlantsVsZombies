using DG.Tweening;
using UnityEngine;

public class SplitPea : StraightShotPlant
{
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] protected float splitShootDuration = 1.4f;
    protected bool splitReadyToShoot = false;
    protected bool splitShootCompleted = true;
    protected int splitShootCount = 2;
    protected int currentSplitShootCount = 0;
    protected readonly int splitAttackHash = Animator.StringToHash("SplitAttack");

    [SerializeField] private Transform splitShootPoint;

    [SerializeField] private GameObject splitPea;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        currentSplitShootCount = 0;
    }

    protected override void Update()
    {
        base.Update();
        // 攻击冷却计时器
        if (!splitReadyToShoot && splitShootCompleted && splitShootDuration > 0)
        {
            splitShootDuration -= Time.deltaTime;
            return;
        }
        if (splitShootDuration <= 0)
            splitReadyToShoot = true;
    }

    protected override void UpdateIdle()
    {
        bool left = Detected(-transform.right);
        bool right = Detected(transform.right);
        if (!left && !right)
            return;

        ChangeState(PlantState.Action);
    }
    protected override void UpdateAction()
    {
        bool left = Detected(-transform.right);
        bool right = Detected(transform.right);
        // 如果攻击冷却完成就进行一次攻击
        if (splitReadyToShoot && left)
        {
            animator.SetTrigger(splitAttackHash);
            splitReadyToShoot = false;
            splitShootCompleted = false;
            splitShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        }
        // 如果攻击冷却完成就进行一次攻击
        if (ReadyToShoot && right)
        {
            animator.SetTrigger(attackHash);
            ReadyToShoot = false;
            ShootCompleted = false;
            ShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            return;
        }

        left = Detected(-transform.right);
        right = Detected(transform.right);

        if (left || right)
            return;

        target = null;
        ChangeState(PlantState.Idle);
    }

    public void SplitAttack()
    {
        // 发射豌豆
        GameObject splitPea = ObjectPool.Instance.GetFromPool(this.splitPea.name);
        splitPea.transform.DOKill();
        splitPea.transform.SetPositionAndRotation(splitShootPoint.position, Quaternion.Euler(0, 180, 0));
        BaseProjectile splitProjectile = splitPea.GetComponentInChildren<BaseProjectile>(true);
        if (splitProjectile != null)
        {
            splitProjectile.InitializedProjectile(Row, gameObject);
        }
        PlayShootSound();
        currentSplitShootCount++;
        // 刷新冷却时间
        if (currentSplitShootCount == splitShootCount)
        {
            splitShootCompleted = true;
            currentSplitShootCount = 0;
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[1];
            splitPea = projectile[2];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
            splitPea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            currentProjectile = projectile[1];
        }
    }
}
