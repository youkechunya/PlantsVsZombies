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

            int cols = 0, rows = 0;
            List<GridConfig.Grid> grids = config.gridConfig.grids;
            for (int i = 0; i < grids.Count; i++)
            {
                if (grids[i].bottomRightCorner.x > rows)
                    rows = grids[i].bottomRightCorner.x;

                if (grids[i].bottomRightCorner.y > cols)
                    cols = grids[i].bottomRightCorner.y;
            }

            InitializeBoxInfos(cols + 1, rows + 1);
        }
    }

    /// <summary>
    /// 种植网格
    /// </summary>
    public static Grid grid;

    private GridBoxInfo[,] boxInfos;
    private void InitializeBoxInfos(int cols, int rows)
    {
        boxInfos = new GridBoxInfo[cols, rows];

        List<GridConfig.Grid> grids = config.gridConfig.grids;

        for (int i = 0; i < cols; i++)      // i 是列
        {
            for (int j = 0; j < rows; j++)  // j 是行
            {
                MapCellType cellType = MapCellType.None;

                for (int g = 0; g < grids.Count; g++)
                {
                    GridConfig.Grid gridData = grids[g];

                    // topLeftCorner / bottomRightCorner 是 (行, 列)
                    int rowStart = gridData.topLeftCorner.x;
                    int rowEnd = gridData.bottomRightCorner.x;
                    int colStart = gridData.topLeftCorner.y;
                    int colEnd = gridData.bottomRightCorner.y;

                    if (j >= rowStart && j <= rowEnd && i >= colStart && i <= colEnd)
                    {
                        // cells 按列存储：cells[列].cells[行]
                        int localCol = i - colStart;
                        int localRow = j - rowStart;

                        if (gridData.cells != null
                            && localCol >= 0 && localCol < gridData.cells.Length
                            && gridData.cells[localCol].cells != null
                            && localRow >= 0 && localRow < gridData.cells[localCol].cells.Length)
                        {
                            cellType = gridData.cells[localCol].cells[localRow];
                        }
                        break;
                    }
                }

                boxInfos[i, j] = new GridBoxInfo
                {
                    groundType = cellType
                };
            }
        }
    }

    #region 屋顶配置
    public void RoofRightGrid(int mapIndex)
    {
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        grid.cellSize = new Vector2(0.8f, 0.84f);
        grid.transform.localPosition = config.gridConfig.grids[mapIndex].gridPosition;
        grid.transform.rotation = Quaternion.Euler(180, 0, 0);
    }
    public void RoofLeftGrid(int mapIndex)
    {
        grid.cellLayout = GridLayout.CellLayout.Isometric;
        grid.cellSize = new Vector2(1.35f, 1.6f);
        grid.transform.localPosition = config.gridConfig.grids[mapIndex].gridPosition + new Vector2(-0.05f, -1f);
        grid.transform.rotation = Quaternion.Euler(208f, 42f, -61.7f);
    }
    #endregion

    #region 格子
    /// <summary>
    /// 检查格子是否合法
    /// </summary>
    public bool CheckLegalGrid(Vector3Int cellPosition)
    {
        // 检查 plantGridInfo 是否已初始化
        if (boxInfos == null) return false;

        int cols = boxInfos.GetLength(0);
        int rows = boxInfos.GetLength(1);

        int x = cellPosition.x;
        int y = cellPosition.y;
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }

    /// <summary>
    /// 检查当前格子
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <returns></returns>
    public MapCellType CheckGrid(Vector3Int cellPosition)
    {
        var info = GetBoxInfo(cellPosition);
        if (info == null)
            return MapCellType.None;

        if (!CheckLegalGrid(cellPosition))
            return MapCellType.None;

        return info.groundType;
    }

    /// <summary>
    /// 获取当前格子的外观类型
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public CellType GetCellType(Vector3Int position)
    {
        if (CheckGrid(position) == MapCellType.Pool)
        {
            if (config.mapConfig.spawnSun)
                return CellType.PoolDay;
            else
                return CellType.PoolNight;
        }
        else if (CheckGrid(position) == MapCellType.Roof)
        {
            if (position.x <= 5)
                return CellType.RoofLeft;
            else
                return CellType.RoofCenter;
        }
        else
        {
            if (config.mapConfig.spawnSun)
                return CellType.GroundDay;
            else
                return CellType.GroundNight;
        }
    }

    /// <summary>
    /// 获取当前格子的地形
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public MapCellType GetMapCellType(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return MapCellType.None;
        return info.groundType;
    }
    #endregion

    #region 种植判定
    /// <summary>
    /// 判断该格子是否可种植植物，标记：是否为首次种植
    /// </summary>
    /// <param name="plantBeforePlace"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool PlantPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        if (!CheckLegalGrid(position))
            return false;

        if (HasCrater(position))
            return false;

        if (HasIce(position))
            return false;

        bool result = true;
        // 先判断互斥的
        if (plant.plantType.HasFlag(PlantType.Gravebuster))
        {
            return HasTombstone(position);
        }
        else if (plant.plantType.HasFlag(PlantType.CoffeeBean))
        {
            return true;
        }
        else if (plant.plantType.HasFlag(PlantType.CannotPlaceOnPot))
        {
            BaseGroundPlant groundPlant = GetGroundPlant(position);
            if (groundPlant != null && groundPlant.plantType.HasFlag(PlantType.Pot))
                return false;
        }
        MapCellType cellType = GetMapCellType(position);
        switch (cellType)
        {
            case MapCellType.Ground:
                result = result && IsGroundPlaceable(plant, position, firstPlace);
                break;
            case MapCellType.Pool:
                result = result && IsPoolPlaceable(plant, position, firstPlace);
                break;
            case MapCellType.Roof:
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
            return !HasGroundPlant(position) && !HasMainPlant(position) && !HasTombstone(position)
                   && CheckLegalGrid(position) && !HasConstruction(position);

        if (plantType.HasFlag(PlantType.Stackable))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                && !HasTombstone(position)
                && (!HasOre(position) || HasGroundPlant(position))
                && !HasConstruction(position);
        }

        if (firstPlace)
        {
            if (plantType.HasFlag(PlantType.BaseRequired))
            {
                if (plant is CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0))
                        && !HasConstruction(position)
                        && !HasConstruction(position + new Vector3Int(1, 0));
                else
                {
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && !HasConstruction(position);
                }
            }
        }
        else
        {
            if (plant is CobCannon)
            {
                Vector3Int frontPos = position + new Vector3Int(1, 0);
                return !HasMainPlant(position) && !HasTombstone(position) && (!HasOre(position) || HasGroundPlant(position)) && !HasConstruction(position)
                    && !HasMainPlant(frontPos) && !HasTombstone(frontPos) && (!HasOre(frontPos) || HasGroundPlant(frontPos)) && !HasConstruction(position);
            }
        }

        if (plant.plantType.HasFlag(PlantType.Aquatic))
            return false;
        else
            return !HasMainPlant(position) && !HasTombstone(position) && (!HasOre(position) || HasGroundPlant(position)) && !HasConstruction(position);
    }

    private bool IsPoolPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (plantType.HasFlag(PlantType.LilyPad))
            return !HasGroundPlant(position) && !HasMainPlant(position) && CheckLegalGrid(position);

        if (plantType.HasFlag(PlantType.Pot))
            return false;

        if (plantType.HasFlag(PlantType.Stackable))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && HasGroundPlant(position);
        }

        if (plantType.HasFlag(PlantType.CannotPlaceOnLilyPad))
            return false;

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

        if (plant.plantType.HasFlag(PlantType.Aquatic))
            return !HasMainPlant(position) && !HasGroundPlant(position);
        else
            return !HasMainPlant(position) && HasGroundPlant(position);
    }

    private bool IsRoofPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (plantType.HasFlag(PlantType.LilyPad))
            return false;

        if (plantType.HasFlag(PlantType.Pot))
            return !HasGroundPlant(position) && !HasTombstone(position) && CheckLegalGrid(position);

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

        if (plant.plantType.HasFlag(PlantType.Aquatic))
            return false;
        else
            return !HasMainPlant(position) && HasGroundPlant(position);
    }
    #endregion

    private GridBoxInfo GetBoxInfo(Vector3Int position)
    {
        if (!CheckLegalGrid(position))
            return null;
        int x = position.x;
        int y = position.y;
        return boxInfos[x, y];
    }

    #region 格子主植物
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
    #endregion

    #region 格子叠种植物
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
    #endregion

    #region 格子垫子植物
    /// <summary>
    /// 查看该格子是否存在垫子
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool HasGroundPlant(Vector3Int position)
    {
        var info = GetGroundPlant(position);
        return info != null;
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
    #endregion

    #region 获取植物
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

    public BasePlant GetAnyPlant(Vector3Int position)
    {
        BasePlant mainPlant = GetBoxMainPlant(position);
        if (mainPlant != null && !mainPlant.IsDead)
        {
            return mainPlant;
        }
        List<BasePlant> plants = GetAllStackablePlant(position);
        if (plants != null)
        {
            foreach (var stackablePlant in plants)
            {
                if (stackablePlant != null)
                    return stackablePlant;
            }
        }
        BaseGroundPlant groundPlant = GetGroundPlant(position);
        if (groundPlant != null && !groundPlant.IsDead)
        {
            return groundPlant;
        }
        return null;
    }
    #endregion

    #region 墓碑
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
    #endregion

    #region 箱子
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
    #endregion

    #region 漂浮物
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
    #endregion

    #region 弹坑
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
    #endregion

    #region 基底植物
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
    #endregion

    #region 我艹！冰！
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

    public bool HasIce(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return false;
        return info.hasIce;
    }
    #endregion

    #region 梯子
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
    #endregion

    #region 矿石
    public Ore GetOre(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.ore;
    }

    public bool HasOre(Vector3Int position)
    {
        return GetOre(position) != null;
    }

    public void AddOre(Ore ore, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.ore = ore;
    }

    public void RemoveOre(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.ore = null;
    }
    #endregion

    #region 建筑判定
    public bool ConstructionPlaceable(BaseConstruction construction, Vector3Int position)
    {
        if (!CheckLegalGrid(position))
            return false;

        if (HasCrater(position))
            return false;

        if (HasIce(position))
            return false;

        if (HasCrate(position))
            return false;

        bool result = true;
        MapCellType cellType = GetMapCellType(position);
        switch (cellType)
        {
            case MapCellType.Ground:
                result = result && IsGroundPlaceable(construction, position);
                break;
            case MapCellType.Pool:
            case MapCellType.Roof:
            default:
                return false;
        }
        return result;
    }


    private bool IsGroundPlaceable(BaseConstruction _, Vector3Int position)
    {
        return !HasMainPlant(position) && !HasTombstone(position) && !HasOre(position) && !HasGroundPlant(position) && !HasConstruction(position);
    }

    #endregion

    #region 建筑
    public bool HasConstruction(Vector3Int position)
    {
        var info = GetConstruction(position);
        return info != null;
    }

    public BaseConstruction GetConstruction(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.construction;
    }

    public void AddConstruction(BaseConstruction construction, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.construction = construction;
    }

    public void RemoveConstruction(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.construction = null;
    }
    #endregion

    #region 更新
    /// <summary>
    /// 更新种植后的网格，标记为 是否为移动植物
    /// </summary>
    /// <param name="plant"></param>
    /// <param name="position"></param>
    /// <param name="isMove"></param>
    public void UpdateGridAfterPlacePlant(BasePlant plant, Vector3Int position, bool isMove)
    {
        if (plant.onlyOne)
            LevelManager.Instance.AddOnlyOneUnit(plant.GetType());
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

    public void UpdateGridAfterRemovePlant(BasePlant plant, Vector3Int position)
    {
        if (plant.onlyOne)
            LevelManager.Instance.RemoveOnlyOneUnit(plant.GetType());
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

    public void UpdateGridAfterPlaceConstruction(BaseConstruction construction, Vector3Int position)
    {
        AddConstruction(construction, position);
    }

    public void UpdateGridAfterRemoveConstruction(BaseConstruction _, Vector3Int position)
    {
        RemoveConstruction(position);
    }
    #endregion

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (boxInfos == null) return;

        int cols = boxInfos.GetLength(0);
        int rows = boxInfos.GetLength(1);

        if (grid == null) return;

        // 保存原 Gizmos 颜色和矩阵
        Color oldColor = Gizmos.color;
        Matrix4x4 oldMatrix = Gizmos.matrix;

        // 应用 Grid 的变换，使 Gizmos 与格子对齐
        Gizmos.matrix = grid.transform.localToWorldMatrix;

        Gizmos.color = Color.green;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                // 计算格子中心（Grid 本地空间）
                Vector3 center = grid.GetCellCenterLocal(new Vector3Int(x, y, 0));

                // 根据 Grid 布局计算格子大小
                Vector3 size;
                if (grid.cellLayout == GridLayout.CellLayout.Rectangle)
                {
                    size = new Vector3(grid.cellSize.x, grid.cellSize.y, 0f);
                }
                else if (grid.cellLayout == GridLayout.CellLayout.Isometric)
                {
                    // 等距布局下，格子实际占据的本地空间范围
                    size = new Vector3(grid.cellSize.x, grid.cellSize.y, 0f);
                }
                else
                {
                    size = new Vector3(grid.cellSize.x, grid.cellSize.y, 0f);
                }

                // 绘制边框（只画线框，不填充）
                Gizmos.DrawWireCube(center, size);

#if UNITY_EDITOR
                // 显示坐标文字
                Vector3 worldCenter = grid.transform.TransformPoint(center);
                UnityEditor.Handles.Label(worldCenter, $"({x},{y})");
#endif
            }
        }

        // 恢复 Gizmos 状态
        Gizmos.color = oldColor;
        Gizmos.matrix = oldMatrix;
    }
#endif
}
