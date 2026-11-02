using System.Diagnostics;

/// <summary>
/// 伤害结算公式。
/// </summary>
public static class DamageFormula
{
    /// <summary>
    /// 结算一次伤害：护甲削减 → 防御削减 → 脆弱翻倍 → 保底 1 点。
    /// </summary>
    /// <param name="damage">原始伤害</param>
    /// <param name="armored">是否带护甲（额外削减约 33%）</param>
    /// <param name="defense">防御值，1 表示无减免</param>
    /// <param name="fragile">是否脆弱（结算后翻倍）</param>
    public static int Apply(int damage, bool armored, float defense, bool fragile)
    {
        // 护甲计算
        if (armored)
        {
            damage = (int)(damage / 1.5f);
        }

        // 防御值计算
        damage = (int)(damage / defense);

        // 脆弱翻倍（在防御之后）
        if (fragile)
        {
            damage *= 2;
        }

        // 保底 1 点伤害
        return damage == 0 ? 1 : damage;
    }
}
