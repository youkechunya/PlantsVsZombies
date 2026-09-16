using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/FactionConfig")]
public class FactionConfig : ScriptableObject
{
    /// <summary>
    /// 大阵营
    /// </summary>
    public PlayerFaction playerFaction;

    /// <summary>
    /// 玩家具体阵营
    /// </summary>
    public FactionType playerFactionType;

    /// <summary>
    /// 可选卡片
    /// </summary>
    public List<SeedData> seedDatas;

    /// <summary>
    /// 可造建筑
    /// </summary>
    public LineupTechnologyList technologies;
}
