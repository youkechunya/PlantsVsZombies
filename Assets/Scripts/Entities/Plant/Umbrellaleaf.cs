using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class Umbrellaleaf : BasePlant
{
    [SerializeField] protected float detectedRange = 1.4f;

    protected Collider2D[] colls;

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

        if (enemiesInRange.Count == 0)
        {
            ChangeState(PlantState.Idle);
            return;
        }

        ChangeState(PlantState.Action);
        foreach (var enemy in enemiesInRange)
        {
            LaunchEnemy(enemy);
        }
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

    private void LaunchEnemy(BaseCharacter enemy)
    {
        if (enemy == null) return;

        enemy.BounceOff();
    }

    public void ReturnIdle()
    {
        ChangeState(PlantState.Idle);
    }
}