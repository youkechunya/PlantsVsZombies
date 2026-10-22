using System.Collections.Generic;
using UnityEngine;

public class BaseBuff
{
    public BuffData buffData;

    /// <summary>
    /// 施加者
    /// </summary>
    public BaseCharacter caster;
    /// <summary>
    /// 施加目标
    /// </summary>
    public BaseCharacter target;

    public float remainDuration;
    public float tickTimer;

    public int Layer { get; private set; } = 1;

    public List<IBuffEffect> effects;

    public BaseBuff(BuffData buffData, BaseCharacter caster, BaseCharacter target)
    {
        this.buffData = buffData;
        this.caster = caster;
        this.target = target;
        remainDuration = buffData.effectDuration;
        tickTimer = buffData.tickInterval;

        effects = new(buffData.effects.Count);
        foreach (var entry in buffData.effects)
        {
            if (entry.asset == null)
            {
                Debug.LogWarning($"[BaseBuff] 警告：{buffData.buffName} 中存在 effect.asset 为空的条目！");
                continue;
            }
            effects.Add(entry.asset.CreateInstance(entry.parameter));
        }
    }

    public void OnUpdate(float deltaTime)
    {
        if (buffData.effectDuration > 0)
        {
            remainDuration -= deltaTime;
        }

        if (buffData.tickInterval > 0)
        {
            tickTimer -= deltaTime;
            if (tickTimer <= 0)
            {
                tickTimer += buffData.tickInterval;
                OnTick();
            }
        }
    }

    public void OnAdd()
    {
        foreach (var effect in effects)
        {
            effect.OnAdd(this);
        }
    }

    private void OnTick()
    {
        foreach (var effect in effects)
        {
            effect.OnTick(this);
        }
    }

    public void OnRemove()
    {
        foreach (var effect in effects)
        {
            effect.OnRemove(this);
        }
    }

    public void RefreshDuration() => remainDuration = buffData.effectDuration;

    public void AddLayer()
    {
        Layer++;
        foreach (var effect in effects)
        {
            effect.OnLayerIncrease(this);
        }
    }
}
