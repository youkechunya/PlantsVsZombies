using System.Collections.Generic;

public static class ZombieRules
{
    /// <summary>
    /// 不可在墓碑上生成的僵尸
    /// </summary>
    public static readonly HashSet<ZombieType> unspawnableInTombstone = new()
    {
        // Boss级僵尸
        ZombieType.DrZomboss,
        // 史诗僵尸
        ZombieType.ArmoredGargantuar,
        ZombieType.BlackFootballZombie,
        // 水域僵尸
        ZombieType.SnorkelZombie,
        ZombieType.DolphinriderZombie,
        // 特殊僵尸
        ZombieType.DiggerZombie,
        ZombieType.Zamboni,
        ZombieType.BalloonZombie,
        ZombieType.CatapultZombie,
        ZombieType.Imp,
        ZombieType.Gargantuar,
        ZombieType.GigaGargantuar
    };

    /// <summary>
    /// 可在水域生成的僵尸
    /// </summary>
    public static readonly HashSet<ZombieType> swimmableZombie = new()
    {
        ZombieType.RegularZombie,
        ZombieType.FlagZombie,
        ZombieType.ConeHeadZombie,
        ZombieType.BucketHeadZombie,
        ZombieType.SnorkelZombie,
        ZombieType.DolphinriderZombie,
        ZombieType.BalloonZombie
    };

    /// <summary>
    /// 只能在水域出现的僵尸
    /// </summary>
    public static readonly HashSet<ZombieType> spawnOnPoolOnly = new()
    {
        ZombieType.SnorkelZombie,
        ZombieType.DolphinriderZombie
    };

    /// <summary>
    /// 限制出场数的僵尸
    /// </summary>
    public static readonly Dictionary<ZombieType, int> limitExistZombie = new()
    {
        [ZombieType.BlackFootballZombie] = 1,
        [ZombieType.ArmoredGargantuar] = 1,
        [ZombieType.DrZomboss] = 1,
    };


    /// <summary>
    /// 生产型建筑
    /// </summary>
    public static readonly HashSet<ConstructionType> produceConstruction = new()
    {
        ConstructionType.BrainTombstone,
    };

    public static readonly HashSet<ConstructionType> defenceConstruction = new()
    {
        ConstructionType.HeavyTombstone,
    };

    public static readonly HashSet<ConstructionType> attackableConstruction = new()
    {
        ConstructionType.SpawnerTombstone,
    };

    /// <summary>
    /// 不参与“出怪类型”随机的僵尸
    /// </summary>
    public static readonly HashSet<ZombieType> notSelectableZombie = new()
    {
        ZombieType.FlagZombie,
        ZombieType.DrZomboss,
        ZombieType.BackupDancer,
        ZombieType.Imp,
        ZombieType.Bobsled,
        ZombieType.YetiZombie,
        ZombieType.DuckyTubeZombie,
        ZombieType.PeashooterZombie,
        ZombieType.WallnutZombie,
        ZombieType.JalapenoZombie,
        ZombieType.GatlinPeaZombie,
        ZombieType.SquashZombie,
        ZombieType.TallNutZombie,
        ZombieType.BungiZombie,
    };

    public static readonly Dictionary<ZombieType, int> minAppearRound = new()
    {
        [ZombieType.Gargantuar] = 3,
        [ZombieType.GigaGargantuar] = 7,
        [ZombieType.ArmoredGargantuar] = 11,
        [ZombieType.BlackFootballZombie] = 11,
    };

    public static int GetMinAppearRound(ZombieType type)
        => minAppearRound.TryGetValue(type, out int r) ? r : 1;
}
