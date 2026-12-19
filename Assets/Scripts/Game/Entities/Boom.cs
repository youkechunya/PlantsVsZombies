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

    /// <summary>
    /// 生成一个爆炸
    /// </summary>
    /// <param name="boomRadius"></param>
    /// <param name="owner"></param>
    /// <param name="enemyLayer"></param>
    /// <param name="effectRows"></param>
    /// <param name="damage"></param>
    /// <param name="damageType"></param>
    /// <param name="isJalapeno">是否可以销毁冰道</param>
    /// <param name="radiance">是否拥有光辉效果</param>
    /// <param name="blockable">该爆炸是否能被挡住</param>
    /// <param name="attackAllCase">是否能攻击一切（true 代表能直接攻击到包括飞行和遁地）</param>
    public void InitializedBoom(float boomRadius, GameObject owner, LayerMask enemyLayer, HashSet<int> effectRows,
        int damage = 1800, DamageType damageType = DamageType.True, bool isJalapeno = false, bool radiance = false, bool blockable = false, bool attackAllCase = true,
        DamageableObject ignoreObject = null)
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
            if (collider.TryGetComponent<BaseCharacter>(out var character))
            {
                if (character == ignoreObject)
                    continue;

                int actualDamage = damage;
                if (Owner != null && Owner.TryGetComponent(out AttackerPlant attackerPlant) && attackerPlant.DamageModifier != null)
                    actualDamage = (int)(damage * attackerPlant.DamageModifier.GetModifier(character.armorType));
                if (character is BaseZombie zombie)
                {
                    if (!zombie.gameObject.activeInHierarchy)
                        continue;

                    if (!InExplosionRange(zombie))
                        continue;

                    if (owner != null && zombie.charredPlants.Contains(owner))
                        continue;

                    bool isDigging = zombie is DiggerZombie digger && digger.digging;
                    if (!attackAllCase && (zombie.flying || isDigging))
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
                    zombie.TakeDamage(Owner, actualDamage, transform.position, DamageType);
                    if (owner != null)
                        zombie.charredPlants.Add(owner);
                    effectCharacter.Add(zombie);
                }
                else if (character is BasePlant plant)
                {
                    if (plant == null)
                        continue;
                    if (plant.charredPlants.Contains(owner))
                        continue;
                    if (DamageType == DamageType.True && plant.Health <= actualDamage)
                        plant.InstantDead(gameObject);
                    else
                        plant.TakeDamage(Owner, actualDamage, transform.position, DamageType);
                    plant.charredPlants.Add(owner);
                    effectCharacter.Add(plant);

                    if (radiance)
                        Util.SpawnSunOrBrain(ObjectName.Sun, plant.transform.position, 5);
                }
                else if (character is BaseConstruction construction)
                {
                    if (construction == null)
                        continue;
                    if (construction.charredPlants.Contains(owner))
                        continue;
                    construction.TakeDamage(Owner, actualDamage, transform.position, DamageType.Physics);
                    construction.charredPlants.Add(owner);
                    effectCharacter.Add(construction);
                }
            }
            else if (collider.TryGetComponent(out BossBall ball))
            {
                if (isJalapeno && !ball.isFireBall)
                {
                    ball.Eliminate();
                }
            }
            if (collider.TryGetComponent(out BuffManager buffManager))
            {
                if (!isJalapeno)
                    continue;
                buffManager.RemoveBuff(BuffType.Frozen);
                buffManager.RemoveBuff(BuffType.Cold);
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
