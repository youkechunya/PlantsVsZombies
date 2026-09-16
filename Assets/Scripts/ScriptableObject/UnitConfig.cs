using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/RedAlert2/UnitConfig")]
public class UnitConfig : ScriptableObject
{
    /// <summary>
    /// 名称
    /// </summary>
    public string technologyName;

    /// <summary>
    /// 预制体
    /// </summary>
    public GameObject prefab;

    /// <summary>
    /// 侧边栏图标
    /// </summary>
    public Sprite icon;

    /// <summary>
    /// 价格
    /// </summary>
    public int cost;

    /// <summary>
    /// 解锁所需科技
    /// </summary>
    public List<TechnologyType> requiredTechnology;
}
