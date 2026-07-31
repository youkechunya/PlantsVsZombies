using System.Collections.Generic;
using UnityEngine;

public class Umbrellaleaf : BasePlant
{
    [SerializeField] protected float detectedRange = 0.8f;
    [SerializeField] protected LayerMask projectileLayer;

    protected Collider2D[] colls;

    protected int sortingOrderIndex;

    protected override void UpdateAction()
    {
        Defend();
    }

    protected override void UpdateIdle()
    {
        Defend();
    }

    private void Defend()
    {
        List<BaseCharacter> enemiesInRange = GetBungiEnemiesInRange();
        List<BaseProjectile> projectileInRange = GetProjectileInRange();

        if (enemiesInRange.Count == 0 && projectileInRange.Count == 0)
        {
            ChangeState(PlantState.Idle);
            return;
        }

        ChangeState(PlantState.Action);
        if (enemiesInRange.Count != 0)
        {
            foreach (var enemy in enemiesInRange)
            {
                LaunchEnemy(enemy);
            }
        }
        if (projectileInRange.Count != 0)
        {
            foreach (var projectile in projectileInRange)
            {
                LaunchProjectile(projectile);
            }
        }
    }

    public override void UpdateSortingLayer()
    {
        base.UpdateSortingLayer();
        sortingOrderIndex = sortingGroup.sortingOrder;
    }

    protected void ChangeToTopSortingOrder()
    {
        sortingGroup.sortingOrder = 999;
    }

    protected void ResetSortingOrder()
    {
        sortingGroup.sortingOrder = sortingOrderIndex;
    }

    private List<BaseCharacter> GetBungiEnemiesInRange()
    {
        List<BaseCharacter> result = new();

        colls = Physics2D.OverlapCircleAll(transform.position, detectedRange, enemyLayer);

        if (colls == null || colls.Length == 0)
            return result;

        foreach (var coll in colls)
        {
            if (coll == null) continue;

            if (!coll.TryGetComponent(out BaseCharacter character))
                continue;

            if (!(character.row == row || character.row == row + 1 || character.row == row - 1))
                continue;

            if (character.Pause || !character.bungi)
                continue;

            result.Add(character);
        }

        return result;
    }
    private List<BaseProjectile> GetProjectileInRange()
    {
        List<BaseProjectile> result = new();

        colls = Physics2D.OverlapCircleAll(transform.position, detectedRange, projectileLayer);

        if (colls == null || colls.Length == 0)
            return result;

        foreach (var coll in colls)
        {
            if (coll == null) continue;

            BaseProjectile projectile = coll.GetComponentInChildren<BaseProjectile>();
            if (projectile == null)
                continue;

            if (projectile.Shooter.GetComponent<BaseCharacter>().enemyLayer == enemyLayer)
                continue;

            if (!(projectile.Row == row || projectile.Row == row + 1 || projectile.Row == row - 1))
                continue;

            if (!projectile.throwable)
                continue;

            if (!(projectile.targetPosition.x >= transform.position.x - detectedRange && projectile.targetPosition.x <= transform.position.x + detectedRange))
                continue;

            result.Add(projectile);
        }

        return result;
    }
    private void LaunchEnemy(BaseCharacter enemy)
    {
        if (enemy == null) return;

        AudioManager.Instance.sfxPool.PlaySFX("boing");
        enemy.BounceOff();
    }
    private void LaunchProjectile(BaseProjectile projectile)
    {
        if (projectile == null) return;

        AudioManager.Instance.sfxPool.PlaySFX("boing");
        if (Elite)
        {
            GameObject bullet = ObjectPool.Instance.GetFromPool(projectile.transform.parent.name);
            BaseProjectile newProjectile = bullet.GetComponentInChildren<BaseProjectile>(true);
            if (newProjectile != null)
            {
                Vector3 throwPosition;
                GameObject targetObj;
                if (projectile.Shooter != null)
                {
                    throwPosition = projectile.Shooter.transform.position + new Vector3(0.5f, -0.2f);
                    targetObj = projectile.Shooter;
                }
                else
                {
                    throwPosition = transform.position;
                    targetObj = null;
                }
                newProjectile.InitializedProjectile(row, gameObject, throwable: projectile.throwable, radiance: Radiance, penetrate: projectile.penetrate,
                    startPosition: transform.position, targetPosition: throwPosition, targetObj: targetObj);
            }
        }
        GameEvents.OnReturnToPool(projectile.transform.parent.name, projectile.transform.parent.gameObject);
    }

    public void ReturnIdle()
    {
        ChangeState(PlantState.Idle);
    }
}