using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class TorchWood : BasePlant
{
    private readonly float lightingRadius = 1f;
    [SerializeField] private LayerMask fogLayer;
    private readonly HashSet<SpriteRenderer> affectedFog = new();
    private readonly HashSet<SpriteRenderer> currentHitsBuffer = new();
    private readonly List<SpriteRenderer> toRemoveList = new();
    /// <summary>
    /// 无强化
    /// </summary>
    [SerializeField] private GameObject level0Enhancement;
    /// <summary>
    /// 一级强化
    /// </summary>
    [SerializeField] private GameObject level1Enhancement;
    /// <summary>
    /// 二级强化
    /// </summary>
    [SerializeField] private GameObject level2Enhancement;

    private readonly HashSet<BaseProjectile> peas = new();

    public override void ReturnToPool()
    {
        ClearAffectedFog();
        base.ReturnToPool();
    }

    protected override void PauseEvent()
    {
        ClearAffectedFog();
    }

    protected override void UpdateAction() { }

    protected override void UpdateIdle()
    {
        UpdateLight();
    }

    protected void UpdateLight()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, lightingRadius, fogLayer);
        currentHitsBuffer.Clear();
        foreach (var hit in hits)
        {
            if (!hit.TryGetComponent(out SpriteRenderer sprite))
                continue;

            currentHitsBuffer.Add(sprite);
            if (affectedFog.Add(sprite))
            {
                FogManager.Instance.AddLight(sprite);
            }
        }

        toRemoveList.Clear();
        foreach (var fog in affectedFog)
        {
            if (!currentHitsBuffer.Contains(fog))
            {
                FogManager.Instance.RemoveLight(fog);
                toRemoveList.Add(fog);
            }
        }

        foreach (var fog in toRemoveList)
        {
            affectedFog.Remove(fog);
        }
    }

    private void ClearAffectedFog()
    {
        foreach (var fog in affectedFog)
        {
            if (fog != null)
            {
                FogManager.Instance.RemoveLight(fog);
            }
        }
        affectedFog.Clear();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        // 获取子弹组件
        BaseProjectile projectile = collision.GetComponentInChildren<BaseProjectile>();
        if (projectile == null)
            return;

        if (projectile.unchangeable)
            return;

        // 检查是否已处理过
        if (peas.Contains(projectile))
        {
            return;
        }

        // 根据子弹类型决定转换目标
        GameObject targetPrefab = null;

        // 如果是火焰豌豆
        if (projectile is FirePea && veterancySystem.Rank >= 2)
        {
            targetPrefab = level2Enhancement;
        }
        // 如果是普通豌豆
        else if (projectile is Pea)
        {
            if (Elite)
                targetPrefab = level2Enhancement;
            else
                targetPrefab = level1Enhancement;
        }
        // 如果是寒冰豌豆
        else if (projectile is SnowPea)
        {
            targetPrefab = level0Enhancement;
        }

        if (targetPrefab != null)
            ConvertProjectile(projectile, collision.gameObject, targetPrefab);
    }

    private void ConvertProjectile(BaseProjectile original, GameObject originalObj, GameObject targetPrefab)
    {
        // 获取经验
        veterancySystem.Experiment += 20;
        // 获取初始坐标和旋转角
        originalObj.transform.GetPositionAndRotation(out Vector3 spawnPoint, out Quaternion spawnRotate);
        // 生成新子弹
        GameObject newProjectile = ObjectPool.Instance.GetFromPool(targetPrefab.name);
        // 设置新子弹的坐标和旋转角
        newProjectile.transform.SetPositionAndRotation(spawnPoint, spawnRotate);
        // 获取新子弹的子弹脚本
        BaseProjectile newConfig = newProjectile.GetComponentInChildren<BaseProjectile>(true);
        // 配置子弹
        newConfig.InitializedProjectile(original.Row, original.Shooter,
            needChangeRow: original.needChangeRow, changeRowY: original.changeRowY, changeRowPosition: original.changeRowPosition);
        // 注册事件
        newConfig.OnReturnToPool += ProjectileReturnToPool;
        // 将原子弹返回对象池
        GameEvents.OnReturnToPool(originalObj.name, originalObj);
        // 添加过火标记
        peas.Add(newConfig);
    }

    private void ProjectileReturnToPool(BaseProjectile obj)
    {
        peas.Remove(obj);
        obj.OnReturnToPool -= ProjectileReturnToPool;
    }
}
