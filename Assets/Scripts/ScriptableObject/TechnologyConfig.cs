using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/RedAlert2/TechnologyConfig")]
public class TechnologyConfig : ScriptableObject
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
    /// 科技类型
    /// </summary>
    public TechnologyType technologyType;

    /// <summary>
    /// 解锁所需科技
    /// </summary>
    public List<TechnologyType> requiredTechnology;

    /// <summary>
    /// 是否需要电力运行
    /// </summary>
    public bool needPower;
}
