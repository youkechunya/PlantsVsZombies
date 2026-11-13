using System.Collections.Generic;
using UnityEngine;

public class Plantern : BasePlant
{
    private float lightingRadius = 2f;
    [SerializeField] private LayerMask fogLayer;

    private readonly HashSet<Vector2Int> inRangeFogsCell = new();
    private readonly HashSet<Vector2Int> inRangeFogsCellCache = new();

    protected float fearRadius = 1.2f;

    /// <summary>
    /// 每次获得经验的时间
    /// </summary>
    protected float getExpDuration = 1f;
    protected int expGetPerTime = 1;
    protected float currentTime = 0f;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        AudioManager.Instance.sfxPool.PlaySFX("plantern");
    }

    protected override void Update()
    {
        if (Pause)
            return;
        base.Update();
        EliteEffect();
        ExpGetter();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        if (!LevelManager.Instance.levelConfig.generateFog)
            return;
        // 获取光照范围内的迷雾
        FogManager.Instance.GetCellsInRadius(transform.position, lightingRadius, inRangeFogsCell);
        // 检测是否与缓存一致，如果不一致就修改迷雾状态
        if (inRangeFogsCell.SetEquals(inRangeFogsCellCache))
            return;

        foreach (var cellPosition in inRangeFogsCell)
        {
            FogManager.Instance.AddLight(cellPosition);
        }

        foreach (var cellPosition in inRangeFogsCellCache)
        {
            FogManager.Instance.RemoveLight(cellPosition);
        }
        inRangeFogsCellCache.Clear();
        inRangeFogsCellCache.UnionWith(inRangeFogsCell);
    }

    protected void EliteEffect()
    {
        if (!Elite)
            return;

        Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, fearRadius, enemyLayer);
        if (colls.Length <= 0)
            return;

        foreach (var enemy in colls)
        {
            if (enemy.TryGetComponent(out BaseCharacter character))
            {
                character.buffManager.AddBuff(BuffType.ShortFear, this);
            }
        }
    }

    protected void ExpGetter()
    {
        if (currentTime > 0f || inRangeFogsCellCache.Count == 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        veterancySystem.Experiment += expGetPerTime;
        currentTime = getExpDuration;
    }

    public override void ReturnToPool()
    {
        ClearAffectedFog();
        base.ReturnToPool();
    }

    protected override void PauseEvent()
    {
        ClearAffectedFog();
    }

    private void ClearAffectedFog()
    {
        foreach (var cellPosition in inRangeFogsCellCache)
        {
            FogManager.Instance.RemoveLight(cellPosition);
        }
        inRangeFogsCellCache.Clear();
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            lightingRadius = 3f;
            return;
        }
        if (upgradeCount == 0)
        {
            lightingRadius = 2f;
        }
        else if (upgradeCount == 1)
        {
            lightingRadius = 3f;
        }
    }
}
