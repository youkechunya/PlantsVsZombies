using System;
using UnityEngine;

[Serializable]
public class BuffEffectParam
{
    [Header("伤害类型")]
    public DamageType damageType;

    [Header("修改器类型")]
    public ModifierType modifierType;

    [Header("数值")]
    public float value;
}
