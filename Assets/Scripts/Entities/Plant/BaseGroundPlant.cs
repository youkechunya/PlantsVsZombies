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
            return;

        base.UpdateBuffStatus();
    }

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    public virtual void RemoveFromBaseGroundPlant()
    {
        if (Plant == null)
            return;

        Plant.baseGroundPlant = null;
        Plant = null;
    }
}
