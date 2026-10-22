using System;
using UnityEngine;

[Serializable]
public class BuffEffectEntry
{
    [Tooltip("效果逻辑模板")]
    public BuffEffectAsset asset;
    [Tooltip("效果参数配置")]
    public BuffEffectParam parameter;
}
