using NUnit.Framework;

/// <summary>
/// GameState 测试。
/// 静态类状态会在用例之间残留，每个用例前必须重置。
/// </summary>
public class GameStateTests
{
    [SetUp]
    public void 每个用例前重置静态状态()
    {
        GameState.ClearUnitCounts();
        GameState.IsGameOver = false;
        GameState.PlayerFaction = GameFaction.Plant;
    }

    // ---------------- 植物 ----------------

    [Test]
    public void 植物加入之后计数为一()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        Assert.AreEqual(1, GameState.CountLimitExistPlant(PlantType.PeaShooter));
    }

    [Test]
    public void 没加过的植物计数为零()
    {
        Assert.AreEqual(0, GameState.CountLimitExistPlant(PlantType.PeaShooter));
    }

    [Test]
    public void 植物重复加入计数累加()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        Assert.AreEqual(2, GameState.CountLimitExistPlant(PlantType.PeaShooter));
    }

    [Test]
    public void 植物移除一次计数减一()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.RemoveLimitExistPlant(PlantType.PeaShooter);
        Assert.AreEqual(1, GameState.CountLimitExistPlant(PlantType.PeaShooter));
    }

    [Test]
    public void 植物移到最后计数归零且不出现负数()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.RemoveLimitExistPlant(PlantType.PeaShooter);
        GameState.RemoveLimitExistPlant(PlantType.PeaShooter); // 多移除一次不应变负

        Assert.AreEqual(0, GameState.CountLimitExistPlant(PlantType.PeaShooter));
    }

    // ---------------- 僵尸 ----------------

    [Test]
    public void 僵尸加入之后计数为一()
    {
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);
        Assert.AreEqual(1, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    [Test]
    public void 没加过的僵尸计数为零()
    {
        Assert.AreEqual(0, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    [Test]
    public void 僵尸重复加入计数累加()
    {
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);
        Assert.AreEqual(2, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    [Test]
    public void 僵尸移除后计数归零()
    {
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);
        GameState.RemoveLimitExistZombie(ZombieType.RegularZombie);
        Assert.AreEqual(0, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    [Test]
    public void 僵尸移到最后不出现负数()
    {
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);
        GameState.RemoveLimitExistZombie(ZombieType.RegularZombie);
        GameState.RemoveLimitExistZombie(ZombieType.RegularZombie);

        Assert.AreEqual(0, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    // ---------------- 上限判断 ----------------

    [Test]
    public void 未配置上限的植物永远不算达上限()
    {
        // PeaShooter 不在 limitExistPlant 里，哪怕场上 100 个也不应达上限
        for (int i = 0; i < 100; i++)
            GameState.AddLimitExistPlant(PlantType.PeaShooter);

        Assert.IsFalse(GameState.IsPlantAtLimit(PlantType.PeaShooter));
    }

    [Test]
    public void 未配置上限的僵尸永远不算达上限()
    {
        for (int i = 0; i < 100; i++)
            GameState.AddLimitExistZombie(ZombieType.RegularZombie);

        Assert.IsFalse(GameState.IsZombieAtLimit(ZombieType.RegularZombie));
    }

    [Test]
    public void 植物达到上限后判定为达上限()
    {
        // CobCannon 在 limitExistPlant 里配置为 1
        GameState.AddLimitExistPlant(PlantType.CobCannon);
        Assert.IsTrue(GameState.IsPlantAtLimit(PlantType.CobCannon));
    }

    [Test]
    public void 植物移除后不再达上限()
    {
        GameState.AddLimitExistPlant(PlantType.CobCannon);
        GameState.RemoveLimitExistPlant(PlantType.CobCannon);
        Assert.IsFalse(GameState.IsPlantAtLimit(PlantType.CobCannon));
    }

    [Test]
    public void 上限大于一的植物要到数量才判达上限()
    {
        // Imitater 在 limitExistPlant 里配置为 3
        GameState.AddLimitExistPlant(PlantType.Imitater);
        GameState.AddLimitExistPlant(PlantType.Imitater);
        Assert.IsFalse(GameState.IsPlantAtLimit(PlantType.Imitater));

        GameState.AddLimitExistPlant(PlantType.Imitater);
        Assert.IsTrue(GameState.IsPlantAtLimit(PlantType.Imitater));
    }

    [Test]
    public void 僵尸达到上限后判定为达上限()
    {
        // BlackFootballZombie 在 limitExistZombie 里配置为 1
        GameState.AddLimitExistZombie(ZombieType.BlackFootballZombie);
        Assert.IsTrue(GameState.IsZombieAtLimit(ZombieType.BlackFootballZombie));
    }

    [Test]
    public void 僵尸移除后不再达上限()
    {
        GameState.AddLimitExistZombie(ZombieType.BlackFootballZombie);
        GameState.RemoveLimitExistZombie(ZombieType.BlackFootballZombie);
        Assert.IsFalse(GameState.IsZombieAtLimit(ZombieType.BlackFootballZombie));
    }

    /// <summary>
    /// 回归测试：旧实现用 limitExistPlant[type] 直接索引，
    /// 未配置的植物会抛 KeyNotFoundException。必须用 TryGetValue。
    /// </summary>
    [Test]
    public void 查询未配置上限的植物不抛异常()
    {
        Assert.DoesNotThrow(() => GameState.IsPlantAtLimit(PlantType.PeaShooter));
    }

    [Test]
    public void 查询未配置上限的僵尸不抛异常()
    {
        Assert.DoesNotThrow(() => GameState.IsZombieAtLimit(ZombieType.RegularZombie));
    }

    // ---------------- 隔离与清空 ----------------

    [Test]
    public void 植物与僵尸计数互不影响()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);

        GameState.RemoveLimitExistPlant(PlantType.PeaShooter);

        Assert.AreEqual(0, GameState.CountLimitExistPlant(PlantType.PeaShooter));
        Assert.AreEqual(1, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    [Test]
    public void 清空之后植物与僵尸计数全部归零()
    {
        GameState.AddLimitExistPlant(PlantType.PeaShooter);
        GameState.AddLimitExistZombie(ZombieType.RegularZombie);

        GameState.ClearUnitCounts();

        Assert.AreEqual(0, GameState.CountLimitExistPlant(PlantType.PeaShooter));
        Assert.AreEqual(0, GameState.CountLimitExistZombie(ZombieType.RegularZombie));
    }

    // ---------------- 其他状态 ----------------

    [Test]
    public void 游戏结束标志可读写()
    {
        Assert.IsFalse(GameState.IsGameOver);
        GameState.IsGameOver = true;
        Assert.IsTrue(GameState.IsGameOver);
    }

    [Test]
    public void 阵营可读写()
    {
        Assert.AreEqual(GameFaction.Plant, GameState.PlayerFaction);
        GameState.PlayerFaction = GameFaction.Zombie;
        Assert.AreEqual(GameFaction.Zombie, GameState.PlayerFaction);
    }
}
