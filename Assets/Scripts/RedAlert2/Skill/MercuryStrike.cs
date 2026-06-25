using System.Collections.Generic;
using UnityEngine;

public class MercuryStrike : MonoBehaviour
{
    protected float explosionRange = 0.75f;
    [SerializeField] protected GameObject explosionTrigger;
    public LayerMask enemyLayer;

    protected void Explosion()
    {
        GameObject boom = ObjectPool.Instance.GetFromPool(explosionTrigger.name);
        boom.transform.position = transform.position;
        Boom boomConfig = boom.GetComponent<Boom>();
        boomConfig.InitializedBoom(explosionRange, null, enemyLayer, new HashSet<int> { 0, 1, 2, 3, 4, 5 }, damage: 1200);
    }

    protected void ReturnToPool() => GameEvents.OnReturnToPool(gameObject.name, gameObject);
}
