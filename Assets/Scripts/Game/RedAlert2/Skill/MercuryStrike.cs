using System.Collections.Generic;
using UnityEngine;

public class MercuryStrike : MonoBehaviour
{
    [SerializeField] protected float explosionRange = 0.75f;
    [SerializeField] protected GameObject explosionTrigger;
    [SerializeField] protected int damage = 500;
    public LayerMask enemyLayer;

    private GameObject owner;

    public void Initialized(GameObject owner, LayerMask enemyMask,int damage = 500,float explosionRange = 0.75f)
    {
        this.owner = owner;
        this.enemyLayer = enemyMask;
        this.damage = damage;
        this.explosionRange = explosionRange;
    }

    protected void Explosion()
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explosionRange, owner, enemyLayer, new HashSet<int> { -1 }, damage: damage);

        if (owner != null)
            return;
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, explosionRange * 3);
        foreach (Collider2D coll in colls)
        {
            if (coll.TryGetComponent(out AthenaCannon athenaCannon))
            {
                athenaCannon.buffManager.AddBuff(BuffType.MercuryPower, null);
            }
        }
    }

    protected void ReturnToPool() => GameEvents.OnReturnToPool(gameObject.name, gameObject);
}
