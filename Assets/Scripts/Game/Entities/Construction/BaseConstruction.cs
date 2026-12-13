using UnityEngine;

public class BaseConstruction : BaseCharacter
{
    public ConstructionType constructionType;

    public override bool IsAtLimit() => GameState.IsConstructionAtLimit(constructionType);

    private Vector3Int cellPosition;
    public Vector3Int CellPosition
    {
        get { return cellPosition; }
        set
        {
            cellPosition = value;
            ChangeCellEvent();
        }
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        Controllable = false;
    }

    protected virtual void ChangeCellEvent() { }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        if (IsDead)
            return;

        if (IsInvincible)
            return;

        if (ForceProtecting)
            return;

        if (IgnoreNextDamage)
        {
            IgnoreNextDamage = false;
            return;
        }

        base.TakeDamage(attacker, damage, hitPoint, damageType);

        Health -= DamageCalculate(damage);
        OnHealthBarUpdate?.Invoke();
        if (Health <= 0)
        {
            Dead(attacker);
            return;
        }
    }

    public override void InstantDead(GameObject caster)
    {
        if (ForceProtecting)
            return;

        if (isDead)
            return;

        if (LayerMask.LayerToName(gameObject.layer) == GameState.PlayerFaction.ToString())
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitLost);
        }
        // 在死亡时立即更新格子状态
        if (LevelManager.Instance != null && CellPosition != null)
        {
            GridManager.Instance.UpdateGridAfterRemoveConstruction(this, CellPosition);
        }

        // 停止当前所有协程
        StopAllCoroutines();
        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected override void Dead(GameObject attacker)
    {
        base.Dead(attacker);

        DeadEvent(attacker);

        Ladder ladder = GridManager.Instance.GetLadder(CellPosition);
        if (ladder != null)
        {
            ladder.RemoveLadder();
        }

        GridManager.Instance.UpdateGridAfterRemoveConstruction(this, CellPosition);

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected virtual void DeadEvent(GameObject attacker)
    {

    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 2;
    }
}
