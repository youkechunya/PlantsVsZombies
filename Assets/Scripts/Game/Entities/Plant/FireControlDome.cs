using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FireControlDome : BasePlant
{
    protected float powerRange = 1f;

    protected int inRangeCollsCount = 0;
    protected Collider2D[] inRangeColls = new Collider2D[32];

    [SerializeField] protected Sprite buffImage;

    // 上一帧/当前帧在范围内且已施加 buff 的目标
    private readonly HashSet<BaseCharacter> affectedTargets = new();

    // 本帧在范围内的目标（复用，避免 GC）
    private readonly HashSet<BaseCharacter> inRangeThisFrame = new();

    // 目标 → 本植物在其身上创建的图标
    private readonly Dictionary<BaseCharacter, GameObject> affectedIcons = new();

    // 每帧复用，避免 GC
    private readonly List<BaseCharacter> tempRemoveList = new();

    // 图标在 BuffGetter 下的固定名字，用于查重
    private string BuffIconName;

    protected override void Awake()
    {
        BuffIconName = buffImage.name;
        base.Awake();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        inRangeCollsCount = Physics2D.OverlapCircleNonAlloc(
            transform.position, powerRange, inRangeColls, Util.plantLayer);

        inRangeThisFrame.Clear();

        // 范围内：施加/刷新 buff + 补图标
        for (int i = 0; i < inRangeCollsCount; i++)
        {
            if (!inRangeColls[i].TryGetComponent(out BaseCharacter target))
                continue;
            if (!target.TryGetComponent(out IAttackableCharacter _))
                continue;
            if (target.buffManager == null)
                continue;

            inRangeThisFrame.Add(target);

            affectedTargets.Add(target);
            if (target.buffManager.ExistBuff(BuffType.FireControlDome))
                target.buffManager.RefreshBuff(BuffType.FireControlDome);
            else
                target.buffManager.AddBuff(BuffType.FireControlDome, this);

            TryShowBuffIcon(target);
        }

        // 离开范围 / 目标失效：移除 buff + 删图标
        tempRemoveList.Clear();
        foreach (var target in affectedTargets)
        {
            if (target == null || !inRangeThisFrame.Contains(target))
                tempRemoveList.Add(target);
        }

        foreach (var target in tempRemoveList)
        {
            if (target != null)
            {
                if (target.buffManager != null)
                    target.buffManager.RemoveBuffFromCaster(this);
                RemoveIcon(target);
            }
            affectedTargets.Remove(target);
        }
    }

    /// <summary>
    /// 目标已有该 Buff 且图标不存在时，创建图标
    /// </summary>
    private void TryShowBuffIcon(BaseCharacter target)
    {
        if (!target.buffManager.ExistBuff(BuffType.FireControlDome))
            return;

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
    /// 清理本植物影响过的所有目标
    /// </summary>
    private void ClearAffected()
    {
        foreach (var target in affectedTargets)
        {
            if (target == null) continue;

            if (target.buffManager != null)
                target.buffManager.RemoveBuffFromCaster(this);
            RemoveIcon(target);
        }

        foreach (var kv in affectedIcons)
        {
            if (kv.Value != null)
                Destroy(kv.Value);
        }

        affectedIcons.Clear();
        affectedTargets.Clear();
        inRangeThisFrame.Clear();
    }

    public override void ReturnToPool()
    {
        ClearAffected();
        base.ReturnToPool();
    }

    protected override void PauseEvent()
    {
        ClearAffected();
        base.PauseEvent();
    }
}
