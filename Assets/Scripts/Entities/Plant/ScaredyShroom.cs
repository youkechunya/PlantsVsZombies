using DG.Tweening;
using UnityEngine;

public class ScaredyShroom : PeaShooter
{
    protected override void Update()
    {
        base.Update();

        if (Fear)
            return;

        if (Elite)
        {
            animator.SetBool("Scared", false);
            return;
        }


        Collider2D hit = Physics2D.OverlapCircle(transform.position, 1.2f, enemyLayer);
        if (hit != null)
        {
            animator.SetBool("Scared", true);
        }
        else
        {
            animator.SetBool("Scared", false);
        }
    }

    public override void Attack()
    {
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
            if (Elite && DetectedCondition())
                return;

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
            currentProjectile = projectile[1];
            return;
        }

        if (upgradeCount == 0)
        {
            currentProjectile = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            currentProjectile = projectile[1];
        }
    }

    protected override void OnFear()
    {
        animator.SetBool("Scared", true);
    }

    protected override void OnFearRelief()
    {
        animator.SetBool("Scared", false);
    }
}
