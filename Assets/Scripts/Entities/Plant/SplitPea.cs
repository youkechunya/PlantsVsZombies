using DG.Tweening;
using UnityEngine;

public class SplitPea : PeaShooter
{
    /// <summary>
    /// 下次射击间隔
    /// </summary>
    [SerializeField] protected float splitShootDuration = 1.4f;
    protected bool splitShootCompleted = true;
    protected int splitShootCount = 2;
    protected int currentSplitShootCount = 0;

    [SerializeField] private Transform splitShootPoint;

    [SerializeField] private GameObject splitPea;

    protected override void Update()
    {
        base.Update();

        if (splitShootCompleted)
            splitShootDuration -= Time.deltaTime;
    }

    protected override void Initial()
    {
        base.Initial();
        currentSplitShootCount = 0;
    }

    protected override bool DetectedRay(Vector2 detectedPoint, bool antiAir, Vector3 dir, bool globalFind = false)
    {
        if (splitShootDuration > 0)
            return false;

        return base.DetectedRay(detectedPoint, antiAir, dir, globalFind);
    }

    protected override void UpdateIdle()
    {
        bool left = DetectedRay(transform.position + new Vector3(0, -0.1f), false, -transform.right);
        bool right = DetectedRay(transform.position + new Vector3(0, -0.1f), false, transform.right);

        animator.SetBool("Left", left);
        animator.SetBool("Right", right);
        if (!left && !right)
        {
            ChangeState(PlantState.Idle);
            return;
        }

        shootCompleted = false;
        splitShootCompleted = false;
        ChangeState(PlantState.Action);
        if (left)
        {
            int attackLayer = animator.GetLayerIndex("LeftAttack");
            animator.SetLayerWeight(attackLayer, 1);
        }
        if (right)
        {
            int attackLayer = animator.GetLayerIndex("RightAttack");
            animator.SetLayerWeight(attackLayer, 1);
        }
    }

    public override void Attack()
    {
        // 发射豌豆
        GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.Row = row;
            projectile.needChangeRow = false;
            projectile.Shooter = gameObject;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        currentShootCount++;
        // 刷新冷却时间
        if (currentShootCount == ShootCount)
        {
            shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            currentShootCount = 0;
            shootCompleted = true;
            int attackLayer = animator.GetLayerIndex("RightAttack");
            animator.SetLayerWeight(attackLayer, 0);
            ChangeState(PlantState.Idle);
        }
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
            splitProjectile.antiAir = false;
            splitProjectile.Row = row;
            splitProjectile.needChangeRow = false;
            splitProjectile.Shooter = gameObject;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        currentSplitShootCount++;
        // 刷新冷却时间
        if (currentSplitShootCount == splitShootCount)
        {
            splitShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
            currentSplitShootCount = 0;
            splitShootCompleted = true;
            int attackLayer = animator.GetLayerIndex("LeftAttack");
            animator.SetLayerWeight(attackLayer, 0);
            ChangeState(PlantState.Idle);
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
