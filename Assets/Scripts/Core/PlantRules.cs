using System.Collections.Generic;

public static class PlantRules
{
    /// <summary>
    /// 对于植物指挥官不需要贡献点的植物
    /// </summary>
    public static readonly List<PlantType> noContributeNeeded = new()
    {
        PlantType.LilyPad,
        PlantType.BaseRequired,
        PlantType.CoffeeBean,
        PlantType.Stackable,
        PlantType.LowFly,
        PlantType.HighFly
    };
    /// <summary>
    /// 对于植物指挥官的最高优先级保留植物
    /// </summary>
    public static readonly List<PlantCategory> topPriorityKeepPlant = new()
    {
        PlantCategory.FrontAttack,
        PlantCategory.CenterAttack, 
        PlantCategory.RearAttack
    };

    /// <summary>
    /// 不可被手推车移走的植物
    /// </summary>
    public static readonly HashSet<PlantType> unPickablePlant = new()
    {
        PlantType.Gravebuster,
        PlantType.LilyPad,
        PlantType.Aquatic,
        PlantType.LowFly,
        PlantType.HighFly
    };

    public static bool IsUnPickablePlant(PlantType plantType)
    {
        return unPickablePlant.Contains(plantType);
    }
}
