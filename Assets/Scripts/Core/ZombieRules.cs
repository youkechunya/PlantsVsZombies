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
}
