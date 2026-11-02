using DG.Tweening;
using UnityEngine;

public class SuperGatlingPea : StraightShotPlant
{
    protected float ultimateMovePercent = 2.0f;
    protected int ultimateMoveShootCount = 500;
    protected int ultimateMoveCurrentShootCount = 0;
    protected bool ultimateMoving;
    protected readonly int ultimateMoveHash = Animator.StringToHash("UltimateMove");

    protected override void Update()
    {
        if (Pause || PauseManager.Instance.isPause)
            return;

        base.Update();

        if (ultimateMoving)
        {
            if (elite)
            {
                int randomPea = Random.Range(0, this.projectile.Length);
                currentProjectile = this.projectile[randomPea];
            }
            for (int i = 0; i < 3; i++)
            {
                GameObject pea = ObjectPool.Instance.GetFromPool(currentProjectile.name);
                pea.transform.DOKill();
                float angle = Random.Range(-15f, 15f);
                pea.transform.SetPositionAndRotation(shootPoint.position, Quaternion.Euler(0, 0, angle));
                BaseProjectile projectile = pea.GetComponentInChildren<BaseProjectile>(true);
                if (projectile != null)
                {
                    projectile.InitializedProjectile(-1, gameObject, antiAir: false, needChangeRow: false);
                }
                UpdateLight(Mathf.Sin(5 * Time.time) + 2);
                ultimateMoveCurrentShootCount++;
            }
            if (ultimateMoveCurrentShootCount >= ultimateMoveShootCount)
            {
                ultimateMoving = false;
                animator.SetBool(ultimateMoveHash, false);
                ultimateMoveCurrentShootCount = 0;
                IsInvincible = false;
                RestoreLight();
            }
        }
    }

    protected override void UpdateIdle()
    {
        if (ultimateMoving)
            return;

        base.UpdateIdle();
    }

    protected override void UpdateAction()
    {
        if (ultimateMoving)
            return;

        base.UpdateAction();
    }


    protected override void SpawnProjectile()
    {
        if (ultimateMoving)
            return;

        base.SpawnProjectile();
    }

    protected override void Refresh()
    {
        if (currentShootCount == ShootCount)
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= ultimateMovePercent)
            {
                UltimateMove();
            }
            ShootCompleted = true;
        }
        ShootDuration = Random.Range(shootDurationMin, shootDurationMax) / shootSpeed;
        currentShootCount = 0;
        if (ultimateMoving)
            return;
        ChangeState(PlantState.Idle);
    }

    protected void UltimateMove()
    {
        ultimateMoving = true;
        int attackLayer = animator.GetLayerIndex("Attack");
        animator.SetLayerWeight(attackLayer, 1);
        animator.SetBool(ultimateMoveHash, true);
        ultimateMoveCurrentShootCount = 0;
        IsInvincible = true;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            ultimateMovePercent = 10f;
            return;
        }
        if (upgradeCount == 0)
        {
            ultimateMovePercent = 2f;
        }
        else if (upgradeCount == 1)
        {
            ultimateMovePercent = 4f;
        }
    }
}
