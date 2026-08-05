using System.Collections.Generic;
using UnityEngine;

public static class BuffLibrary
{
    private static Dictionary<BuffType, BuffData> buffDict;
    private static bool isInitialized = false;

    public static void Initialize(List<BuffData> buffList)
    {
        if (isInitialized) return;

        buffDict = new Dictionary<BuffType, BuffData>();
        foreach (var data in buffList)
        {
            var type = (BuffType)data.buffId;
            if (!buffDict.ContainsKey(type))
                buffDict.Add(type, data);
            else
                Debug.LogError($"重复的Buff ID: {data.buffId}");
        }
        isInitialized = true;
    }

    public static BuffData GetBuff(BuffType type)
    {
        if (!isInitialized)
        {
            Debug.LogError("BuffLibrary未初始化！请在游戏启动时调用 Initialize()");
            return null;
        }
        return buffDict.TryGetValue(type, out var data) ? data : null;
    }
}