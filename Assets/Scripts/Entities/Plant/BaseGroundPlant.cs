using UnityEngine;

/// <summary>
/// µ×ÅÌÖ²Îï£¨Ë¯Á«/»¨ÅèµÈ£©
/// </summary>
public class BaseGroundPlant : BasePlant
{
    [SerializeField] private BasePlant plant;
    public BasePlant Plant
    {
        get { return plant; }
        set
        {
            plant = value;
            if (plant != null)
            {
                animator.speed = 0;
            }
            else
            {
                UpdateBuffStatus();
            }
        }
    }

    public override void UpdateBuffStatus()
    {
        if (plant != null)
        {
            UpdateColor(Color.white);
            return;
        }

        base.UpdateBuffStatus();
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public override void TakeDamage(GameObject attacker, int damage, Vector2 hitPoint, bool ignoreArmor = false, bool penetrate = false)
    {
        BasePlant pumpkin = GridManager.Instance.GetStackablePlant(cellPosition, typeof(Pumpkin));
        if (pumpkin != null)
        {
            pumpkin.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
            return;
        }

        if (Plant == null)
            base.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
        else
            Plant.TakeDamage(attacker, damage, hitPoint, ignoreArmor, penetrate);
    }

    public virtual void RemoveFromBaseGroundPlant()
    {
        if (Plant == null)
            return;

        Plant.baseGroundPlant = null;
        Plant = null;
    }
}
