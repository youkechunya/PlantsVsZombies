using UnityEngine;

public class Mine : BaseConstruction
{
    [SerializeField] protected GameObject miner;

    public override void InitializedEvent()
    {
        GameObject miner = ObjectPool.Instance.GetFromPool(this.miner.name);
        Stinky stinky = miner.GetComponent<Stinky>();
        stinky.OuterInitialized(Row, transform.position);
    }
}
