using UnityEngine;

/// <summary>
/// µ×ÅÌÖ²Îï£¨Ë¯Á«/»¨ÅèµÈ£©
/// </summary>
public class BaseGroundPlant : BasePlant
{
    private readonly AttributeModifier hasPlant = new(0, ModifierType.Mutiple, null);
    private bool zeroSpeed;

    [SerializeField] private BasePlant plant;
    public BasePlant Plant
    {
        get { return plant; }
        set
        {
            plant = value;
            if (plant != null)
            {
                if (zeroSpeed)
                    return;

                zeroSpeed = true;
                masterSpeed.AddModifier(hasPlant);
            }
            else
            {
                if (!zeroSpeed)
                    return;

                zeroSpeed = false;
                masterSpeed.RemoveModifier(hasPlant);
            }
            UpdateSpeed();
        }
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, DamageType damageType)
    {
        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(typeof(Pumpkin), CellPosition);
        if (pumpkin != null)
        {
            pumpkin.TakeDamage(attacker, damage, hitPoint, damageType);
            return;
        }

        if (Plant == null)
            base.TakeDamage(attacker, damage, hitPoint, damageType);
        else
            Plant.TakeDamage(attacker, damage, hitPoint, damageType);
    }

    public virtual void RemoveFromBaseGroundPlant()
    {
        if (Plant == null)
            return;

        Plant.baseGroundPlant = null;
        Plant = null;
    }
}
