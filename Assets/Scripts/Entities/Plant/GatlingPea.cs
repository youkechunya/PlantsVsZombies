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
                // ·¢ÉäÍã¶¹
                GameObject pea = ObjectPool.Instance.GetFromPool(this.currentProjectile.name);
                pea.transform.DOKill();
                pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.Euler(0, 0, angle));
                BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
                if (projectile != null)
                {
                    projectile.InitializedProjectile(-1, gameObject, antiAir: false, needChangeRow: false);
                }
                angle -= 22.5f;
            }
            // ²¥·ÅÉùÒô
            int randomSound = Random.Range(0, shootSound.Length);
            AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
            currentShootCount++;
            // Ë¢ÐÂÀäÈ´Ê±¼ä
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
            base.Attack();
        }
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            currentProjectile = projectile[^1];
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
