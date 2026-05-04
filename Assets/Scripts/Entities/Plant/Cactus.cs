using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Cactus : PeaShooter
{
    private bool stretch;
    private int projectileAttackableCount = 1;

    public override void Attack()
    {
        float x = shootPoint.position.x;
        for (int i = 0; i < shootCount; i++)
        {
            GameObject cactus = ObjectPool.Instance.GetFromPool(this.pea.name);
            cactus.transform.DOKill();
            cactus.transform.SetPositionAndRotation(new Vector2(x, shootPoint.position.y), Quaternion.identity);
            CactusProjectile projectile = cactus.GetComponentInChildren<CactusProjectile>(true);
            if (projectile != null)
            {
                projectile.attackableCount = projectileAttackableCount;
                projectile.antiAir = stretch;
                projectile.Row = row;
                projectile.needChangeRow = false;
                projectile.Shooter = gameObject;
            }
            x -= 0.3f;
        }
        // 播放声音
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        // 刷新冷却时间
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        ShootCompleted();
    }

    protected override void UpdateIdle()
    {
        if (!DetectedRay(transform.position, true, transform.right))
            return;

        bool hasAirZombie = zombies.Any(z => z != null && z.flyable);
        stretch = hasAirZombie;
        animator.SetBool("Stretch", stretch);

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            projectileAttackableCount = 3;
            shootCount = 2;
            return;
        }
        if (upgradeCount == 0)
        {
            projectileAttackableCount = 1;
            shootCount = 1;
        }
        else if (upgradeCount == 1)
        {
            projectileAttackableCount = 1;
            shootCount = 2;
        }
    }
}
