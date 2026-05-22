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

    /// <summary>
    /// 直接放置
    /// </summary>
    /// <param name="plant"></param>
    /// <param name="position"></param>
    /// <param name="originRank"></param>
    public static void DirectPlacement(GameObject plant, Vector3Int position, int originRank = 1)
    {
        GameObject plantObj = ObjectPool.Instance.GetFromPool(plant.name);
        BasePlant basePlant = plantObj.GetComponent<BasePlant>();
        Vector3 targetPosition = GridManager.grid.GetCellCenterWorld(position);
        targetPosition.y += basePlant.spawnOffset.y;
        if (basePlant.plantType.HasFlag(PlantType.BaseRequired))
        {
            LevelManager.Instance.AddOnlyOneUnit(basePlant.GetType());
        }
        if (basePlant.plantType.HasFlag(PlantType.LilyPad))
        {
            GridManager.Instance.UpdatePlantGrid(position, 1, null);
            GridManager.Instance.UpdatePoolGrid(position, 1);
            GridManager.Instance.AddLilyPadGrid(position, plantObj.GetComponent<LilyPad>());
        }
        else
        {
            // 更新当前格子信息
            if (basePlant.plantType.HasFlag(PlantType.Stackable))
            {
                GridManager.Instance.AddStackableGrid(position, basePlant.GetType(), basePlant);
            }
            else
            {
                GridManager.Instance.UpdatePlantGrid(position, 0, basePlant);
            }
        }
        LevelManager.Instance.selectedSeed = false;

        // 将当前信息赋给 cellPosition 脚本
        basePlant.cellPosition = position;
        basePlant.row = LevelManager.Instance.totalRow - position.y - 4;
        basePlant.UpdateSortingLayer();

        if (GridManager.Instance.CheckIsPool(position))
        {
            if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
                targetPosition.y += 0.1f;
            GameObject water = ParticlePool.Instance.GetFromPool("Water");
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            water.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant_water");

            // 如果当前格存在漂浮物
            if (GridManager.Instance.CheckFloatExist(position))
            {
                // 设置为父物体
                basePlant.transform.SetParent(GridManager.Instance.GetFloatObj(position).transform);
            }
            else
            {
                GameObject floatObj = new();
                floatObj.transform.position = position;
                floatObj.AddComponent<FloatOnPool>();
                plantObj.transform.SetParent(floatObj.transform);
                GridManager.Instance.UpdateFloatGrid(position, floatObj);
            }
            if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
            {
                LilyPad pad = GridManager.Instance.GetLilyPad(position);
                if (pad != null)
                {
                    pad.plant = basePlant;
                    basePlant.lilyPad = pad;
                }
            }
        }
        else
        {
            // 获取种植土特效
            GameObject dirt = ParticlePool.Instance.GetFromPool("Dirt");
            // 获取种植土特效的位置
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            dirt.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant1");
        }
        // 确认放置位置
        Vector3 placePos = GridManager.grid.GetCellCenterWorld(position) + new Vector3(0, basePlant.spawnOffset.y);
        // 如果是普通植物
        if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
        {
            if (GridManager.Instance.CheckIsPool(position))
                placePos += new Vector3(0, 0.1f);
            // 再次确认当前位置
            if (placePos == targetPosition)
                // 更新当前位置
                plantObj.transform.position = targetPosition;
            else
                plantObj.transform.position = GridManager.grid.GetCellCenterWorld(position);
        }
        // 如果是睡莲
        else
        {
            // 再次确认当前位置
            if (placePos == targetPosition)
                // 更新当前位置
                plantObj.transform.position = targetPosition;
            else
                plantObj.transform.position = GridManager.grid.GetCellCenterWorld(position);
        }
        if (basePlant.plantType.HasFlag(PlantType.IsBase))
        {
            GridManager.Instance.AddBasePlantGrid(position, basePlant.GetType(), plantObj);
        }
        plantObj.GetComponent<VeterancySystem>().InstantUpgrade(originRank);
    }
}
