using System;
using System.Collections.Generic;
using UnityEngine;
[DefaultExecutionOrder(-100)]
public class GridManager : MonoBehaviour
{
    public static GridManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 关卡配置
    /// </summary>
    private LevelConfig config;
    public LevelConfig Config
    {
        get => config;
        set
        {
            config = value;

            grid = LevelManager.Instance.grid;
            switch (config.mapType)
            {
                case MapType.FrontyardDay:
                case MapType.FrontyardNight:
                    hasPool = false;
                    onRoof = false;
                    InitializedAllGrid(9, 5);
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    hasPool = true;
                    onRoof = false;
                    InitializedAllGrid(9, 6);
                    break;
                case MapType.RoofDay:
                case MapType.RoofNight:
                    hasPool = false;
                    onRoof = true;
                    InitializedAllGrid(9, 5);
                    break;
            }
        }
    }

    private void InitializedAllGrid(int width, int height)
    {
        InitializeBoxInfos(width, height);
        InitializedPool(width, height);
    }

    private bool hasPool;
    private bool onRoof;

    /// <summary>
    /// 种植网格
    /// </summary>
    public static Grid grid;

    public static void RoofRightGrid()
    {
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        grid.cellSize = new Vector2(0.8f, 0.84f);
        grid.transform.localPosition = new Vector2(0.42f, 0.5f);
        grid.transform.rotation = Quaternion.identity;
    }
    public static void RoofLeftGrid()
    {
        grid.cellLayout = GridLayout.CellLayout.Isometric;
        grid.cellSize = new Vector2(1.06f, 1.4f);
        grid.transform.localPosition = new Vector2(0.55f, 0.58f);
        grid.transform.rotation = Quaternion.Euler(18, -8, -39);
    }

    /// <summary>
    /// 检查格子是否合法
    /// </summary>
    public bool CheckLegalGrid(Vector3Int cellPosition)
    {
        // 检查 plantGridInfo 是否已初始化
        if (boxInfos == null) return false;

        int cols = boxInfos.GetLength(0);
        int rows = boxInfos.GetLength(1);

        int x = cellPosition.x + 6;
        int y = cellPosition.y + 3;
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }

    #region 地板信息
    /// <summary>
    /// 地板网格信息  为 0 即陆地，1 为水池，2 为屋顶
    /// </summary>
    private int[,] groundGridInfo;

    /// <summary>
    /// 检查当前格子  0：陆地    1：水池    2：屋顶
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <returns></returns>
    public int CheckGrid(Vector3Int cellPosition)
    {
        if (!CheckLegalGrid(cellPosition))
            return -1;

        return groundGridInfo[cellPosition.x + 6, cellPosition.y + 3];
    }

    /// <summary>
    /// 更新地板网格状态  0：陆地    1：水池    2：屋顶
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdateGroundGrid(Vector3Int position, int status)
    {
        if (!CheckLegalGrid(position))
            return;

        int x = position.x + 6;
        int y = position.y + 3;

        groundGridInfo[x, y] = status;
    }

    /// <summary>
    /// 初始化地板
    /// </summary>
    private void InitializedPool(int width, int height)
    {
        groundGridInfo = new int[width, height];
        if (onRoof)
        {
            for (int x = -6; x < width - 6; x++)
            {
                for (int y = -3; y <= height - 4; y++)
                {
                    UpdateGroundGrid(new Vector3Int(x, y), 2);
                }
            }
        }
        else
        {
            for (int x = -6; x < width - 6; x++)
            {
                for (int y = -3; y <= height - 4; y++)
                {
                    UpdateGroundGrid(new Vector3Int(x, y), 0);
                }
            }
        }
        if (hasPool)
        {
            for (int x = -6; x <= 2; x++)
            {
                for (int y = -1; y < 1; y++)
                {
                    UpdateGroundGrid(new Vector3Int(x, y), 1);
                }
            }
        }
    }
    #endregion

    /// <summary>
    /// 获取当前格子的类型
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public CellType GetCellType(Vector3Int position)
    {
        if (CheckGrid(position) == 1)
        {
            if (config.mapType == MapType.FrontyardDay || config.mapType == MapType.BackyardDay)
                return CellType.PoolDay;
            else
                return CellType.PoolNight;
        }
        else
        {
            if (config.mapType == MapType.RoofDay || config.mapType == MapType.RoofNight)
            {
                if (position.x + 6 <= 5)
                    return CellType.RoofLeft;
                else
                    return CellType.RoofCenter;
            }
            else if (config.mapType == MapType.FrontyardDay || config.mapType == MapType.BackyardDay)
                return CellType.GroundDay;
            else
                return CellType.GroundNight;
        }
    }

    public GridBoxInfo[,] boxInfos;
    private void InitializeBoxInfos(int width, int height)
    {
        boxInfos = new GridBoxInfo[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                boxInfos[i, j] = new GridBoxInfo();
            }
        }
    }

    /// <summary>
    /// 判断该格子是否可种植植物，标记：是否为首次种植
    /// </summary>
    /// <param name="plantBeforePlace"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool PlantPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        if (HasCrater(position))
            return false;

        bool result = true;
        // 先判断互斥的
        if (plant.plantType.HasFlag(PlantType.Gravebuster))
        {
            return HasTombstone(position);
        }
        else if (plant.plantType.HasFlag(PlantType.Aquatic))
        {
            result = result && (GetCellType(position) == CellType.PoolDay || GetCellType(position) == CellType.PoolNight)
               && !HasMainPlant(position);
        }
        else if (plant.plantType.HasFlag(PlantType.CoffeeBean))
        {
            return true;
        }
        CellType cellType = GetCellType(position);
        switch (cellType)
        {
            case CellType.GroundDay:
            case CellType.GroundNight:
                result = result && IsGroundPlaceable(plant, position, firstPlace);
                break;
            case CellType.PoolDay:
            case CellType.PoolNight:
                result = result && IsPoolPlaceable(plant, position, firstPlace);
                break;
            case CellType.RoofLeft:
            case CellType.RoofCenter:
                result = result && IsRoofPlaceable(plant, position, firstPlace);
                break;
            default:
                return false;
        }
        return result;
    }

    private bool IsGroundPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (plantType.HasFlag(PlantType.LilyPad))
            return false;

        if (plantType.HasFlag(PlantType.Pot))
            return !HasGroundPlant(position) && !HasMainPlant(position) && !HasTombstone(position);

        if (plantType.HasFlag(PlantType.Stackable))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && !HasTombstone(position);
        }

        if (firstPlace)
        {
            if (plantType.HasFlag(PlantType.BaseRequired))
            {
                if (plant is CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0));
                else
                {
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
                }
            }
        }
        else
        {
            if (plant is CobCannon)
            {
                return !HasMainPlant(position) && !HasTombstone(position)
                    && !HasMainPlant(position + new Vector3Int(1, 0)) && !HasTombstone(position + new Vector3Int(1, 0));
            }
        }

        return !HasMainPlant(position) && !HasTombstone(position);
    }

    private bool IsPoolPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (plantType.HasFlag(PlantType.LilyPad))
            return !HasGroundPlant(position);

        if (plantType.HasFlag(PlantType.Pot))
            return false;

        if (plantType.HasFlag(PlantType.Stackable))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && HasGroundPlant(position);
        }

        if (firstPlace)
        {
            if (plantType.HasFlag(PlantType.BaseRequired))
            {
                if (plant is CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0));
                else
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
            }
        }
        else
        {
            if (plant is CobCannon)
                return !HasMainPlant(position) && HasGroundPlant(position)
                    && !HasMainPlant(position + new Vector3Int(1, 0)) && HasGroundPlant(position + new Vector3Int(1, 0));
        }
        return !HasMainPlant(position) && HasGroundPlant(position);
    }

    private bool IsRoofPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (plantType.HasFlag(PlantType.LilyPad))
            return false;

        if (plantType.HasFlag(PlantType.Pot))
            return !HasGroundPlant(position) && !HasTombstone(position);

        if (plantType.HasFlag(PlantType.Stackable))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && HasGroundPlant(position);
        }

        if (firstPlace)
        {
            if (plantType.HasFlag(PlantType.BaseRequired))
            {
                if (plant is CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0));
                else
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
            }
        }
        else
        {
            if (plant is CobCannon)
                return !HasMainPlant(position) && HasGroundPlant(position)
                    && !HasMainPlant(position + new Vector3Int(1, 0)) && HasGroundPlant(position + new Vector3Int(1, 0));
        }

        return !HasMainPlant(position) && HasGroundPlant(position);
    }

    private GridBoxInfo GetBoxInfo(Vector3Int position)
    {
        if (!CheckLegalGrid(position))
            return null;
        int x = position.x + 6;
        int y = position.y + 3;
        return boxInfos[x, y];
    }

    /// <summary>
    /// 查看该格子是否存在主植物
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasMainPlant(Vector3Int position)
    {
        var info = GetBoxMainPlant(position);
        return info != null;
    }

    /// <summary>
    /// 查看该格子是否存在指定植物
    /// </summary>
    /// <param name="plantType"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasSpecificPlant(Type plantType, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return false;

        if (plantType == typeof(LilyPad))
        {
            if (info.baseGroundPlant == null)
                return false;
            return info.baseGroundPlant.GetType() == plantType;
        }
        else
        {
            if (info.mainPlant == null)
                return false;
            return info.mainPlant.GetType() == plantType;
        }
    }

    public BasePlant GetBoxMainPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.mainPlant;
    }

    public void AddMainPlant(BasePlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.mainPlant = plant;
    }

    public void RemoveMainPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.mainPlant = null;
    }

    /// <summary>
    /// 查看该格子是否存在指定可叠种植物
    /// </summary>
    /// <param name="stackablePlant"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ContainStackablePlant(Type stackablePlant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return true;
        foreach (var plant in info.stackablePlants)
        {
            if (plant.GetType() == stackablePlant)
                return true;
        }
        return false;
    }

    public BasePlant GetStackablePlant(Type plantType, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        foreach (var plant in info.stackablePlants)
        {
            if (plant.GetType() == plantType)
                return plant;
        }
        return null;
    }

    public List<BasePlant> GetAllStackablePlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        List<BasePlant> result = new();
        foreach (var plant in info.stackablePlants)
        {
            result.Add(plant);
        }
        return result;
    }

    public void AddStackablePlant(BasePlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.stackablePlants.Add(plant);
    }

    public void RemoveStackablePlant(BasePlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        BasePlant stackablePlant = null;
        foreach (var item in info.stackablePlants)
        {
            if (item == plant)
            {
                stackablePlant = item;
                break;
            }
        }
        if (stackablePlant == null)
            return;
        info.stackablePlants.Remove(stackablePlant);
    }

    /// <summary>
    /// 查看该格子是否存在垫子
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasGroundPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return false;
        return info.baseGroundPlant != null;
    }

    public void AddGroundPlant(BaseGroundPlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.baseGroundPlant = plant;
    }

    public void RemoveGroundPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.baseGroundPlant = null;
    }

    public BaseGroundPlant GetGroundPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.baseGroundPlant;
    }

    public BasePlant GetAnyPlant(Vector3Int position)
    {
        BasePlant mainPlant = GetBoxMainPlant(position);
        if (mainPlant != null && !mainPlant.IsDead)
        {
            return mainPlant;
        }
        List<BasePlant> plants = GetAllStackablePlant(position);
        foreach (var stackablePlant in plants)
        {
            return stackablePlant;
        }
        BaseGroundPlant groundPlant = GetGroundPlant(position);
        if (groundPlant != null && !groundPlant.IsDead)
        {
            return groundPlant;
        }
        return null;
    }

    /// <summary>
    /// 判断该格子是否有墓碑
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasTombstone(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return true;
        return !(info.tombstone == null);
    }

    public Tombstone GetTombstone(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.tombstone;
    }

    public void AddTombstone(Tombstone tombstone, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.tombstone = tombstone;
    }

    public void RemoveTombstone(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.tombstone = null;
    }

    public bool CheckCratePlaceable(Vector3Int position)
    {
        bool result = true;
        result = result && GetAnyPlant(position) == null;
        result = result && !HasCrate(position);
        return result;
    }

    public bool HasCrate(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return true;
        return info.hasCrate;
    }

    public void AddCrate(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasCrate = true;
    }

    public void RemoveCrate(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasCrate = false;
    }

    /// <summary>
    /// 查看当前是否存在合法格子用来放置箱子
    /// </summary>
    /// <returns></returns>
    public bool ExistLegalGridToPlaceCrate()
    {
        int cols = boxInfos.GetLength(0);
        int rows = boxInfos.GetLength(1);
        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                if (!boxInfos[i, j].hasCrate)
                    return true;
            }
        }
        return false;
    }

    public GameObject GetFloatObj(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;

        if (info.floatObj == null)
        {
            GameObject floatObj = new();
            floatObj.transform.position = position;
            floatObj.AddComponent<FloatOnPool>();
            info.floatObj = floatObj;
            return floatObj;
        }
        else
        {
            return info.floatObj;
        }
    }

    /// <summary>
    /// 判断该格子是否存在弹坑
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasCrater(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return true;
        return info.hasCrater;
    }

    public void AddCrater(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasCrater = true;
    }

    public void RemoveCrater(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasCrater = false;
    }

    public List<GameObject> GetAllBasePlant(BasePlantType plantType)
    {
        var result = new List<GameObject>();
        if (plantType == BasePlantType.Lilipad)
        {
            for (int i = 0; i < boxInfos.GetLength(0); i++)
            {
                for (int j = 0; j < boxInfos.GetLength(1); j++)
                {
                    if (boxInfos[i, j] != null && boxInfos[i, j].baseGroundPlant != null && boxInfos[i, j].baseGroundPlant.GetType() == Util.GetBasePlantType(plantType))
                    {
                        result.Add(boxInfos[i, j].baseGroundPlant.gameObject);
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < boxInfos.GetLength(0); i++)
            {
                for (int j = 0; j < boxInfos.GetLength(1); j++)
                {
                    if (boxInfos[i, j] != null && boxInfos[i, j].mainPlant != null && boxInfos[i, j].mainPlant.GetType() == Util.GetBasePlantType(plantType))
                    {
                        result.Add(boxInfos[i, j].mainPlant.gameObject);
                    }
                }
            }
        }
        return result;
    }

    public void AddIce(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasIce = true;
    }

    public void RemoveIce(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.hasIce = false;
    }

    public Ladder GetLadder(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;

        return info.ladder;
    }

    public void AddLadder(Ladder ladder, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;

        info.ladder = ladder;
    }

    public void RemoveLadder(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;

        info.ladder = null;
    }

    /// <summary>
    /// 更新种植后的网格，标记为 是否为移动植物
    /// </summary>
    /// <param name="plant"></param>
    /// <param name="position"></param>
    /// <param name="isMove"></param>
    public void UpdateGridAfterPlace(BasePlant plant, Vector3Int position, bool isMove)
    {
        if (plant.plantType.HasFlag(PlantType.BaseRequired))
        {
            if (plant is Cattail cattail)
            {
                if (!isMove)
                {
                    BasePlant needRemovePlant = GetGroundPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant.name, needRemovePlant.gameObject);
                    RemoveGroundPlant(position);
                }
                AddMainPlant(plant, position);
            }
            else if (plant is CobCannon)
            {
                Vector3Int cellFrontPosition = position;
                cellFrontPosition.x += 1;
                if (!isMove)
                {
                    BasePlant needRemovePlant1 = GetBoxMainPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant1.name, needRemovePlant1.gameObject);
                    RemoveMainPlant(position);
                    BasePlant needRemovePlant2 = GetBoxMainPlant(cellFrontPosition);
                    GameEvents.OnReturnToPool(needRemovePlant2.name, needRemovePlant2.gameObject);
                    RemoveMainPlant(cellFrontPosition);
                }
                AddMainPlant(plant, position);
                AddMainPlant(plant, cellFrontPosition);
            }
            else
            {
                if (!isMove)
                {
                    BasePlant needRemovePlant = GetBoxMainPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant.name, needRemovePlant.gameObject);
                    RemoveMainPlant(position);
                }
                AddMainPlant(plant, position);
            }
            LevelManager.Instance.AddOnlyOneUnit(plant.GetType());
        }
        if (plant.plantType.HasFlag(PlantType.LilyPad))
        {
            AddGroundPlant(plant.GetComponent<LilyPad>(), position);
        }
        else if (plant.plantType.HasFlag(PlantType.Pot))
        {
            AddGroundPlant(plant.GetComponent<Pot>(), position);
        }
        else if (plant.plantType.HasFlag(PlantType.Stackable))
        {
            AddStackablePlant(plant, position);
        }
        else if (plant.plantType.HasFlag(PlantType.CoffeeBean))
        {
            // 空置，无需操作
        }
        else
        {
            AddMainPlant(plant, position);
        }
        plant.cellPosition = position;
    }

    public void UpdateGridAfterRemove(BasePlant plant, Vector3Int position)
    {
        if (plant.plantType.HasFlag(PlantType.BaseRequired))
        {
            if (plant is CobCannon)
            {
                Vector3Int cellFrontPosition = position;
                cellFrontPosition.x += 1;
                RemoveMainPlant(position);
                RemoveMainPlant(cellFrontPosition);
            }
            else
            {
                RemoveMainPlant(position);
                LevelManager.Instance.RemoveOnlyOneUnit(plant.GetType());
            }
        }
        if (plant.plantType.HasFlag(PlantType.LilyPad))
        {
            RemoveGroundPlant(position);
        }
        else if (plant.plantType.HasFlag(PlantType.Pot))
        {
            RemoveGroundPlant(position);
        }
        else if (plant.plantType.HasFlag(PlantType.Stackable))
        {
            RemoveStackablePlant(plant, position);
        }
        else
        {
            RemoveMainPlant(position);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (boxInfos == null || groundGridInfo == null)
            return;

        int width = boxInfos.GetLength(0);
        int height = boxInfos.GetLength(1);

        for (int x = -6; x < width - 6; x++)
        {
            for (int y = -3; y <= height - 4; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y);
                Vector3 worldPos = grid.CellToWorld(cellPos);

                // 获取格子状态
                int groundType = CheckGrid(cellPos);
                bool hasPlant = GetAnyPlant(cellPos) != null;
                bool hasTombstone = HasTombstone(cellPos);
                bool hasCrater = HasCrater(cellPos);
                bool canPlace = !hasPlant && !hasTombstone && !hasCrater;

                // 确定边框颜色
                Color borderColor;
                if (hasTombstone)
                {
                    borderColor = Color.black;
                }
                else if (!canPlace)
                {
                    borderColor = Color.red;
                }
                else
                {
                    borderColor = groundType switch
                    {
                        // 陆地
                        0 => Color.green,
                        // 水池
                        1 => Color.blue,
                        // 屋顶
                        2 => new Color(0.5f, 0.25f, 0f),// 棕色
                        _ => Color.gray,
                    };
                }

                // 绘制边框
                Gizmos.color = borderColor;
                Vector3 cellSize = grid.cellSize;
                Vector3 center = worldPos + new Vector3(cellSize.x / 2, cellSize.y / 2, 0);
                Vector3 size = new Vector3(cellSize.x * 0.95f, cellSize.y * 0.95f, 0);

                Gizmos.DrawWireCube(center, size);
            }
        }
    }
#endif
}
