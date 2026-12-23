using System.Collections.Generic;
using UnityEngine;

public class Plantern : BasePlant
{
    private float lightingRadius = 2f;
    [SerializeField] private LayerMask fogLayer;

    private readonly HashSet<Vector2Int> inRangeFogsCell = new();
    private readonly HashSet<Vector2Int> inRangeFogsCellCache = new();

    protected float fearRadius = 1.2f;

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

}
