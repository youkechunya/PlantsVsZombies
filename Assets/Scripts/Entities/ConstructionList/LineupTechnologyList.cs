using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/LineupTechnologyList")]
public class LineupTechnologyList : ScriptableObject
{
    /// <summary>
    /// 建造列表
    /// </summary>
    public List<TechnologyConfig> construction;
    /// <summary>
    /// 单位列表
    /// </summary>
    public List<TechnologyConfig> unit;
}
