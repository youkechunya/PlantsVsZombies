using UnityEngine;

/// <summary>
/// 计算类型
/// </summary>
public enum ModifierType
{
    /// <summary>
    /// 相加
    /// </summary>
    Add,
    /// <summary>
    /// 百分比
    /// </summary>
    Percent,
    /// <summary>
    /// 倍数
    /// </summary>
    Mutiple
}

public class AttributeModifier
{
    public readonly float value;
    public readonly ModifierType modifierType;
    // 来源
    public readonly GameObject source;
    public AttributeModifier(float value, ModifierType modifierType, GameObject source)
    {
        this.value = value;
        this.modifierType = modifierType;
        this.source = source;
    }
}
