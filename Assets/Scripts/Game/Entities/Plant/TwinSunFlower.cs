using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TwinSunFlower : SunFlower
{
    /// <summary>
    /// 光芒效果影响范围
    /// </summary>
    protected float effectRange = 1f;

    // 记录当前正被本植物照射的目标
    private readonly HashSet<BaseCharacter> affectedTargets = new();

    // 本植物在其身上创建的图标
    private readonly Dictionary<BaseCharacter, GameObject> affectedIcons = new();

    // 每帧复用，避免 GC
    private readonly List<BaseCharacter> tempList = new();

    // 复用 OverlapCircle 结果缓冲
    private readonly Collider2D[] overlapBuffer = new Collider2D[32];

    [SerializeField] protected Sprite buffImage;

    // 图标在 BuffGetter 下的固定名字，用于查重
    private string BuffIconName;

    protected override void Awake()
    {
        BuffIconName = buffImage.name;
        base.Awake();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        produceCount = 2;
    }

    protected override void UpdateAction()
    {
        base.UpdateAction();

        if (upgradeCount < 1)
        {
            if (affectedTargets.Count > 0)
                RemoveAllEffect();
            return;
        }

        SyncRadiance();
    }

    /// <summary>
    /// 每帧同步：范围内设 radiance=true，离开范围设 false
    /// </summary>
    private void SyncRadiance()
    {
        int count = Physics2D.OverlapCircleNonAlloc(
            transform.position, effectRange, overlapBuffer, Util.plantLayer);

        for (int i = 0; i < count; i++)
        {
            if (!overlapBuffer[i].TryGetComponent(out BaseCharacter character))
                continue;

            if (affectedTargets.Add(character))
                character.radiance = true;

            TryShowBuffIcon(character);
        }

        // 收集本帧范围内的目标
        tempList.Clear();
        for (int i = 0; i < count; i++)
        {
            if (overlapBuffer[i].TryGetComponent(out BaseCharacter character))
                tempList.Add(character);
        }

        // 已记录但不在范围内 / 目标失效：设 false + 删图标
        List<BaseCharacter> toRemove = null;
        foreach (var target in affectedTargets)
        {
            if (target == null)
            {
                toRemove ??= new List<BaseCharacter>();
                toRemove.Add(target);
                continue;
            }
            if (!tempList.Contains(target))
            {
                target.radiance = false;
                RemoveIcon(target);
                toRemove ??= new List<BaseCharacter>();
                toRemove.Add(target);
            }
        }

        if (toRemove != null)
            foreach (var t in toRemove)
                affectedTargets.Remove(t);
    }

    /// <summary>
    /// 目标已有光芒效果且图标不存在时，创建图标
    /// </summary>
    private void TryShowBuffIcon(BaseCharacter target)
    {
        // 本植物已为该目标建过图标
        if (affectedIcons.TryGetValue(target, out var existing) && existing != null)
            return;

        Transform getter = target.transform.Find("BuffGetter");
        if (getter == null) return;

        if (getter.Find(BuffIconName) != null)
            return;

        GameObject icon = new(BuffIconName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        icon.transform.SetParent(getter, false);
        icon.GetComponent<Image>().sprite = buffImage;

        affectedIcons[target] = icon;
    }

    /// <summary>
    /// 移除某个目标身上的本植物图标
    /// </summary>
    private void RemoveIcon(BaseCharacter target)
    {
        if (target != null && affectedIcons.TryGetValue(target, out var icon) && icon != null)
            Destroy(icon);

        affectedIcons.Remove(target);
    }

    /// <summary>
    /// 移除所有效果
    /// </summary>
    protected void RemoveAllEffect()
    {
        foreach (var kv in affectedIcons)
        {
            if (kv.Value != null)
                Destroy(kv.Value);
        }
        affectedIcons.Clear();

        foreach (var target in affectedTargets)
        {
            if (target == null) continue;
            target.radiance = false;
        }
        affectedTargets.Clear();
    }

    public override void ReturnToPool()
    {
        RemoveAllEffect();
        base.ReturnToPool();
    }

    protected override void PauseEvent()
    {
        RemoveAllEffect();
        base.PauseEvent();
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            produceCount = 4;
            return;
        }
        if (upgradeCount == 0)
        {
            produceCount = 2;
        }
        else if (upgradeCount == 1)
        {
            produceCount = 2;
        }
    }
}
