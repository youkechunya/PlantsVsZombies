using System;
using System.Collections.Generic;

/// <summary>
/// 跨模块共享的游戏状态。
/// 放在最底层，避免各模块为了读一个标志而互相依赖。
/// 之前这些内容都是放在某个单例里然后让其他单例引用单例，耦合度太太太高了
/// </summary>
public static class GameState
{
    /// <summary>
    /// 玩家所属方（植物 / 僵尸）
    /// </summary>
    public static GameFaction PlayerFaction { get; set; }

    /// <summary>
    /// 游戏是否结束了
    /// </summary>
    public static bool IsGameOver { get; set; }

    private static readonly Dictionary<PlantType, int> plantCounts = new();

    public static void AddLimitExistPlant(PlantType type)
        => plantCounts[type] = plantCounts.TryGetValue(type, out var c) ? c + 1 : 1;

    public static void RemoveLimitExistPlant(PlantType type)
    {
        if (!plantCounts.TryGetValue(type, out var c))
            return;
        if (c <= 1)
            plantCounts.Remove(type);
        else
            plantCounts[type] = c - 1;
    }

    public static int CountLimitExistPlant(PlantType type)
        => plantCounts.TryGetValue(type, out var c) ? c : 0;

    public static bool IsPlantAtLimit(PlantType type)
        => PlantRules.limitExistPlant.TryGetValue(type, out var max)
           && CountLimitExistPlant(type) >= max;


    private static readonly Dictionary<ZombieType, int> zombieCounts = new();

    public static void AddLimitExistZombie(ZombieType type)
        => zombieCounts[type] = zombieCounts.TryGetValue(type, out var c) ? c + 1 : 1;

    public static void RemoveLimitExistZombie(ZombieType type)
    {
        if (!zombieCounts.TryGetValue(type, out var c)) return;
        if (c <= 1) zombieCounts.Remove(type);
        else zombieCounts[type] = c - 1;
    }

    public static int CountLimitExistZombie(ZombieType type)
        => zombieCounts.TryGetValue(type, out var c) ? c : 0;

    public static bool IsZombieAtLimit(ZombieType type)
        => ZombieRules.limitExistZombie.TryGetValue(type, out var max)
           && CountLimitExistZombie(type) >= max;

    private static readonly Dictionary<ConstructionType, int> constructionCounts = new();

    public static void AddLimitExistConstruction(ConstructionType type)
        => constructionCounts[type] = constructionCounts.TryGetValue(type, out var c) ? c + 1 : 1;

    public static void RemoveLimitExistConstruction(ConstructionType type)
    {
        if (!constructionCounts.TryGetValue(type, out var c)) return;
        if (c <= 1) constructionCounts.Remove(type);
        else constructionCounts[type] = c - 1;
    }

    public static int CountLimitExistConstruction(ConstructionType type)
        => constructionCounts.TryGetValue(type, out var c) ? c : 0;

    public static bool IsConstructionAtLimit(ConstructionType type)
        => ConstructionRules.limitExistConstructions.TryGetValue(type, out var max)
           && CountLimitExistConstruction(type) >= max;

    public static void ClearUnitCounts()
    {
        plantCounts.Clear();
        zombieCounts.Clear();
        constructionCounts.Clear();
    }
}
