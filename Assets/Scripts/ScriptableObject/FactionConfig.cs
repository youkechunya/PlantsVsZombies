using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/FactionConfig")]
public class FactionConfig : ScriptableObject
{
    /// <summary>
    /// 玩家阵营
    /// </summary>
    public PlayerFactionType playerFaction;

    /// <summary>
    /// 可选卡片
    /// </summary>
    public List<SeedData> seedDatas;

    /// <summary>
    /// 可造建筑
    /// </summary>
    public LineupTechnologyList technologies;
}
