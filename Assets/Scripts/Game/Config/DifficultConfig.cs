using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/DifficultConfig")]
public class DifficultConfig : ScriptableObject
{
    /// <summary>
    /// 初始阳光倍率
    /// </summary>
    [Header("初始阳光倍率")]
    public float originSunMagnification = 1;
    /// <summary>
    /// 僵尸级别上限倍率
    /// </summary>
    [Header("僵尸级别上限倍率")]
    public float levelCapMagnification = 1;
    /// <summary>
    /// 僵尸每波的额外级别加成
    /// </summary>
    [Header("僵尸每波的额外级别加成")]
    public float extraLevelCap = 0;
    /// <summary>
    /// 僵尸基础血量加成
    /// </summary>
    [Header("僵尸基础血量加成")]
    public float zombieBaseHealthModifier = 1f;
    /// <summary>
    /// 手推车冷却时间
    /// </summary>
    [Header("手推车冷却时间")]
    public float wheelbarrowCooldown = 0;
    /// <summary>
    /// 难度名称
    /// </summary>
    [Header("难度名称")]
    public string difficultName;
    /// <summary>
    /// 颜色
    /// </summary>
    [Header("颜色")]
    public Color color;
}
