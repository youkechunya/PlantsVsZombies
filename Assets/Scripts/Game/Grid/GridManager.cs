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
    /// <summary>
    /// 辅助网格（用于在主视角外的网格变化）
    /// </summary>
    public static Grid assistGrid;

    /// <summary>
    /// 辅助网格当前配置在哪张地图下（-1 表示未配置）
    /// </summary>
    private static int assistMapIndex = -1;

    // 列，用于线条聚焦
    public int Cols => boxInfos?.GetLength(0) ?? 0;
    // 行，用于线条聚焦
    public int Rows => boxInfos?.GetLength(1) ?? 0;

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

    /// <summary>
    /// 取某张地图对应的网格。当前地图直接用主网格，其他地图走辅助网格。
    /// </summary>
    private static Grid GetGridForMap(int mapIndex)
    {
        if (Instance == null || Instance.config == null || grid == null)
            return grid;

        // 关卡还没初始化完（没有 LevelRecorder）时只能退回主网格
        if (LevelRecorder.Instance == null || assistGrid == null)
            return grid;

        if (mapIndex < 0 || mapIndex >= Instance.config.gridConfig.grids.Count)
            return grid;

        if (mapIndex == LevelRecorder.Instance.CurrentMap)
            return grid;

        // 已经配置成这张地图了就不用重复设置
        if (assistMapIndex == mapIndex)
            return assistGrid;

        GridConfig.Grid data = Instance.config.gridConfig.grids[mapIndex];

        assistGrid.transform.SetLocalPositionAndRotation(data.gridPosition, Quaternion.Euler(180, 0, 0));
        assistGrid.cellLayout = GridLayout.CellLayout.Rectangle;
        assistGrid.cellSize = data.gridCellSize;
        assistGrid.cellGap = data.gridCellGap;

        assistMapIndex = mapIndex;
        return assistGrid;
    }

    /// <summary>
    /// 按格子所在的地图算世界坐标。跨地图放置必须用这个，不能直接用 GridManager.grid。
    /// </summary>
    public static Vector3 GetCellCenterWorld(Vector3Int cell)
    {
        // 获取地图索引
        int mapIndex = Instance == null || Instance.config == null
            ? -1
            : Util.GetRowInMapIndex(cell.y, Instance.config.gridConfig);

        if (mapIndex < 0)
            return grid.GetCellCenterWorld(cell);

        // 获取对应地图的网格世界坐标
        return GetGridForMap(mapIndex).GetCellCenterWorld(cell);
    }

    /// <summary>
    /// 按指定地图反算格子
    /// </summary>
    public static Vector3Int WorldToCell(Vector3 worldPosition, int mapIndex)
    {
        return GetGridForMap(mapIndex).WorldToCell(worldPosition);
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

    /// <summary>
    /// 把主网格恢复成该地图的默认矩形布局（忽略屋顶斜坡的等距/翻转配置）
    /// </summary>
    public void ResetGridToFlat(int mapIndex)
    {
        GridConfig.Grid data = config.gridConfig.grids[mapIndex];
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        grid.cellSize = data.gridCellSize;
        grid.cellGap = data.gridCellGap;
        grid.transform.SetLocalPositionAndRotation(data.gridPosition, Quaternion.Euler(180, 0, 0));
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
        if (plant == null)
        {
            //Debug.Log("传入植物为空，不可种植");
            return false;
        }

        if (!CheckLegalGrid(position))
        {
            //Debug.Log("传入植物的种植位置不合法，不可种植");
            return false;
        }

        if (HasCrater(position))
        {
            //Debug.Log("传入植物的种植位置存在弹坑，不可种植");
            return false;
        }

        if (HasIce(position))
        {
            //Debug.Log("传入植物的种植位置存在冰道，不可种植");
            return false;
        }

        if (HasConstruction(position))
        {
            return false;
        }

        bool result = true;
        if (plant.plantType == PlantType.GraveBuster)
        {
            return HasTombstone(position);
        }
        else if (plant.plantType == PlantType.CoffeeBean)
        {
            return true;
        }
        else if (PlantRules.cannotPlaceOnPot.Contains(plant.plantType))
        {
            BaseGroundPlant groundPlant = GetGroundPlant(position);
            if (groundPlant != null && groundPlant.plantType == PlantType.Pot)
            {
                //Debug.Log("传入植物不可种植在花盆上");
                return false;
            }
        }
        else if (PlantRules.lowFlyPlant.Contains(plant.plantType))
        {
            BasePlant lowFlyPlant = GetLowFlyPlant(position);
            return lowFlyPlant == null;
        }
        else if (PlantRules.highFlyPlant.Contains(plant.plantType))
        {
            BasePlant highFlyPlant = GetHighFlyPlant(position);
            return highFlyPlant == null;
        }
        // 南瓜的特殊判定
        if (plant.plantType == PlantType.Pumpkin)
        {
            result = result && !HasSpecificPlant(typeof(CobCannon), position);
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

        if (PlantRules.unTakeUpASlotPlant.Contains(plantType))
            return true;

        if (plantType == PlantType.LilyPad)
        {
            //Debug.Log("睡莲不可种植在陆地上");
            return false;
        }

        if (plantType == PlantType.Pot)
            return !HasGroundPlant(position) && !HasMainPlant(position) && !HasTombstone(position)
                   && CheckLegalGrid(position);

        if (PlantRules.stackablePlant.Contains(plantType))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                && !HasTombstone(position);
        }

        if (firstPlace)
        {
            if (PlantRules.baseRequiredPlant.Contains(plantType))
            {
                if (plantType == PlantType.CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && !ContainStackablePlant(typeof(Pumpkin), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0))
                        && !ContainStackablePlant(typeof(Pumpkin), position + new Vector3Int(1, 0));
                else
                {
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
                }
            }
        }
        else
        {
            if (plantType == PlantType.CobCannon)
            {
                Vector3Int frontPos = position + new Vector3Int(1, 0);
                return !HasMainPlant(position) && !HasTombstone(position)
                    && !ContainStackablePlant(typeof(Pumpkin), position)
                    && !HasMainPlant(frontPos) && !HasTombstone(frontPos)
                    && !ContainStackablePlant(typeof(Pumpkin), frontPos);
            }
        }

        if (PlantRules.aquaticPlant.Contains(plant.plantType))
        {
            //Debug.Log("水生植物不可种植在陆地上");
            return false;
        }
        else
            return !HasMainPlant(position) && !HasTombstone(position);
    }

    private bool IsPoolPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (PlantRules.unTakeUpASlotPlant.Contains(plantType) && HasGroundPlant(position))
            return true;

        if (plantType == PlantType.LilyPad)
            return !HasGroundPlant(position) && !HasMainPlant(position) && CheckLegalGrid(position);

        if (plantType == PlantType.Pot)
        {
            //Debug.Log("花盆不可种植在水上");
            return false;
        }

        if (PlantRules.stackablePlant.Contains(plantType))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && HasGroundPlant(position);
        }

        if (PlantRules.cannotPlaceOnLilyPad.Contains(plantType) && HasGroundPlant(position))
        {
            //Debug.Log("传入植物不可种植在睡莲上");
            return false;
        }

        if (firstPlace)
        {
            if (PlantRules.baseRequiredPlant.Contains(plantType))
            {
                if (plantType == PlantType.CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && !ContainStackablePlant(typeof(Pumpkin), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0))
                        && !ContainStackablePlant(typeof(Pumpkin), position + new Vector3Int(1, 0));
                else if (plantType == PlantType.Cattail)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position) && !HasMainPlant(position);
                else
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
            }
        }
        else
        {
            if (plantType == PlantType.CobCannon)
                return !HasMainPlant(position) && HasGroundPlant(position)
                    && !ContainStackablePlant(typeof(Pumpkin), position)
                    && !HasMainPlant(position + new Vector3Int(1, 0)) && HasGroundPlant(position + new Vector3Int(1, 0))
                    && !ContainStackablePlant(typeof(Pumpkin), position + new Vector3Int(1, 0));
        }

        if (PlantRules.aquaticPlant.Contains(plant.plantType))
            return !HasMainPlant(position) && !HasGroundPlant(position);
        else
            return !HasMainPlant(position) && HasGroundPlant(position);
    }

    private bool IsRoofPlaceable(BasePlant plant, Vector3Int position, bool firstPlace)
    {
        PlantType plantType = plant.plantType;

        if (PlantRules.unTakeUpASlotPlant.Contains(plantType) && HasGroundPlant(position))
            return true;

        if (plantType == PlantType.LilyPad)
            return false;

        if (plantType == PlantType.Pot)
            return !HasGroundPlant(position) && !HasTombstone(position) && CheckLegalGrid(position);

        if (PlantRules.stackablePlant.Contains(plant.plantType) && HasGroundPlant(position))
        {
            return !ContainStackablePlant(plant.GetType(), position)
                   && HasGroundPlant(position);
        }

        if (firstPlace)
        {
            if (PlantRules.baseRequiredPlant.Contains(plant.plantType))
            {
                if (plantType == PlantType.CobCannon)
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position)
                        && !ContainStackablePlant(typeof(Pumpkin), position)
                        && HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position + new Vector3Int(1, 0))
                        && !ContainStackablePlant(typeof(Pumpkin), position + new Vector3Int(1, 0));
                else
                    return HasSpecificPlant(Util.GetBasePlantType(plant.requirePlantType), position);
            }
        }
        else
        {
            if (plantType == PlantType.CobCannon)
                return !HasMainPlant(position) && HasGroundPlant(position)
                        && !ContainStackablePlant(typeof(Pumpkin), position)
                        && !HasMainPlant(position + new Vector3Int(1, 0)) && HasGroundPlant(position + new Vector3Int(1, 0))
                        && !ContainStackablePlant(typeof(Pumpkin), position + new Vector3Int(1, 0));
        }

        if (PlantRules.aquaticPlant.Contains(plant.plantType))
        {
            //Debug.Log("水生植物不可种植在屋顶上");
            return false;
        }
        else
            return !HasMainPlant(position) && HasGroundPlant(position);
    }

    public bool ConstructionPlaceable(BaseConstruction construction, Vector3Int position)
    {
        if (construction == null)
        {
            //Debug.Log("传入建筑为空，不可放置");
            return false;
        }

        if (!CheckLegalGrid(position))
        {
            //Debug.Log("传入建筑的种植位置不合法，不可放置");
            return false;
        }

        if (HasCrater(position))
        {
            //Debug.Log("传入建筑的种植位置存在弹坑，不可放置");
            return false;
        }

        if (HasIce(position))
        {
            //Debug.Log("传入建筑的种植位置存在冰道，不可放置");
            return false;
        }

        bool result = true;
        MapCellType cellType = GetMapCellType(position);
        switch (cellType)
        {
            case MapCellType.Ground:
                if (ConstructionRules.breakPlantConstructions.Contains(construction.constructionType))
                    result = result && !HasCrate(position) && !HasConstruction(position) && !HasTombstone(position);
                else
                    result = result && !HasCrate(position) && !HasConstruction(position) && !HasMainPlant(position) && !HasTombstone(position) && !HasGroundPlant(position);
                break;
            case MapCellType.Pool:
                return false;
            case MapCellType.Roof:
                return false;
            default:
                return false;
        }
        return result;
    }

    /// <summary>
    /// 按屏幕距离找最近的格子。
    /// 等距网格下 WorldToCell 会偏，必须用屏幕空间比较。
    /// </summary>
    public static Vector3Int GetPreciseCell(Camera cam, Vector3 worldPos, int searchRange = 3)
    {
        if (grid == null || cam == null)
            return Vector3Int.zero;

        Vector3Int baseCell = grid.WorldToCell(worldPos);
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

        Vector3Int nearest = baseCell;
        float min = float.MaxValue;

        for (int dx = -searchRange; dx <= searchRange; dx++)
        {
            for (int dy = -searchRange; dy <= searchRange; dy++)
            {
                Vector3Int test = new(baseCell.x + dx, baseCell.y + dy, 0);
                Vector3 cellScreen = cam.WorldToScreenPoint(grid.GetCellCenterWorld(test));

                float d = Vector2.Distance(screenPos, cellScreen);

                if (d < min)
                {
                    min = d;
                    nearest = test;
                }
            }
        }
        return nearest;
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
        var info = GetMainPlant(position);
        return info != null;
    }

    public BasePlant GetMainPlant(Vector3Int position)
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
    /// 查看该格子是否存在指定植物，注意：无法查看叠种植物，请移步 ContainStackablePlant() 方法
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

    public BasePlant GetPlant(Vector3Int position)
    {
        BasePlant plant = GetMainPlant(position);
        if (plant != null && !plant.IsDead)
        {
            return plant;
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

    public bool ExistAnyPlant(Vector3Int position)
    {
        BasePlant plant = GetMainPlant(position);
        if (plant != null && !plant.IsDead)
        {
            return true;
        }
        List<BasePlant> plants = GetAllStackablePlant(position);
        if (plants != null)
        {
            foreach (var stackablePlant in plants)
            {
                if (stackablePlant != null)
                    return true;
            }
        }
        BaseGroundPlant groundPlant = GetGroundPlant(position);
        if (groundPlant != null && !groundPlant.IsDead)
        {
            return true;
        }
        plant = GetLowFlyPlant(position);
        return plant != null;
    }

    public List<BasePlant> GetAllPlantWillBeAttackInGround(Vector3Int position)
    {
        var result = GetAllPlantAtGround(position);
        BasePlant plant = GetLowFlyPlant(position);
        if (plant != null && !plant.IsDead && !result.Contains(plant))
            result.Add(plant);
        return result;
    }

    public List<BasePlant> GetAllPlantAtGround(Vector3Int position)
    {
        List<BasePlant> result = new();
        BasePlant plant = GetMainPlant(position);
        if (plant != null && !plant.IsDead)
        {
            result.Add(plant);
        }
        List<BasePlant> plants = GetAllStackablePlant(position);
        if (plants != null)
        {
            foreach (var stackablePlant in plants)
            {
                if (stackablePlant != null)
                    result.Add(stackablePlant);
            }
        }
        BaseGroundPlant groundPlant = GetGroundPlant(position);
        if (groundPlant != null && !groundPlant.IsDead)
        {
            result.Add(groundPlant);
        }
        return result;
    }

    public BasePlant GetAnyPlantExclude(Vector3Int position, BasePlant basePlant)
    {
        BasePlant plant = GetMainPlant(position);
        if (plant != null && !plant.IsDead && plant != basePlant)
        {
            return plant;
        }
        List<BasePlant> plants = GetAllStackablePlant(position);
        if (plants != null && plant != basePlant)
        {
            foreach (var stackablePlant in plants)
            {
                if (stackablePlant != null)
                    return stackablePlant;
            }
        }
        BaseGroundPlant groundPlant = GetGroundPlant(position);
        if (groundPlant != null && !groundPlant.IsDead && plant != basePlant)
        {
            return groundPlant;
        }
        plant = GetLowFlyPlant(position);
        return plant;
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
        result = result && !ExistAnyPlant(position);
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

    #region 低空植物
    public bool HasLowFlyPlant(Vector3Int position)
    {
        var info = GetLowFlyPlant(position);
        return info != null;
    }

    public BasePlant GetLowFlyPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.lowFlyPlant;
    }

    public void AddLowFlyPlant(BasePlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.lowFlyPlant = plant;
    }

    public void RemoveLowFlyPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.lowFlyPlant = null;
    }
    #endregion

    #region 高空植物
    public bool HasHighFlyPlant(Vector3Int position)
    {
        var info = GetHighFlyPlant(position);
        return info != null;
    }

    public BasePlant GetHighFlyPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return null;
        return info.highFlyPlant;
    }

    public void AddHighFlyPlant(BasePlant plant, Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.highFlyPlant = plant;
    }

    public void RemoveHighFlyPlant(Vector3Int position)
    {
        var info = GetBoxInfo(position);
        if (info == null)
            return;
        info.highFlyPlant = null;
    }
    #endregion

    #region 建筑
    /// <summary>
    /// 查看该格子是否存在建筑
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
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
        if (PlantRules.limitExistPlant.ContainsKey(plant.plantType))
            GameState.AddLimitExistPlant(plant.plantType);
        if (PlantRules.baseRequiredPlant.Contains(plant.plantType))
        {
            if (plant is Cattail cattail)
            {
                if (!isMove)
                {
                    BasePlant needRemovePlant = GetGroundPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant.name, needRemovePlant.gameObject);
                    RemoveGroundPlant(position);
                    LevelRecorder.Instance.PlantCount--;
                }
                AddMainPlant(plant, position);
            }
            else if (plant.plantType == PlantType.CobCannon)
            {
                Vector3Int cellFrontPosition = position;
                cellFrontPosition.x += 1;
                if (!isMove)
                {
                    BasePlant needRemovePlant1 = GetMainPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant1.name, needRemovePlant1.gameObject);
                    RemoveMainPlant(position);
                    BasePlant needRemovePlant2 = GetMainPlant(cellFrontPosition);
                    GameEvents.OnReturnToPool(needRemovePlant2.name, needRemovePlant2.gameObject);
                    RemoveMainPlant(cellFrontPosition);
                    LevelRecorder.Instance.PlantCount -= 2;
                }
                AddMainPlant(plant, position);
                AddMainPlant(plant, cellFrontPosition);
            }
            else
            {
                if (!isMove)
                {
                    BasePlant needRemovePlant = GetMainPlant(position);
                    GameEvents.OnReturnToPool(needRemovePlant.name, needRemovePlant.gameObject);
                    RemoveMainPlant(position);
                    LevelRecorder.Instance.PlantCount--;
                }
                AddMainPlant(plant, position);
            }
        }
        if (plant.plantType == PlantType.LilyPad)
        {
            AddGroundPlant(plant.GetComponent<LilyPad>(), position);
        }
        else if (plant.plantType == PlantType.Pot)
        {
            AddGroundPlant(plant.GetComponent<Pot>(), position);
        }
        else if (PlantRules.stackablePlant.Contains(plant.plantType))
        {
            AddStackablePlant(plant, position);
        }
        else if (PlantRules.lowFlyPlant.Contains(plant.plantType))
        {
            AddLowFlyPlant(plant, position);
        }
        else if (PlantRules.highFlyPlant.Contains(plant.plantType))
        {
            AddHighFlyPlant(plant, position);
        }
        else if (PlantRules.unTakeUpASlotPlant.Contains(plant.plantType))
        {

        }
        else
        {
            AddMainPlant(plant, position);
        }
        LevelRecorder.Instance.PlantCount++;
        plant.CellPosition = position;
    }

    public void UpdateGridAfterRemovePlant(BasePlant plant, Vector3Int position)
    {
        if (PlantRules.limitExistPlant.ContainsKey(plant.plantType))
            GameState.RemoveLimitExistPlant(plant.plantType);
        if (PlantRules.baseRequiredPlant.Contains(plant.plantType))
        {
            if (plant.plantType == PlantType.CobCannon)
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
        if (PlantRules.groundPlant.Contains(plant.plantType))
        {
            RemoveGroundPlant(position);
        }
        else if (PlantRules.stackablePlant.Contains(plant.plantType))
        {
            RemoveStackablePlant(plant, position);
        }
        else if (PlantRules.lowFlyPlant.Contains(plant.plantType))
        {
            RemoveLowFlyPlant(position);
        }
        else if (PlantRules.highFlyPlant.Contains(plant.plantType))
        {
            RemoveHighFlyPlant(position);
        }
        else
        {
            RemoveMainPlant(position);
        }
        LevelRecorder.Instance.PlantCount--;
    }

    public void UpdateGridAfterPlaceConstruction(BaseConstruction construction, Vector3Int position)
    {
        if (ConstructionRules.limitExistConstructions.ContainsKey(construction.constructionType))
            GameState.AddLimitExistConstruction(construction.constructionType);
        AddConstruction(construction, position);
    }

    public void UpdateGridAfterRemoveConstruction(BaseConstruction construction, Vector3Int position)
    {
        if (ConstructionRules.limitExistConstructions.ContainsKey(construction.constructionType))
            GameState.RemoveLimitExistConstruction(construction.constructionType);
        RemoveConstruction(position);
    }
    #endregion

    public BasePlant GetPlantInPosition(PlantType findPlant, Vector3Int cellPosition)
    {
        var info = GetMainPlant(cellPosition);
        if (info != null && info.plantType == findPlant)
            return info;
        var stackablePlants = GetAllStackablePlant(cellPosition);
        if (stackablePlants != null && stackablePlants.Count > 0)
        {
            foreach (var plant in stackablePlants)
            {
                if (plant.plantType == findPlant)
                    return plant;
            }
        }
        return null;
    }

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
