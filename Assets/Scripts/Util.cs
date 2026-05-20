using DG.Tweening;
using System;
using UnityEngine;

/// <summary>
/// 工具包
/// </summary>
public static class Util
{
    /// <summary>
    /// 通过 LayerMask 获取对应掩码
    /// </summary>
    /// <param name="layerMask"></param>
    /// <returns></returns>
    public static int GetFirstLayerIndex(LayerMask layerMask)
    {
        for (int i = 0; i < 32; i++)
        {
            if ((layerMask.value & (1 << i)) != 0)
                return i;
        }
        return -1;
    }

    /// <summary>
    /// 获取 LayerMask 的名称
    /// </summary>
    /// <param name="layerMask"></param>
    /// <returns></returns>
    public static string GetLayerMaskName(LayerMask layerMask)
    {
        int layerIndex = GetFirstLayerIndex(layerMask);
        return LayerMask.LayerToName(layerIndex);
    }

    public static Type GetBasePlantType(BasePlantType type)
    {
        return type switch
        {
            BasePlantType.Repeater => typeof(DoublePeaShooter),
            BasePlantType.SunFlower => typeof(SunFlower),
            BasePlantType.FumeShroom => typeof(FumeShroom),
            BasePlantType.Lilipad => typeof(LilyPad),
            BasePlantType.MelonPult => null,
            BasePlantType.MagnetShroom => typeof(MagnetShroom),
            BasePlantType.Caltrop => typeof(Caltrop),
            BasePlantType.CornPult => null,
            _ => null,
        };
    }

    /// <summary>
    /// 抛物线运动
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="plantPosition"></param>
    /// <param name="targetPosition"></param>
    public static void StartSpawn(Transform transform, Vector3 plantPosition, Vector3 targetPosition)
    {
        transform.position = plantPosition;

        // 计算抛物线中点（上方偏移）
        Vector3 midPoint = (plantPosition + targetPosition) / 2;
        float yOffset = UnityEngine.Random.Range(0.2f, 0.5f);
        midPoint.y += yOffset;

        // 创建曲线路径
        Vector3[] path = new Vector3[] { plantPosition, midPoint, targetPosition };

        // 抛物线飞出
        transform.DOPath(path, 0.75f, PathType.CatmullRom)
            .SetEase(Ease.OutQuad);
    }

    public static GameObject SpawnSun(GameObject sun, Vector3 spawnPoint, int sunValue)
    {
        // 获取阳光
        GameObject sunObj = ObjectPool.Instance.GetFromPool(sun.name);
        sunObj.transform.position = spawnPoint;
        // 随机偏移
        float xOffset = UnityEngine.Random.Range(-0.75f, 0.75f);
        if (sunObj.TryGetComponent(out Sun sunScript))
            sunScript.SunValue = sunValue;
        StartSpawn(sunObj.transform, spawnPoint, new Vector2(spawnPoint.x + xOffset, spawnPoint.y));
        return sunObj;
    }
}
