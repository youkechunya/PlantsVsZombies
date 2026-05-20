using DG.Tweening;
using UnityEngine;

public class Starfruit : PeaShooter
{
    [SerializeField] private Transform centerPoint;
    [SerializeField] private Transform[] shootPointList;


    public override void Attack()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject pea = ObjectPool.Instance.GetFromPool(this.pea.name);
            pea.transform.DOKill();
            Vector3 dir = (shootPointList[i].position - centerPoint.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            pea.transform.SetPositionAndRotation(shootPointList[i].position, Quaternion.Euler(0, 0, angle));
            StarProjectile projectile = pea.GetComponentInChildren<StarProjectile>(true);
            if (projectile != null)
            {
                projectile.StarType = StarType.Normal;
                if (Elite)
                {
                    int randomType = Random.Range(0, 7);
                    projectile.StarType = (StarType)randomType;
                }
                projectile.radiance = Radiance;
                projectile.antiAir = false;
                projectile.Row = 10;
                projectile.needChangeRow = false;
                projectile.Shooter = gameObject;
            }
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
            animator.SetLayerWeight(1, 0f);
            ChangeState(PlantState.Idle);
        }
    }

    protected override bool DetectedCondition()
    {
        return DetectedRay(centerPoint.position, false, (shootPointList[0].position - centerPoint.position).normalized, true) ||
            DetectedRay(centerPoint.position, false, (shootPointList[1].position - centerPoint.position).normalized, true) ||
            DetectedRay(centerPoint.position, false, (shootPointList[2].position - centerPoint.position).normalized, true) ||
            DetectedRay(centerPoint.position, false, (shootPointList[3].position - centerPoint.position).normalized, true) ||
            DetectedRay(centerPoint.position, false, (shootPointList[4].position - centerPoint.position).normalized, true);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 2;
        }
    }

    private void OnDrawGizmos()
    {
        if (centerPoint == null || shootPointList == null)
            return;

        for (int i = 0; i < shootPointList.Length; i++)
        {
            if (shootPointList[i] == null)
                continue;

            Vector3 dir = (shootPointList[i].position - centerPoint.position).normalized;

            // 检测该方向是否有僵尸
            bool hasZombie = DetectedRay(centerPoint.position, false, dir);

            // 根据检测结果设置颜色
            Gizmos.color = hasZombie ? Color.red : Color.yellow;

            // 绘制无限延长线（绘制100单位长度）
            Vector3 endPoint = centerPoint.position + dir * 100f;
            Gizmos.DrawLine(centerPoint.position, endPoint);
        }
    }
}
