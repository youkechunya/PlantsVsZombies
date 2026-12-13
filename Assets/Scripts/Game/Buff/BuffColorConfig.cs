// BuffColorConfig.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Buff/BuffColorConfig")]
public class BuffColorConfig : ScriptableObject
{
    [System.Serializable]
    public class BuffColorRule
    {
        public string ruleName;
        public List<BuffType> requiredBuffs = new(); 
        public List<BuffType> forbiddenBuffs = new(); 
        public Color displayColor = Color.white;
        public int priority = 0;
    }

    public List<BuffColorRule> rules = new();

    public Color GetColor(System.Func<BuffType, bool> hasBuffFunc)
    {
        // 按优先级从高到低排序
        var sortedRules = new List<BuffColorRule>(rules);
        sortedRules.Sort((a, b) => b.priority.CompareTo(a.priority));

        foreach (var rule in sortedRules)
        {
            if (IsMatch(rule, hasBuffFunc))
            {
                return rule.displayColor;
            }
        }

        return Color.white;
    }

    private bool IsMatch(BuffColorRule rule, System.Func<BuffType, bool> hasBuffFunc)
    {
        foreach (var required in rule.requiredBuffs)
        {
            if (!hasBuffFunc(required))
                return false;
        }

        foreach (var forbidden in rule.forbiddenBuffs)
        {
            if (hasBuffFunc(forbidden))
                return false;
        }

        return true;
    }
}
