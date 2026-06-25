using DG.Tweening;
using System;
using UnityEngine;

/// <summary>
/// 工具包
/// </summary>
public static class Util
{
    public static float ON_LILYPAD_OFFSET = 0.05f;
    public static float ON_POT_OFFSET = 0.15f;

    public static string PLANT_TAG = "Plant";
    public static string ZOMBIE_TAG = "Zombie";

    public static int PLANT_LAYER = 1 << LayerMask.NameToLayer("Plant");
    public static int ZOMBIE_LAYER = 1 << LayerMask.NameToLayer("Zombie");
    public static int GROUND_LAYER = 1 << LayerMask.NameToLayer("Ground");
    public static int LADDER_LAYER = 1 << LayerMask.NameToLayer("Ladder");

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
            BasePlantType.MelonPult => typeof(Melonpult),
            BasePlantType.MagnetShroom => typeof(MagnetShroom),
            BasePlantType.Caltrop => typeof(Caltrop),
            BasePlantType.CornPult => typeof(Cornpult),
            _ => null,
        };
    }

    /// <summary>
    /// 抛物线运动（第一个传入要运动的物体 Transform ，第二个为起点，第三个为终点，第四个可选 Y 轴偏移量）
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="startPosition"></param>
    /// <param name="endPosition"></param>
    public static void ParabolicMotion(Transform transform, Vector3 startPosition, Vector3 endPosition, float yOffset = 0f, float duration = 0.75f)
    {
        transform.position = startPosition;

        // 计算抛物线中点（上方偏移）
        Vector3 midPoint = (startPosition + endPosition) / 2;
        if (yOffset == 0f)
        {
            yOffset = UnityEngine.Random.Range(0.2f, 0.5f);
        }
        midPoint.y += yOffset;

        // 创建曲线路径
        Vector3[] path = new Vector3[] { startPosition, midPoint, endPosition };

        // 抛物线飞出
        transform.DOPath(path, duration, PathType.CatmullRom)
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
        ParabolicMotion(sunObj.transform, spawnPoint, new Vector2(spawnPoint.x + xOffset, spawnPoint.y));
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
        if (onRoof)
        {
            if (cellPosition.x + 6 > 4)
                GridManager.RoofRightGrid();
            else
                GridManager.RoofLeftGrid();
        }

        BasePlant basePlant = plant.GetComponent<BasePlant>();
        Vector3 targetPosition = GridManager.grid.GetCellCenterWorld(cellPosition) + basePlant.spawnOffset;

        if (!basePlant.plantType.HasFlag(PlantType.LilyPad))
        {
            if (GridManager.Instance.CheckGrid(cellPosition) == 1)
                targetPosition += new Vector3(0, ON_LILYPAD_OFFSET);
            if (LevelManager.Instance.totalRow == 6)
                targetPosition += new Vector3(0, 0.1f);
        }
        if (!basePlant.plantType.HasFlag(PlantType.Pot))
            if (GridManager.Instance.GetBaseGroundPlant(cellPosition, typeof(Pot)) != null)
                targetPosition += new Vector3(0, ON_POT_OFFSET);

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
        if (!(basePlant.plantType.HasFlag(PlantType.LilyPad) || basePlant.plantType.HasFlag(PlantType.Pot)))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetBaseGroundPlant(cellPosition, typeof(Pot));
            if (baseGroundPlant == null)
                baseGroundPlant = GridManager.Instance.GetBaseGroundPlant(cellPosition, typeof(LilyPad));
            if (baseGroundPlant != null)
            {
                baseGroundPlant.Plant = basePlant;
                basePlant.baseGroundPlant = baseGroundPlant;
            }
        }
        plant.transform.position = targetPosition;

        plant.GetComponent<VeterancySystem>().InstantUpgrade(originRank);
    }

    /// <summary>
    /// 计算屋顶偏移量
    /// </summary>
    /// <param name="originPosition"></param>
    /// <param name="row"></param>
    /// <returns></returns>
    public static float CalculateRoofYOffset(float x, int row, float extraOffset)
    {
        float rowY = 1.42f - 0.8f * row;
        float offset = 0.225f * (x > 1.36f ? 1.36f : x) - 2.73f + 2.36f;
        return rowY + offset + extraOffset;
    }

    /// <summary>
    /// 查看动画机中是否有某个变量
    /// </summary>
    /// <param name="animator"></param>
    /// <param name="paramName"></param>
    /// <returns></returns>
    public static bool HasParameter(Animator animator, string paramName)
    {
        if (animator == null) return false;

        // 遍历所有参数
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName)
                return true;
        }
        return false;
    }
}
