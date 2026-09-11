using UnityEngine;

public class BaseConstruction : DamageableObject
{
    [SerializeField] protected int load = 50;

    [Header("所占格子")]
    public Vector3Int cellPosition;

    protected readonly int structureSoldHash = Animator.StringToHash("StructureSold");

    public TechnologyType technologyType;

    public WateringCanItem repairingItem;

    protected override void Initialized()
    {
        base.Initialized();
        if (!objectPoolInitialized)
            return;

        PowerManager.Instance.AddLoad(load);
    }

    public override void UpdateSortingLayer()
    {
        sortingGroup.sortingOrder = Row * Util.eachRowSortingOrder + 2;
    }

    public virtual void InitializedEvent()
    {

    }

    protected override void Dead(GameObject attacker)
    {
        if (!objectPoolInitialized)
            return;

        PowerManager.Instance.SubtractLoad(load);
        base.Dead(attacker);
    }

    public void StructureSold()
    {
        animator.SetTrigger(structureSoldHash);
    }

    protected virtual void StructureSoldAnimation()
    {
        PowerManager.Instance.SubtractLoad(load);
        GridManager.Instance.UpdateGridAfterRemoveConstruction(this, cellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
