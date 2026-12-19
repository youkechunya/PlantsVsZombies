using System.Collections.Generic;
using UnityEngine;

public class Attribute
{
    /// <summary>
    /// 固定值
    /// </summary>
    public float baseValue;
    private readonly List<AttributeModifier> modifiers = new();
    private bool dirtyRead;
    private float finalValue;

    public Attribute(float value)
    {
        baseValue = value;
        finalValue = value;
    }

    public float GetValue()
    {
        if (dirtyRead)
        {
            CalculateValue();
            dirtyRead = false;
        }
        return finalValue;
    }

    public void AddModifier(AttributeModifier modifier)
    {
        modifiers.Add(modifier);
        dirtyRead = true;
    }

    public void RemoveModifier(AttributeModifier modifier)
    {
        modifiers.Remove(modifier);
        dirtyRead = true;
    }

    public void RemoveObjectAllModifier(Object source)
    {
        modifiers.RemoveAll(m => m.source == source);
        dirtyRead = true;
    }

    private void CalculateValue()
    {
        float _finalValue = baseValue;
        float sumPercent = 0f;
        float multiple = 1f;
        foreach (var modifier in modifiers)
        {
            switch (modifier.modifierType)
            {
                case ModifierType.Add:
                    _finalValue += modifier.value;
                    break;
                case ModifierType.Percent:
                    sumPercent += modifier.value;
                    break;
                case ModifierType.Mutiple:
                    multiple *= modifier.value;
                    break;
            }
        }
        _finalValue *= (1 + sumPercent);
        _finalValue *= multiple;
        finalValue = _finalValue;
    }

    public void ResetValue()
    {
        dirtyRead = false;
        modifiers.Clear();
        finalValue = baseValue;
    }
}
