using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// 游戏工具包
/// </summary>
public static class Util
{
    public static float onLilyPadOffset = 0f;
    public static float onPotOffset = 0.1f;

    public static string plantTag = "Plant";
    public static string zombieTag = "Zombie";
    public static string cursorTag = "Cursor";

    public static int plantLayer = 1 << LayerMask.NameToLayer("Plant");
    public static int zombieLayer = 1 << LayerMask.NameToLayer("Zombie");
    public static int groundLayer = 1 << LayerMask.NameToLayer("Ground");
    public static int ladderLayer = 1 << LayerMask.NameToLayer("Ladder");

    public static int eachRowSortingOrder = 100;

    /// <summary>
    /// 雪人战力值
    /// </summary>
    public static int yetiValueCap = 4;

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
            BasePlantType.Repeater => typeof(Repeater),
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
            .SetEase(Ease.OutQuad)
            .SetLink(transform.gameObject);
    }

    public static GameObject SpawnSunOrBrain(string name, Vector3 spawnPoint, int value)
    {
        // 获取阳光
        GameObject obj = ObjectPool.Instance.GetFromPool(name);

        if (obj == null)
            return null;

        obj.transform.position = spawnPoint;
        // 随机偏移
        float xOffset = UnityEngine.Random.Range(-0.75f, 0.75f);
        if (obj.TryGetComponent(out Sun sunScript))
            sunScript.SunValue = value;
        if (obj.TryGetComponent(out Brain brainScript))
            brainScript.BrainValue = value;
        ParabolicMotion(obj.transform, spawnPoint, new Vector2(spawnPoint.x + xOffset, spawnPoint.y));
        return obj;
    }

    /// <summary>
    /// 直接放置
    /// </summary>
    /// <param name="plant"></param>
    /// <param name="cellPosition"></param>
    /// <param name="originRank"></param>
    public static void DirectPlacement(GameObject plant, LevelConfig levelConfig, Vector3Int cellPosition, int originRank = 1, bool needSpecialEffect = true)
    {
        int row = cellPosition.y;
        int mapIndex = GetRowInMapIndex(row, levelConfig.gridConfig);
        if (levelConfig.mapConfig.maps[mapIndex].onRoof)
        {
            if (cellPosition.x > 4)
                GridManager.Instance.RoofRightGrid(mapIndex);
            else
                GridManager.Instance.RoofLeftGrid(mapIndex);
        }

        BasePlant basePlant = plant.GetComponent<BasePlant>();
        Vector3 targetPosition = GridManager.GetCellCenterWorld(cellPosition) + basePlant.spawnOffset;

        if (!PlantRules.groundPlant.Contains(basePlant.plantType))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
            if (baseGroundPlant is LilyPad)
            {
                targetPosition += new Vector3(0, onLilyPadOffset);
            }
            else if (baseGroundPlant is Pot)
            {
                targetPosition += new Vector3(0, onPotOffset);
            }

            if (levelConfig.mapConfig.maps[mapIndex].hasPool)
                targetPosition += new Vector3(0, 0.1f);
        }

        GridManager.Instance.UpdateGridAfterPlacePlant(basePlant, cellPosition, true);

        LevelManager.Instance.selectedSeed = false;

        // 将当前信息赋给 cellPosition 脚本
        basePlant.CellPosition = cellPosition;
        basePlant.Row = cellPosition.y;
        basePlant.UpdateSortingLayer();

        if (needSpecialEffect)
        {
            if (GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool)
            {
                GameObject water = ObjectPool.Instance.GetFromPool("Water");
                Vector3 ground = targetPosition;
                ground.y -= 0.3f;
                water.transform.position = ground;
                // 播放种植声音
                AudioManager.Instance.sfxPool.PlaySFX("plant_water");

                // 如果当前格存在漂浮物
                GameObject floatObj = GridManager.Instance.GetFloatObj(cellPosition);
                // 设置为父物体
                basePlant.transform.SetParent(floatObj.transform);
            }
            else
            {
                // 获取种植土特效
                GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
                // 获取种植土特效的位置
                Vector3 ground = targetPosition;
                ground.y -= 0.3f;
                dirt.transform.position = ground;
                // 播放种植声音
                AudioManager.Instance.sfxPool.PlaySFX("plant1");
            }
        }
        if (!PlantRules.groundPlant.Contains(basePlant.plantType) && !PlantRules.cannotAttachToBaseGroundPlant.Contains(basePlant.plantType))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);

            if (baseGroundPlant != null && baseGroundPlant != basePlant)
            {
                baseGroundPlant.Plant = basePlant;
                basePlant.baseGroundPlant = baseGroundPlant;
            }
        }
        plant.transform.position = targetPosition;

        plant.GetComponent<VeterancySystem>().InstantUpgrade(originRank - 1);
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

    public static AnimatorControllerParameterType? GetParameterType(Animator animator, string paramName)
    {
        if (animator == null) return null;

        var parameters = animator.parameters;
        foreach (var param in parameters)
        {
            if (param.name == paramName)
                return param.type;
        }
        return null;
    }

    public static void ShovelRemovePlant(Vector3Int cellPosition)
    {
        AudioManager.Instance.sfxPool.PlaySFX("plant2");
        BasePlant plant = GridManager.Instance.GetMainPlant(cellPosition);
        if (plant == null)
            return;
        if (plant.baseGroundPlant != null)
        {
            plant.baseGroundPlant.RemoveFromBaseGroundPlant();
        }

        plant.RemoveFromField();

        GridManager.Instance.UpdateGridAfterRemovePlant(plant, cellPosition);
        GameEvents.OnReturnToPool(plant.name, plant.gameObject);

        Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
        if (ladder != null)
        {
            ladder.RemoveLadder();
        }

        SpawnSunOrBrain(ObjectName.Sun, plant.transform.position, plant.cost / 2);
    }

    /// <summary>
    /// 生成小推车
    /// </summary>
    /// <param name="row"></param>
    /// <param name="levelConfig"></param>
    public static LawnMover SpawnCleaner(int row, LevelConfig levelConfig, bool animate = true)
    {
        int mapIndex = GetRowInMapIndex(row, levelConfig.gridConfig);
        float topY = levelConfig.gridConfig.grids[mapIndex].TopRowY + 0.2f;
        float eachRowOffset = levelConfig.gridConfig.grids[mapIndex].EachRowOffset;
        int transformRow = row - levelConfig.gridConfig.grids[mapIndex].topLeftCorner.x;
        float y = topY - eachRowOffset * transformRow;

        GameObject cleaner;
        if (levelConfig.mapConfig.maps[mapIndex].onRoof)
        {
            cleaner = ObjectPool.Instance.GetFromPool(ObjectName.RoofCleaner);
        }
        else
        {
            if (levelConfig.gridConfig.grids[mapIndex].poolRows != null && levelConfig.gridConfig.grids[mapIndex].poolRows.Contains(row))
                cleaner = ObjectPool.Instance.GetFromPool(ObjectName.PoolCleaner);
            else
                cleaner = ObjectPool.Instance.GetFromPool(ObjectName.LawnMower);
        }
        cleaner.transform.SetPositionAndRotation(new Vector2(animate ? -3.7f : -3.18f, y), Quaternion.identity);
        LawnMover mover = cleaner.GetComponent<LawnMover>();
        mover.BelongRow = row;

        if (animate)
            cleaner.transform.DOMoveX(-3.18f, 0.5f).SetLink(cleaner);

        return mover;
    }

    /// <summary>
    /// 获取当前行所在的地图索引
    /// </summary>
    /// <param name="row"></param>
    /// <param name="gridConfig"></param>
    /// <param name="character"></param>
    /// <returns></returns>
    public static int GetRowInMapIndex(int row, GridConfig gridConfig, BaseCharacter character = null)
    {
        if (row < 0 && character != null)
        {
            return GetRowInMapIndex(character.Row, gridConfig);
        }

        for (int i = 0; i < gridConfig.grids.Count; i++)
        {
            if (row >= gridConfig.grids[i].topLeftCorner.x && row <= gridConfig.grids[i].bottomRightCorner.x)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// 获取当前行所在地图的实际行
    /// </summary>
    /// <param name="row"></param>
    /// <param name="gridConfig"></param>
    /// <param name="character"></param>
    /// <returns></returns>
    public static int GetRowInMapRow(int row, GridConfig gridConfig, BaseCharacter character = null)
    {
        int mapIndex = GetRowInMapIndex(row, gridConfig, character);
        if (mapIndex < 0)
            return -1;

        return row - gridConfig.grids[mapIndex].topLeftCorner.x;
    }

    public static string IntToChinese(int num)
    {
        if (num == 0) return "零";
        if (num < 0) return "负" + IntToChinese(-num);

        string[] digits = { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九" };
        string[] units = { "", "十", "百", "千" };
        string[] bigUnits = { "", "万", "亿", "兆" };

        string result = "";
        int groupIndex = 0;

        while (num > 0)
        {
            int group = num % 10000;      // 每四位一组
            num /= 10000;

            if (group > 0)
            {
                string groupStr = "";
                int g = group;
                int unitPos = 0;
                bool zeroFlag = false;

                while (g > 0)
                {
                    int d = g % 10;
                    if (d == 0)
                    {
                        if (!zeroFlag && groupStr != "") zeroFlag = true;
                    }
                    else
                    {
                        if (zeroFlag) { groupStr = "零" + groupStr; zeroFlag = false; }
                        groupStr = digits[d] + units[unitPos] + groupStr;
                    }
                    g /= 10;
                    unitPos++;
                }

                // 处理"一十"→"十"（仅最高位为1且是十位时）
                if (groupStr.StartsWith("一十")) groupStr = groupStr[1..];

                result = groupStr + bigUnits[groupIndex] + result;
            }
            else if (result != "" && !result.StartsWith("零"))
            {
                result = "零" + result;
            }

            groupIndex++;
        }

        // 清理结尾多余的零
        result = result.TrimEnd('零');
        return result;
    }

    /// <summary>
    /// 获取角色的类型
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="seed"></param>
    /// <returns></returns>
    public static bool TryGetSeedObjectType<T>(SeedData seed, out T result)
    {
        if (!seed.prefab.TryGetComponent<BaseCharacter>(out var character))
        {
            result = default;
            return false;
        }

        object value = character switch
        {
            BasePlant p => p.plantType,
            BaseConstruction c => c.constructionType,
            BaseZombie z => z.zombieType,
            _ => null
        };

        if (value is T typed)
        {
            result = typed;
            return true;
        }

        Debug.LogError($"GetSeedType<{typeof(T).Name}> 失败：seed 实际返回的是 {value?.GetType().Name ?? "null"}");
        result = default;
        return false;
    }

    public static bool TryGetSeedScriptType<T>(SeedData seed, out T result)
    {
        if (seed.prefab.TryGetComponent(out T t))
        {
            result = t;
            return true;
        }
        result = default;
        return false;
    }

    public static void BreakCellAllPlant(Vector3Int cellPosition)
    {
        BasePlant mainPlant = GridManager.Instance.GetMainPlant(cellPosition);
        if (mainPlant != null)
            mainPlant.InstantDead(null);

        BasePlant groundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
        if (groundPlant != null)
            groundPlant.InstantDead(null);

        List<BasePlant> stackablePlants = GridManager.Instance.GetAllStackablePlant(cellPosition);
        foreach (var plant in stackablePlants)
        {
            if (plant != null)
                plant.InstantDead(null);
        }
    }

    public static string GetArmorTypeName(ArmorType armorType)
    {
        return armorType switch
        {
            ArmorType.None => "无甲",
            ArmorType.Stone => "石头",
            ArmorType.Concrete => "混凝土",
            ArmorType.Metal => "金属",
            _ => ""
        };
    }
}
