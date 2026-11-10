using UnityEngine;

public class Pot : BaseGroundPlant
{
    protected bool plantOriginFirepower;
    protected bool plantOriginArmor;
    protected bool plantOriginSpeed;

    protected override void AddPlantEvent()
    {
        plantOriginFirepower = Plant.GetFirepower;
        plantOriginArmor = Plant.getArmor;
        plantOriginSpeed = Plant.GetSpeed;
        Plant.GetFirepower = GetFirepower;
        Plant.getArmor = getArmor;
        Plant.GetSpeed = GetSpeed;
    }

    protected override void RemovePlantEvent()
    {
        Plant.GetFirepower = plantOriginFirepower;
        Plant.getArmor = plantOriginArmor;
        Plant.GetSpeed = plantOriginSpeed;
    }
}
