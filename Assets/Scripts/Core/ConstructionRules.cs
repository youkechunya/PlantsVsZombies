using System.Collections.Generic;

public static class ConstructionRules
{
    /// <summary>
    /// 限制建造的建筑
    /// </summary>
    public static readonly Dictionary<ConstructionType, int> limitExistConstructions = new()
    {

    };

    public static readonly HashSet<ConstructionType> breakPlantConstructions = new()
    {
        ConstructionType.BrainTombstone,
        ConstructionType.SpawnerTombstone,
        ConstructionType.HeavyTombstone,
        ConstructionType.Tombstone,
    };
}
