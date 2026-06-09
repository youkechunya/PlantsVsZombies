using DG.Tweening;
using UnityEngine;

public class Cattail : PeaShooter
{
    protected override bool DetectedCondition()
    {
        if (shootDuration > 0)
            return false;

        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, detectedRange, enemyLayer);
        if (colls.Length == 0)
            return false;

        zombies.Clear();
        foreach (var coll in colls)
        {
            if (coll == null) continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.diving)
                        continue;

                    zombies.Add(zombie);
                }
            }
        }
        if (zombies.Count == 0)
            return false;

        return true;
    }

    public override void Attack()
    {
        if (currentShootCount >= 2 && Elite)
            currentProjectile = this.projectile[1];
        else
            currentProjectile = this.projectile[0];
        GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
        pea.transform.DOKill();
        pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.identity);
        BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
        if (projectile != null)
        {
            projectile.throwable = false;
            projectile.radiance = Radiance;
            projectile.antiAir = false;
            projectile.needChangeRow = false;
            projectile.track = true;
            projectile.Row = 10;
            projectile.enemyLayer = enemyLayer;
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
            ChangeState(PlantState.Idle);
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ShootCount = 4;
            return;
        }
        if (upgradeCount == 0)
        {
            ShootCount = 2;
        }
        else if (upgradeCount == 1)
        {
            ShootCount = 4;
        }
    }
}
