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

    /// <summary>
    /// 唯一性单位哈希表
    /// </summary>
    private static readonly HashSet<Type> onlyOneUnits = new();
    public static void AddOnlyOneUnit(Type unit)
    {
        if (unit == null) return;
        onlyOneUnits.Add(unit);
    }

    public static void RemoveOnlyOneUnit(Type unit)
    {
        if (unit == null) return;
        onlyOneUnits.Remove(unit);
    }

    public static bool ExistOnlyOneUnit(Type unit)
    {
        if (unit == null) return false;
        return onlyOneUnits.Contains(unit);
    }
    public static void ClearOnlyOneUnits() => onlyOneUnits.Clear();
}
