using System.Collections;
using UnityEngine;

public class Boom : MonoBehaviour
{
    public LayerMask enemyLayer;

    /// <summary>
    /// 是否为灰烬伤害
    /// </summary>
    public bool isCharred = true;
    /// <summary>
    /// 是否为辣椒
    /// </summary>
    public bool isJalapeno = false;
    public int damage = 1800;
    public int row;
    private float boomRadius;
    /// <summary>
    /// 伤害范围（请在最后修改这个值）
    /// </summary>
    public float BoomRadius
    {
        get => boomRadius;
        set
        {
            boomRadius = value;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, boomRadius, enemyLayer);
            foreach (Collider2D collider in colliders)
            {
                if (collider.TryGetComponent<BaseZombie>(out var zombie))
                {
                    if (zombie.row != row && row < 10)
                        continue;

                    if (collider.TryGetComponent(out ZamboniZombie zamboni))
                    {
                        zamboni.BeDestroyByJalapeno = isJalapeno;
                    }
                    zombie.charred = isCharred;
                    if (zombie.spawner != null)
                        zombie.spawner.currentWaveHP -= damage;
                    zombie.TakeDamage(gameObject, damage, transform.position, isCharred);
                }
                else if (collider.TryGetComponent<BasePlant>(out var plant))
                {
                    if (isCharred)
                        plant.InstantDead();
                    else
                        plant.TakeDamage(gameObject, damage, transform.position, isCharred);
                }
            }
            StartCoroutine(ReturnToPool());
        }
    }

    IEnumerator ReturnToPool()
    {
        yield return null;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
