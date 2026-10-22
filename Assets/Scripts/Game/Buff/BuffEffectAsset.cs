using UnityEngine;

public abstract class BuffEffectAsset : ScriptableObject
{
    /// <summary>
    /// 运行时创建效果实例，传入 Buff 配置的参数
    /// </summary>
    /// <param name="parameter"></param>
    /// <returns></returns>
    public abstract IBuffEffect CreateInstance(BuffEffectParam parameter);
}
