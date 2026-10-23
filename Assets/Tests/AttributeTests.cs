using NUnit.Framework;
using UnityEngine;

public class AttributeTests
{
    [Test]
    public void 无修饰符时返回基础值()
    {
        Assert.AreEqual(20f, new Attribute(20f).GetValue(), 0.0001f);
    }

    [Test]
    public void Add_类型直接相加()
    {
        var attr = new Attribute(20f);
        attr.AddModifier(new AttributeModifier(5f, ModifierType.Add, null));
        Assert.AreEqual(25f, attr.GetValue(), 0.0001f);
    }

    [Test]
    public void Percent_类型乘加法()
    {
        var attr = new Attribute(20f);
        attr.AddModifier(new AttributeModifier(0.5f, ModifierType.Percent, null));
        Assert.AreEqual(30f, attr.GetValue(), 0.0001f);
    }

    [Test]
    public void Mutiple_类型连乘()
    {
        var attr = new Attribute(20f);
        attr.AddModifier(new AttributeModifier(1.25f, ModifierType.Mutiple, null));
        Assert.AreEqual(25f, attr.GetValue(), 0.0001f);
    }

    [Test]
    public void 三种修饰符混合()
    {
        var attr = new Attribute(20f);
        attr.AddModifier(new AttributeModifier(5f, ModifierType.Add, null));
        attr.AddModifier(new AttributeModifier(0.5f, ModifierType.Percent, null));
        attr.AddModifier(new AttributeModifier(1.25f, ModifierType.Mutiple, null));
        // (20 + 5) * (1 + 0.5) * 1.25 = 46.875
        Assert.AreEqual(46.875f, attr.GetValue(), 0.0001f);
    }

    [Test]
    public void 移除修饰符后恢复()
    {
        var attr = new Attribute(20f);
        var mod = new AttributeModifier(5f, ModifierType.Add, null);
        attr.AddModifier(mod);
        attr.RemoveModifier(mod);
        Assert.AreEqual(20f, attr.GetValue(), 0.0001f);
    }

    [Test]
    public void 按来源批量移除()
    {
        var goA = new GameObject("A");
        var goB = new GameObject("B");
        var attr = new Attribute(20f);
        attr.AddModifier(new AttributeModifier(5f, ModifierType.Add, goA));
        attr.AddModifier(new AttributeModifier(10f, ModifierType.Add, goA));
        attr.AddModifier(new AttributeModifier(100f, ModifierType.Add, goB));

        attr.RemoveObjectAllModifier(goA);

        Assert.AreEqual(120f, attr.GetValue(), 0.0001f);
    }
}
