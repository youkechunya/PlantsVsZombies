using UnityEngine;

/// <summary>
/// 伤害修正比
/// </summary>
[CreateAssetMenu(menuName = "PVZ/RedAlert2/DamageModifier")]
public class DamageModifier : ScriptableObject
{
    [Header("填百分比")]
    [Header("对无甲")]
    public float none = 100.0f;
    [Header("对石甲")]
    public float stone = 100.0f;
    [Header("对混凝土")]
    public float concrete = 100.0f;
    [Header("对金属")]
    public float metal = 100.0f;

    public float GetModifier(ArmorType armorType)
    {
        return armorType switch
        {
            ArmorType.None => none / 100.0f,
            ArmorType.Stone => stone / 100.0f,
            ArmorType.Concrete => concrete / 100.0f,
            ArmorType.Metal => metal / 100.0f,
            _ => none,
        };
    }
}
