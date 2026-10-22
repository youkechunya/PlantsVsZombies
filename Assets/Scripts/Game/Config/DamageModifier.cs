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
    [Header("对布甲")]
    public float flak = 100.0f;
    [Header("对铁甲")]
    public float plate = 100.0f;
    [Header("对轻甲")]
    public float light = 100.0f;
    [Header("对中甲")]
    public float medium = 100.0f;
    [Header("对重甲")]
    public float heavy = 100.0f;

    public float GetModifier(ArmorType armorType)
    {
        return armorType switch
        {
            ArmorType.None => none / 100.0f,
            ArmorType.Flak => flak / 100.0f,
            ArmorType.Plate => plate / 100.0f,
            ArmorType.Light => light / 100.0f,
            ArmorType.Medium => medium / 100.0f,
            ArmorType.Heavy => heavy / 100.0f,
            _ => none,
        };
    }
}
