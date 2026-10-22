using System.Collections.Generic;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    /// <summary>
    /// 检测敌人
    /// </summary>
    public List<BaseZombie> DetectInBox(DetectParams p)
    {
        // 检测前方是否有僵尸
        Vector2 boxCenter = p.center + p.dir * (p.range / 2f);
        Vector2 boxSize = new(p.range, 2f);
        float angle = Mathf.Atan2(p.dir.y, p.dir.x) * Mathf.Rad2Deg;
        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, angle, p.layer);
        if (hits.Length == 0)
            return null;

        List<BaseZombie> zombies = new();
        foreach (var hit in hits)
        {
            if (hit == null) continue;
            if (hit.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.IsDead)
                        continue;
                    // 如果检测行是 -1 （表示全局查找：如猫尾草） 或僵尸不在当前行才跳过
                    if (p.row != -1 && p.row != zombie.Row)
                        continue;
                    // 如果无法检测到潜水但此时僵尸潜水则跳过
                    if (!p.divingDetect && zombie.diving)
                        continue;
                    // 如果是在地下的矿工就跳过
                    if (zombie is DiggerZombie digger && digger.digging)
                        continue;
                    // 如果可防空且僵尸在空中 或 不可防空且僵尸不在空中就添加该僵尸进检测列表
                    if (p.antiAirAndGround || (p.antiAir && zombie.flying) || (!p.antiAir && !zombie.flying))
                        zombies.Add(zombie);
                }
            }
        }
        return zombies;
    }

    public List<BaseZombie> DetectInCircle(float detectedRange, LayerMask enemyLayer, int belongMap)
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, detectedRange, enemyLayer);
        if (colls.Length == 0)
            return null;

        List<BaseZombie> zombies = new();
        foreach (var coll in colls)
        {
            if (coll == null) continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
            {
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    if (zombie.IsDead)
                        continue;

                    // 绝对免疫判定
                    if (zombie.CompareTag("AbsoluteImmunity"))
                        continue;

                    // 不锁潜水和在地下的矿工
                    if (character.diving || (character is DiggerZombie digger && digger.digging))
                        continue;

                    if (character.BelongMap != belongMap)
                        continue;

                    zombies.Add(zombie);
                }
            }
        }
        return zombies;
    }

    public BaseZombie GetClosest(List<BaseZombie> zombies, Vector2 dir)
    {
        if (zombies == null || zombies.Count == 0) return null;

        BaseZombie result = null;
        float minDistance = Mathf.Infinity;
        Vector2 myPos = transform.position;

        // 归一化方向，避免传入的 dir 长度影响投影判断
        Vector2 normalizedDir = dir.normalized;

        for (int i = 0; i < zombies.Count; i++)
        {
            if (zombies[i] == null) continue;

            Vector2 enemyPos = zombies[i].transform.position;
            Vector2 toEnemy = enemyPos - myPos;

            // 只保留在 dir 方向一侧的敌人
            // 点积 > 0 表示敌人在 dir 指向的半平面内
            if (Vector2.Dot(toEnemy, normalizedDir) <= 0f)
                continue;

            float distance = toEnemy.sqrMagnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                result = zombies[i];
            }
        }

        return result;
    }
}
