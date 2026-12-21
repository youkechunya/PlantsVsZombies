using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    private BaseCharacter character;
    private readonly List<BaseBuff> activeBuffs = new();
    private readonly List<BaseBuff> toRemove = new();
    private readonly List<BaseBuff> tempBuffList = new();

    public BuffColorConfig colorConfig;
    private Color cachedColor;
    private bool colorDirty = true;

    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
    }

    private void OnEnable()
    {
        RemoveAllBuff();
        colorDirty = true;
    }

    private void Update()
    {
        if (activeBuffs.Count <= 0) return;

        toRemove.Clear();

        for (int i = 0; i < activeBuffs.Count; i++)
        {
            var buff = activeBuffs[i];
            buff.OnUpdate(Time.deltaTime);

            if (buff.remainDuration <= 0 && buff.buffData.effectDuration > 0)
            {
                toRemove.Add(buff);
            }
        }

        if (toRemove.Count > 0)
        {
            foreach (var buff in toRemove)
            {
                RemoveBuff(buff);
            }
        }
    }

    private void LateUpdate()
    {
        if (colorDirty)
        {
            UpdateColor();
        }
    }

    private void OnDisable()
    {
        RemoveAllBuff();
    }

    public void AddBuff(BuffType buffType, BaseCharacter caster)
    {
        if (!character.Controllable)
            return;

        if (!CanApplyBuff(buffType))
            return;

        var buff = BuffLibrary.GetBuff(buffType);
        if (buff != null)
            AddBuff(buff, caster);
    }

    private bool CanApplyBuff(BuffType buffType)
    {
        if (character is BaseZombie zombie && zombie.WaitingStart)
            return false;

        return buffType switch
        {
            BuffType.Cold => character.slowable,
            BuffType.Frozen => character.frozenable,
            BuffType.Buttering => character.butteringable,
            BuffType.Bewitched => character.bewitchedable,
            BuffType.Poison => character.poisonable,
            BuffType.Radiation => character.poisonable,
            _ => true
        };
    }

    private void AddBuff(BuffData buff, BaseCharacter caster)
    {
        if (character.IsDead || buff == null)
            return;

        var exist = activeBuffs.Find(b => b.buffData.buffId == buff.buffId);
        if (exist != null)
        {
            switch (exist.buffData.stackType)
            {
                case BuffStackType.NoStack:
                    return;
                case BuffStackType.RefreshDuration:
                    exist.RefreshDuration();
                    MarkColorDirty();
                    return;
                case BuffStackType.StackLayer:
                    exist.AddLayer();
                    exist.RefreshDuration();
                    MarkColorDirty();
                    return;
            }
        }

        BaseBuff newBuff = new(buff, caster, character);
        activeBuffs.Add(newBuff);
        newBuff.OnAdd();
        MarkColorDirty();
    }

    private void RemoveBuff(BaseBuff buff)
    {
        if (buff == null)
            return;
        if (!activeBuffs.Remove(buff))
            return;

        buff.OnRemove();
        MarkColorDirty();
    }

    public void RemoveBuff(BuffType buffType)
    {
        var targetBuff = BuffLibrary.GetBuff(buffType);
        if (targetBuff == null) return;

        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            if (activeBuffs[i].buffData == targetBuff)
            {
                RemoveBuff(activeBuffs[i]);
            }
        }
    }

    public void RemoveAllBuff()
    {
        if (activeBuffs.Count == 0) return;

        tempBuffList.Clear();
        tempBuffList.AddRange(activeBuffs);

        foreach (var buff in tempBuffList)
        {
            buff.OnRemove();
        }
        activeBuffs.Clear();
        MarkColorDirty();
    }

    private void MarkColorDirty()
    {
        colorDirty = true;
    }

    private void UpdateColor()
    {
        if (!colorDirty) return;

        Color finalColor = colorConfig.GetColor(ExistBuff);
        if (finalColor != cachedColor)
        {
            cachedColor = finalColor;
            character.UpdateColor(finalColor);
        }
        colorDirty = false;
    }

    /// <summary>
    /// 颜色判定：层数不够的 buff 不算生效
    /// </summary>
    public bool ExistBuff(BuffType buffType)
    {
        var targetBuff = BuffLibrary.GetBuff(buffType);
        if (targetBuff == null) return false;

        for (int i = 0; i < activeBuffs.Count; i++)
        {
            var buff = activeBuffs[i];

            if (buff.buffData != targetBuff)
                continue;

            return buff.Layer >= buff.buffData.displayMinLayer;
        }

        return false;
    }

    public void RemoveBuffFromCaster(BaseCharacter caster)
    {
        if (caster == null) return;

        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            var buff = activeBuffs[i];
            if (buff.caster == caster)
            {
                RemoveBuff(buff);
            }
        }
    }

    /// <summary>
    /// 刷新已有 Buff 的持续时间；没有就什么都不做
    /// </summary>
    public void RefreshBuff(BuffType buffType)
    {
        BuffData data = BuffLibrary.GetBuff(buffType);
        if (data == null)
            return;

        for (int i = 0; i < activeBuffs.Count; i++)
        {
            if (activeBuffs[i].buffData == data)
            {
                activeBuffs[i].RefreshDuration();
                return;
            }
        }
    }
}
