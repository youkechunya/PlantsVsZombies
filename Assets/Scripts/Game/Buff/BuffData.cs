using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/BuffData")]
public class BuffData : ScriptableObject
{
    [Header("基础信息")]
    public int buffId;
    public string buffName;

    [Header("效果持续时间")]
    // 效果持续时间
    public float effectDuration;
    // 多久触发一次效果
    public float tickInterval;

    [Header("堆叠规则")]
    public BuffStackType stackType;

    [Header("效果列表")]
    public List<BuffEffectEntry> effects = new();
}
