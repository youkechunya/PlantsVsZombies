using NUnit.Framework;

/// <summary>
/// GameState 测试。
/// 它是静态类，状态会在用例之间残留，所以每个用例前都要重置。
/// </summary>
public class GameStateTests
{
    [SetUp]
    public void 每个用例前重置静态状态()
    {
        GameState.ClearOnlyOneUnits();
        GameState.IsGameOver = false;
        GameState.PlayerFaction = GameFaction.Plant;
    }

    [Test]
    public void 加入之后存在()
    {
        GameState.AddOnlyOneUnit(typeof(string));
        Assert.IsTrue(GameState.ExistOnlyOneUnit(typeof(string)));
    }

    [Test]
    public void 没加过的不存在()
    {
        Assert.IsFalse(GameState.ExistOnlyOneUnit(typeof(string)));
    }

    [Test]
    public void 移除之后不存在()
    {
        GameState.AddOnlyOneUnit(typeof(string));
        GameState.RemoveOnlyOneUnit(typeof(string));
        Assert.IsFalse(GameState.ExistOnlyOneUnit(typeof(string)));
    }

    [Test]
    public void 重复加入不报错且只算一个()
    {
        GameState.AddOnlyOneUnit(typeof(string));
        GameState.AddOnlyOneUnit(typeof(string));

        Assert.IsTrue(GameState.ExistOnlyOneUnit(typeof(string)));

        // 只移除一次就应该彻底移除，说明 HashSet 没有存两份
        GameState.RemoveOnlyOneUnit(typeof(string));
        Assert.IsFalse(GameState.ExistOnlyOneUnit(typeof(string)));
    }

    [Test]
    public void 清空之后全部消失()
    {
        GameState.AddOnlyOneUnit(typeof(string));
        GameState.AddOnlyOneUnit(typeof(int));

        GameState.ClearOnlyOneUnits();

        Assert.IsFalse(GameState.ExistOnlyOneUnit(typeof(string)));
        Assert.IsFalse(GameState.ExistOnlyOneUnit(typeof(int)));
    }

    /// <summary>
    /// 这条是给“搬家丢了空值守卫”那个 bug 用的。
    /// 旧实现里 Add(null) 会被忽略，新实现会把 null 塞进集合。
    /// </summary>
    [Test]
    public void 加入空值应被忽略()
    {
        GameState.AddOnlyOneUnit(null);

        Assert.IsFalse(GameState.ExistOnlyOneUnit(null),
            "null 不应进入集合，否则 ExistOnlyOneUnit(null) 会返回 true");
    }

    [Test]
    public void 查询空值返回假()
    {
        Assert.IsFalse(GameState.ExistOnlyOneUnit(null));
    }

    [Test]
    public void 移除空值不抛异常()
    {
        Assert.DoesNotThrow(() => GameState.RemoveOnlyOneUnit(null));
    }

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
