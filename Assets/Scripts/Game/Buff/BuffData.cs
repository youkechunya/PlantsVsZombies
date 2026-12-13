using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/BuffData")]
public class BuffData : ScriptableObject
{
    [Header("基础信息")]
    public int buffId;
    public string buffName;

    /// <summary>
    /// 效果持续时间
    /// </summary>
    [Header("效果持续时间")]
    public float effectDuration;
    /// <summary>
    /// 多久触发一次效果
    /// </summary>
    [Header("多久触发一次效果")]
    public float tickInterval;

    [Header("堆叠规则")]
    public BuffStackType stackType;

    /// <summary>
    /// 叠到多少层才算生效，低于这个层数不变色
    /// </summary>
    [Header("叠到多少层才算生效，低于这个层数不变色")]
    public int displayMinLayer;

    [Header("效果列表")]
    public List<BuffEffectEntry> effects = new();
}
