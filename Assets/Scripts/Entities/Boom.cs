using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boom : MonoBehaviour
{
    public LayerMask EnemyLayer { get; private set; }

    /// <summary>
    /// 伤害类型
    /// </summary>
    public DamageType DamageType { get; private set; }
    /// <summary>
    /// 是否为辣椒
    /// </summary>
    public bool IsJalapeno { get; private set; }
    public int Damage { get; private set; }
    public bool Radiance { get; private set; }

    private HashSet<int> effectRows = new();

    public GameObject Owner { get; private set; }

    /// <summary>
    /// 是否可被南瓜壳吸收
    /// </summary>
    public bool Blockable { get; private set; }

    /// <summary>
    /// 伤害范围
    /// </summary>
    public float BoomRadius { get; private set; }

    private readonly List<BaseCharacter> effectCharacter = new();

    public void InitializedBoom(float boomRadius, GameObject owner, LayerMask enemyLayer, HashSet<int> effectRows,
        int damage = 1800, DamageType damageType = DamageType.True, bool isJalapeno = false, bool radiance = false, bool blockable = false, bool attackAllCase = true)
    {
        this.BoomRadius = boomRadius;
        this.Owner = owner;
        this.EnemyLayer = enemyLayer;
        this.effectRows = effectRows;
        this.Damage = damage;
        this.DamageType = damageType;
        this.IsJalapeno = isJalapeno;
        this.Radiance = radiance;
        this.Blockable = blockable;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, boomRadius, enemyLayer);
        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent<BaseZombie>(out var zombie))
            {
                if (!InExplosionRange(zombie))
                    continue;

                if (owner != null && zombie.charredPlants.Contains(owner))
                    continue;

                if (!attackAllCase && (zombie.flying || (zombie is DiggerZombie digger && digger.digging)))
                    continue;

                if (collider.TryGetComponent(out ZamboniZombie zamboni))
                {
                    zamboni.BeDestroyByJalapeno = isJalapeno;
                }
                if (zombie.epicUnit)
                    DamageType = DamageType.Physics;
                else
                    DamageType = damageType;
                zombie.charred = damageType == DamageType.True;
                if (IsJalapeno)
                {
                    zombie.CancelFrozen();
                }
                if (radiance)
                    Util.SpawnSunOrBrain(ObjectName.Sun, zombie.transform.position, 5);
                zombie.TakeDamage(Owner, damage, transform.position, DamageType);
                if (owner != null)
                    zombie.charredPlants.Add(owner);
                effectCharacter.Add(zombie);
            }
            else if (collider.TryGetComponent<BasePlant>(out var plant))
            {
                if (plant == null)
                    continue;
                if (plant.charredPlants.Contains(owner))
                    continue;
                if (DamageType == DamageType.True && plant.Health <= damage)
                    plant.InstantDead(gameObject);
                else
                    plant.TakeDamage(Owner, damage, transform.position, DamageType);
                plant.charredPlants.Add(owner);
                effectCharacter.Add(plant);

                if (radiance)
                    Util.SpawnSunOrBrain(ObjectName.Sun, plant.transform.position, 5);
            }
            else if (collider.TryGetComponent(out BossBall ball))
            {
                if (isJalapeno && !ball.isFireBall)
                {
                    ball.Eliminate();
                }
            }
        }

        if (DamageType == DamageType.True)
        {
            Collider2D[] ladders = Physics2D.OverlapCircleAll(transform.position, boomRadius, Util.ladderLayer);
            foreach (Collider2D col in ladders)
            {
                if (col == null || col.gameObject == null)
                    continue;

                if (!col.TryGetComponent<Ladder>(out var ladder))
                    continue;

                if (ladder.active && ladder.affectedGround != null)
                {
                    ladder.RemoveLadder();
                }
                else
                {
                    if (!ladder.active)
                    {
                        Destroy(col.gameObject);
                    }
                }
            }
        }
        StartCoroutine(ReturnToPool());
    }

    IEnumerator ReturnToPool()
    {
        yield return null;
        foreach (var character in effectCharacter)
        {
            character.charredPlants.Remove(Owner);
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected bool InExplosionRange(BaseCharacter character)
    {
        if (character.Row == -1)
            return true;

        if (effectRows.Contains(-1))
            return true;

        return effectRows.Contains(character.Row);
    }
}
