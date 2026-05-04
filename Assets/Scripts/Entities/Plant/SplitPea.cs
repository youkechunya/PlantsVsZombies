using DG.Tweening;
using UnityEngine;

public class SplitPea : PeaShooter
{
    [SerializeField] private Transform splitShootPoint;

    [SerializeField] private GameObject splitPea;

    protected override void UpdateIdle()
    {
        if (!DetectedRay(transform.position, false, transform.right) &&
            !DetectedRay(transform.position, false, -transform.right))
            return;

        shootCompleted = false;
        ChangeState(PlantState.Action);
    }

    public override void Attack()
    {
        float x = shootPoint.position.x;
        float splitX = splitShootPoint.position.x;
        for (int i = 0; i < shootCount; i++)
        {
            // ∑¢…‰Õ„∂π
            GameObject pea = ObjectPool.Instance.GetFromPool(this.pea.name);
            pea.transform.DOKill();
            pea.transform.SetPositionAndRotation(new Vector2(x, shootPoint.position.y), Quaternion.identity);
            BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
            if (projectile != null)
            {
                projectile.antiAir = false;
                projectile.Row = row;
                projectile.needChangeRow = false;
                projectile.Shooter = gameObject;
            }
            x -= 0.3f;
            for (int j = 0; j < 2; j++)
            {
                // ∑¢…‰Õ„∂π
                GameObject splitPea = ObjectPool.Instance.GetFromPool(this.splitPea.name);
                splitPea.transform.DOKill();
                splitPea.transform.SetPositionAndRotation(new Vector2(splitX, splitShootPoint.position.y), Quaternion.Euler(0, 180, 0));
                BaseProjectile splitProjectile = splitPea.GetComponentInChildren<BaseProjectile>(true);
                if (splitProjectile != null)
                {
                    splitProjectile.antiAir = false;
                    splitProjectile.Row = row;
                    splitProjectile.needChangeRow = false;
                    splitProjectile.Shooter = gameObject;
                }
                splitX += 0.3f;
            }
        }
        // ≤•∑≈…˘“Ù
        int randomSound = Random.Range(0, shootSound.Length);
        AudioManager.Instance.sfxPool.PlaySFX(shootSound[randomSound].name);
        // À¢–¬¿‰»¥ ±º‰
        shootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        ShootCompleted();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            pea = projectile[1];
            splitPea = projectile[2];
            return;
        }
        if (upgradeCount == 0)
        {
            pea = projectile[0];
            splitPea = projectile[0];
        }
        else if (upgradeCount == 1)
        {
            pea = projectile[1];
        }
    }
}
