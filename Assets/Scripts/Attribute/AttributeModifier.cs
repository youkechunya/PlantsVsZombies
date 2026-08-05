using UnityEngine;

public class AttributeModifier
{
    public readonly float value;
    public readonly ModifierType modifierType;
    // À´Ô´
    public readonly GameObject source;
    public AttributeModifier(float value, ModifierType modifierType, GameObject source)
    {
        this.value = value;
        this.modifierType = modifierType;
        this.source = source;
    }
}
