using UnityEngine;

/// <summary>
/// 伤害修正比
/// </summary>
[CreateAssetMenu(menuName = "PVZ/RedAlert2/DamageModifier")]
public class DamageModifier : ScriptableObject
{
    [Header("对无甲")]
    public float none;
    [Header("对布甲")]
    public float flak;
    [Header("对铁甲")]
    public float plate;
    [Header("对轻甲")]
    public float light;
    [Header("对中甲")]
    public float medium;
    [Header("对重甲")]
    public float heavy;
    [Header("对木甲")]
    public float wood;
    [Header("对钢铁")]
    public float steel;
    [Header("对混凝土")]
    public float concrete;
}
