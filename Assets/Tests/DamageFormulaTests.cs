using NUnit.Framework;

/// <summary>
/// 伤害公式测试。重点不是“算得对不对”，而是锁住运算顺序与取整时机。
/// </summary>
public class DamageFormulaTests
{
    [Test]
    public void 无加成时原样返回()
    {
        Assert.AreEqual(100, DamageFormula.Apply(100, false, 1f, false));
    }

    [Test]
    public void 护甲削减三分之一()
    {
        // 100 / 1.5 = 66.67 -> 截断为 66
        Assert.AreEqual(66, DamageFormula.Apply(100, true, 1f, false));
    }

    [Test]
    public void 防御二等于减半()
    {
        Assert.AreEqual(50, DamageFormula.Apply(100, false, 2f, false));
    }

    [Test]
    public void 脆弱翻倍()
    {
        Assert.AreEqual(200, DamageFormula.Apply(100, false, 1f, true));
    }

    [Test]
    public void 运算顺序_护甲到防御到脆弱()
    {
        // 正确顺序：5 / 1.5 = 3.33 -> 3；3 / 2 = 1.5 -> 1；1 * 2 = 2
        // 若把“脆弱翻倍”挪到防御之前：5 -> 3；3 * 2 = 6；6 / 2 = 3（结果不同）
        Assert.AreEqual(2, DamageFormula.Apply(5, true, 2f, true));
    }

    [Test]
    public void 保底一点伤害_带护甲()
    {
        // 1 / 1.5 = 0.67 -> 0，保底为 1
        Assert.AreEqual(1, DamageFormula.Apply(1, true, 1f, false));
    }

    [Test]
    public void 保底一点伤害_无加成()
    {
        Assert.AreEqual(1, DamageFormula.Apply(1, false, 1f, false));
    }
}
