using System.Collections.Generic;
using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    private readonly Collider2D[] boxBuffer = new Collider2D[32];

    /// <summary>
    /// 检测范围内所有敌人
    /// </summary>
    public int DetectInBox(DetectParams p, List<BaseCharacter> results)
    {
        // 检测前方是否有敌人
        Vector2 boxCenter = p.center + p.dir * (p.range / 2f);
        Vector2 boxSize = new(p.range, 2f);
        float angle = Mathf.Atan2(p.dir.y, p.dir.x) * Mathf.Rad2Deg;

        results.Clear();
        int count = Physics2D.OverlapBoxNonAlloc(boxCenter, boxSize, angle, boxBuffer, p.layer);

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = boxBuffer[i];
            if (hit == null) continue;
            if (!hit.TryGetComponent(out BaseCharacter character)) continue;
            // 如果检测行是 -1 （表示全局查找：如猫尾草） 或当前敌人不在当前行才跳过
            if (p.row != -1 && character.Row != -1 && p.row != character.Row) continue;
            if (character is BaseZombie zombie)
            {
                // 跳过已经死亡的僵尸
                if (zombie.IsDead) continue;
                // 如果无法检测到潜水但此时僵尸潜水则跳过
                if (!p.divingDetect && zombie.diving) continue;
                // 如果是在地下的矿工就跳过
                if (zombie is DiggerZombie digger && digger.digging) continue;
                // 如果可防空且僵尸在空中 或 不可防空且僵尸不在空中就添加该僵尸进检测列表
                if (!(p.antiAirAndGround || (p.antiAir && zombie.flying) || (!p.antiAir && !zombie.flying))) continue;
                if (zombie.WaitingStart) continue;
            }
            results.Add(character);
        }
        return results.Count;
    }

    /// <summary>
    /// 直接搜索最近的敌人
    /// </summary>
    /// <param name="p"></param>
    /// <returns></returns>
    public BaseCharacter FindClosestInBox(DetectParams p)
    {
        Vector2 boxCenter = p.center + p.dir * (p.range / 2f);
        Vector2 boxSize = new(p.range, 2f);
        float angle = Mathf.Atan2(p.dir.y, p.dir.x) * Mathf.Rad2Deg;

        // 计算范围内的物体数量并将范围内的物体存入 boxBuffer
        int count = Physics2D.OverlapBoxNonAlloc(boxCenter, boxSize, angle, boxBuffer, p.layer);

        BaseCharacter closest = null;
        float minDist = float.MaxValue;
        Vector2 myPos = transform.position;
        Vector2 normDir = p.dir.normalized;

        for (int i = 0; i < count; i++)
        {
            Collider2D hit = boxBuffer[i];
            if (hit == null) continue;
            if (!hit.TryGetComponent(out BaseCharacter character)) continue;
            // 如果检测行是 -1 （表示全局查找：如猫尾草） 或当前敌人不在当前行才跳过
            if (p.row != -1 && character.Row != -1 && p.row != character.Row) continue;
            if (character is BaseZombie zombie)
            {
                // 跳过已经死亡的僵尸
                if (zombie.IsDead) continue;
                // 如果无法检测到潜水但此时僵尸潜水则跳过
                if (!p.divingDetect && zombie.diving) continue;
                // 如果是在地下的矿工就跳过
                if (zombie is DiggerZombie digger && digger.digging) continue;
                // 如果可防空且僵尸在空中 或 不可防空且僵尸不在空中就添加该僵尸进检测列表
                if (!(p.antiAirAndGround || (p.antiAir && zombie.flying) || (!p.antiAir && !zombie.flying))) continue;
                if (zombie.WaitingStart) continue;
            }

            Vector2 toEnemy = (Vector2)character.transform.position - myPos;
            if (Vector2.Dot(toEnemy, normDir) <= 0f) continue;

            float d = toEnemy.sqrMagnitude;
            if (d < minDist) { minDist = d; closest = character; }
        }

        return closest;
    }

    public List<BaseCharacter> DetectInCircle(DetectParams p, int belongMap)
    {
        Collider2D[] colls = Physics2D.OverlapCircleAll(p.center, p.range, p.layer);
        if (colls.Length == 0)
            return null;

        List<BaseCharacter> characters = new();
        foreach (var coll in colls)
        {
            if (coll == null) continue;
            if (coll.TryGetComponent<BaseCharacter>(out var character))
            {
                // 如果检测行是 -1 （表示全局查找：如猫尾草） 或当前敌人不在当前行才跳过
                if (p.row != -1 && character.Row != -1 && p.row != character.Row) continue;
                var zombie = character as BaseZombie;
                if (zombie != null)
                {
                    // 跳过已经死亡的僵尸
                    if (zombie.IsDead) continue;
                    // 跳过其他地图的
                    if (zombie.BelongMap != -1 && belongMap != zombie.BelongMap) continue;
                    // 如果无法检测到潜水但此时僵尸潜水则跳过
                    if (!p.divingDetect && zombie.diving) continue;
                    // 如果是在地下的矿工就跳过
                    if (zombie is DiggerZombie digger && digger.digging) continue;
                    // 如果可防空且僵尸在空中 或 不可防空且僵尸不在空中就添加该僵尸进检测列表
                    if (!(p.antiAirAndGround || (p.antiAir && zombie.flying) || (!p.antiAir && !zombie.flying))) continue;
                    if (zombie.WaitingStart) continue;
                }
                characters.Add(character);
            }
        }
        return characters;
    }
}
