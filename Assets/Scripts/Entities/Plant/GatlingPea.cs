using DG.Tweening;
using UnityEngine;

public class GatlingPea : PeaShooter
{
    public override void Attack()
    {
        if (Elite)
        {
            float angle = 45f;
            for (int i = 0; i < 5; i++)
            {
                // ∑¢…‰Õ„∂π
                GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
                pea.transform.DOKill();
                pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.Euler(0, 0, angle));
                BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
                if (projectile != null)
                {
                    projectile.radiance = Radiance;
                    projectile.antiAir = false;
                    projectile.Row = 10;
                    projectile.needChangeRow = false;
                    projectile.Shooter = gameObject;
                }
                angle -= 22.5f;
            }
            // ≤•∑≈…˘“Ù
            int randomSound = Random.Range(0, shootSound.Length);
            AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
            currentShootCount++;
            // À¢–¬¿‰»¥ ±º‰
            if (currentShootCount == ShootCount)
            {
                shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
                currentShootCount = 0;
                shootCompleted = true;
                int attackLayer = animator.GetLayerIndex("Attack");
                animator.SetLayerWeight(attackLayer, 0);
                ChangeState(PlantState.Idle);
            }
        }
        else
        {
            if (upgradeCount >= 1)
            {
                int randomPea = Random.Range(0, this.projectile.Length);
                this.currentProjectile = this.projectile[randomPea];
            }
            // ∑¢…‰Õ„∂π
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
            // ≤•∑≈…˘“Ù
            int randomSound = Random.Range(0, shootSound.Length);
            AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
            currentShootCount++;
            // À¢–¬¿‰»¥ ±º‰
            if (currentShootCount == ShootCount)
            {
                shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
                currentShootCount = 0;
                shootCompleted = true;
                int attackLayer = animator.GetLayerIndex("Attack");
                animator.SetLayerWeight(attackLayer, 0);
                ChangeState(PlantState.Idle);
            }
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[projectile.Length - 1];
            return;
        }
        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {

        }
    }

}
