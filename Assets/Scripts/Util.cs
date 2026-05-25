using DG.Tweening;
using System;
using UnityEngine;

/// <summary>
/// 工具包
/// </summary>
public static class Util
{
    public static float onLilyPadOffset = 0.05f;
    public static float onPotOffset = 0.15f;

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
    /// <param name="cellPosition"></param>
    /// <param name="originRank"></param>
    public static void DirectPlacement(GameObject plant, Vector3Int cellPosition, bool onRoof, int originRank = 1)
    {
        BasePlant basePlant = plant.GetComponent<BasePlant>();
        Vector3 targetPosition = GridManager.grid.GetCellCenterWorld(cellPosition);
        targetPosition.y += basePlant.spawnOffset.y;
        if (onRoof)
            targetPosition.y = CalculateRoofYOffset(targetPosition.y, cellPosition.x + 6);
        if (basePlant.plantType.HasFlag(PlantType.LilyPad))
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
            GridManager.Instance.AddGroundPlantGrid(cellPosition, plant.GetComponent<LilyPad>());
        }
        else if (basePlant.plantType.HasFlag(PlantType.Pot))
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
            GridManager.Instance.AddGroundPlantGrid(cellPosition, plant.GetComponent<Pot>());
        }
        else
        {
            // 更新当前格子信息
            if (basePlant.plantType.HasFlag(PlantType.Stackable))
            {
                GridManager.Instance.AddStackableGrid(cellPosition, basePlant.GetType(), basePlant);
            }
            else
            {
                GridManager.Instance.UpdatePlantGrid(cellPosition, true, basePlant);
            }
        }
        if (basePlant.plantType.HasFlag(PlantType.IsBase))
        {
            GridManager.Instance.AddBasePlantGrid(cellPosition, basePlant.GetType(), plant);
        }
        LevelManager.Instance.selectedSeed = false;

        // 将当前信息赋给 cellPosition 脚本
        basePlant.cellPosition = cellPosition;
        basePlant.row = LevelManager.Instance.totalRow - cellPosition.y - 4;
        basePlant.UpdateSortingLayer();

        if (GridManager.Instance.CheckGrid(cellPosition) == 1)
        {
            if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
                targetPosition.y += onLilyPadOffset;
            GameObject water = ParticlePool.Instance.GetFromPool("Water");
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            water.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant_water");

            // 如果当前格存在漂浮物
            if (GridManager.Instance.CheckFloatExist(cellPosition))
            {
                // 设置为父物体
                basePlant.transform.SetParent(GridManager.Instance.GetFloatObj(cellPosition).transform);
            }
            else
            {
                GameObject floatObj = new();
                floatObj.transform.position = cellPosition;
                floatObj.AddComponent<FloatOnPool>();
                plant.transform.SetParent(floatObj.transform);
                GridManager.Instance.UpdateFloatGrid(cellPosition, floatObj);
            }
            if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
            {
                BaseGroundPlant pad = GridManager.Instance.GetBaseGroundPlant(cellPosition, typeof(LilyPad));
                if (pad != null)
                {
                    pad.Plant = basePlant;
                    basePlant.baseGroundPlant = pad;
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
        if (GridManager.Instance.GetBaseGroundPlant(cellPosition, typeof(Pot)) != null)
            targetPosition += new Vector3(0, onPotOffset);

        plant.transform.position = targetPosition;

        plant.GetComponent<VeterancySystem>().InstantUpgrade(originRank);
    }

    /// <summary>
    /// 计算屋顶偏移量
    /// </summary>
    /// <param name="originPosition"></param>
    /// <param name="row"></param>
    /// <returns></returns>
    public static float CalculateRoofYOffset(float originPosition, float x)
    {
        float offset = 0;
        offset = ((2.68f - 1.88f) / 4) * (x > 5 ? 5 : x) - 2.68f + 1.88f;
        return originPosition + offset;
    }
}
