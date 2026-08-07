using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    private BaseCharacter character;

    private readonly List<BaseBuff> activeBuffs = new();

    [SerializeField] private BuffColorConfig colorConfig;
    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
    }

    private void OnEnable()
    {
        RemoveAllBuff();
    }

    private void Update()
    {
        if (activeBuffs.Count <= 0)
            return;

        // ÄæÐò±éÀú£¬±ÜÃâÒÆ³ýÊ±Ë÷Òý´íÂÒ
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            if (i < 0)
                continue;
            var buff = activeBuffs[i];
            buff.OnUpdate(Time.deltaTime);

            if (buff.remainDuration <= 0 && buff.buffData.effectDuration > 0)
            {
                RemoveBuff(buff);
            }
        }
    }

    private void OnDisable()
    {
        RemoveAllBuff();
    }

    public void AddBuff(BuffType buffType, BaseCharacter caster)
    {
        if (!character.slowable && buffType == BuffType.Cold)
            return;

        if (!character.frozenable && buffType == BuffType.Frozen)
            return;

        if (!character.butteringable && buffType == BuffType.Buttering)
            return;

        if (!character.bewitchedable && buffType == BuffType.Bewitched)
            return;

        var buff = BuffLibrary.GetBuff(buffType);
        if (buff != null)
            AddBuff(buff, caster);
    }

    private void AddBuff(BuffData buff, BaseCharacter caster)
    {
        if (character.IsDead)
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
                    return;
                case BuffStackType.StackLayer:
                    exist.AddLayer();
                    exist.RefreshDuration();
                    return;
            }
        }
        BaseBuff newBuff = new(buff, caster, character);
        newBuff.OnAdd();
        activeBuffs.Add(newBuff);
        UpdateColor();
    }

    private void RemoveBuff(BaseBuff buff)
    {
        buff.OnRemove();
        activeBuffs.Remove(buff);
        UpdateColor();
    }

    public void RemoveBuff(BuffType buffType)
    {
        // ÄæÐò±éÀú£¬±ÜÃâÒÆ³ýÊ±Ë÷Òý´íÂÒ
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            if (i < 0)
                continue;
            var buff = activeBuffs[i];
            if (buff.buffData == BuffLibrary.GetBuff(buffType))
            {
                RemoveBuff(buff);
            }
        }
    }

    private void RemoveAllBuff()
    {
        var buffsToRemove = new List<BaseBuff>(activeBuffs);
        foreach (var buff in buffsToRemove)
        {
            buff.OnRemove();
        }
        activeBuffs.Clear();
    }

    private bool ExistBuff(BuffType buffType)
    {
        foreach (var buff in activeBuffs)
        {
            if (buff.buffData == BuffLibrary.GetBuff(buffType))
                return true;
        }
        return false;
    }

    private void UpdateColor()
    {
        Color finalColor = colorConfig.GetColor(ExistBuff);
        character.UpdateColor(finalColor);
    }
}
