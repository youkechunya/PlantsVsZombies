using System.Collections;
using System.Collections.Generic;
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
    public bool radiance;

    public HashSet<int> effectRows = new();

    /// <summary>
    /// 是否可被南瓜壳吸收
    /// </summary>
    public bool blockable;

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
                    if (!InExplosionRange(zombie))
                        continue;

                    if (collider.TryGetComponent(out ZamboniZombie zamboni))
                    {
                        zamboni.BeDestroyByJalapeno = isJalapeno;
                    }
                    zombie.charred = isCharred;
                    if (zombie.spawner != null)
                        zombie.spawner.currentWaveHP -= damage;
                    if (radiance)
                        Util.SpawnSun(ObjectManager.Instance.sun, zombie.transform.position, 5);
                    zombie.TakeDamage(gameObject, damage, transform.position, isCharred);
                }
                else if (collider.TryGetComponent<BasePlant>(out var plant))
                {
                    if (plant == null)
                        return;
                    if (isCharred)
                        plant.InstantDead();
                    else
                        plant.TakeDamage(gameObject, damage, transform.position, isCharred, !blockable);

                    if (radiance)
                        Util.SpawnSun(ObjectManager.Instance.sun, plant.transform.position, 5);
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

    protected bool InExplosionRange(BaseCharacter character)
    {
        return effectRows.Contains(character.row);
    }
}
