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
                case MapType.Roof:
                    hasPool = false;
                    onRoof = true;
                    InitializedAllGrid(9, 5);
                    break;
            }
        }
    }

    private void InitializedAllGrid(int width, int height)
    {
        plantGridInfo = new bool[width, height];
        plantObjGridInfo = new BasePlant[width, height];
        crateGridInfo = new bool[width, height];
        groundGridInfo = new int[width, height];
        tombstoneGridInfo = new GameObject[width, height];
        floatGridInfo = new GameObject[width, height];
        baseGroundPlantGridInfo = new Dictionary<Type, BaseGroundPlant>[width, height];
        InitializedGroundPlantGrid(width, height);
        iceGridInfo = new bool[width, height];
        stackableGridInfo = new Dictionary<Type, BasePlant>[width, height];
        InitializedStackableGrid(width, height);
        basePlantGridInfo = new Dictionary<Type, GameObject>[width, height];
        InitializedBasePlantGrid(width, height);
        InitializedPool(width, height);
    }

    private bool hasPool;
    private bool onRoof;

    /// <summary>
    /// 种植网格
    /// </summary>
    public static Grid grid;

    #region 种植信息
    /// <summary>
    /// 种植网格信息
    /// </summary>
    private bool[,] plantGridInfo;
    private BasePlant[,] plantObjGridInfo;
    /// <summary>
    /// 查看当前格子是否可以种植   True：可种植     False：不可种植
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <returns></returns>
    public bool CheckGridPlaceable(Vector3Int cellPosition)
    {
        if (!CheckLegalGrid(cellPosition)) return false;

        // 如果在陆地上
        if (groundGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 0)
        {
            //       不存在植物                    不存在墓碑                       不存在冰道
            return !ExistPlant(cellPosition) && !ExistTombstone(cellPosition) && !ExistIce(cellPosition);
        }
        // 如果在水池上
        else if (groundGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 1)
        {
            //      不存在植物（不包括睡莲）               存在睡莲
            return !ExistPlant(cellPosition) && GetBaseGroundPlant(cellPosition, typeof(LilyPad)) != null;
        }
        // 如果在屋顶上
        else
        {
            //      不存在植物（不包括花盆）            存在花盆
            return !ExistPlant(cellPosition) && GetBaseGroundPlant(cellPosition,typeof(Pot)) != null;
        }
    }

    /// <summary>
    /// 更新网格状态
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdatePlantGrid(Vector3Int position, bool hasPlant, BasePlant plant)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        plantGridInfo[x, y] = hasPlant;
        plantObjGridInfo[x, y] = plant;
    }

    /// <summary>
    /// 查看该格子是否被占用，True 为存在， False 为不存在
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ExistPlant(Vector3Int position)
    {
        return plantGridInfo[position.x + 6, position.y + 3];
    }

    /// <summary>
    /// 检查格子是否合法
    /// </summary>
    public bool CheckLegalGrid(Vector3Int cellPosition)
    {
        // 检查 plantGridInfo 是否已初始化
        if (plantGridInfo == null) return false;

        int cols = plantGridInfo.GetLength(0);
        int rows = plantGridInfo.GetLength(1);

        int x = cellPosition.x + 6;
        int y = cellPosition.y + 3;
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }

    ///
    public BasePlant GetCellPlant(Vector3Int position)
    {
        return plantObjGridInfo[position.x + 6, position.y + 3];
    }
    #endregion

    #region 箱子信息
    /// <summary>
    /// 箱子网格信息
    /// </summary>
    private bool[,] crateGridInfo;
    /// <summary>
    /// 查看当前格子是否可以生成箱子
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <returns></returns>
    public bool CheckGridCanPlaceCrate(Vector3Int cellPosition)
    {
        return !ExistPlant(cellPosition)
            && !ExistCrate(cellPosition)
            && GetBaseGroundPlant(cellPosition, typeof(LilyPad)) == null
            && GetBaseGroundPlant(cellPosition, typeof(Pot)) == null;
    }

    /// <summary>
    /// 更新网格状态，status = 0时为放置，= 1时为销毁
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdateCrateGrid(Vector3Int position, int status)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        crateGridInfo[x, y] = status == 0;
    }

    /// <summary>
    /// 查看该格子是否存在箱子
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ExistCrate(Vector3Int position)
    {
        return crateGridInfo[position.x + 6, position.y + 3];
    }

    /// <summary>
    /// 查看当前是否存在合法格子用来放置箱子
    /// </summary>
    /// <returns></returns>
    public bool ExistLegalGridToPlaceCrate()
    {
        int cols = plantGridInfo.GetLength(0);
        int rows = plantGridInfo.GetLength(1);
        for (int i = 0; i < cols; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                // 没有被植物占用且没有被箱子占用的格子
                if (!plantGridInfo[i, j] && !crateGridInfo[i, j])
                    return true;
            }
        }
        return false;
    }
    #endregion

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
        return groundGridInfo[cellPosition.x + 6, cellPosition.y + 3];
    }

    /// <summary>
    /// 更新地板网格状态  0：陆地    1：水池    2：屋顶
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdateGroundGrid(Vector3Int position, int status)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        groundGridInfo[x, y] = status;
    }

    /// <summary>
    /// 初始化地板
    /// </summary>
    private void InitializedPool(int width, int height)
    {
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

    #region 墓碑信息
    /// <summary>
    /// 墓碑网格信息
    /// </summary>
    private GameObject[,] tombstoneGridInfo;
    /// <summary>
    /// 更新墓碑网格状态，status = 0时为放置，= 1时为销毁
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdateTombstoneGrid(Vector3Int position, GameObject obj)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        tombstoneGridInfo[x, y] = obj;
    }

    /// <summary>
    /// 查看该格子是否存在墓碑
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ExistTombstone(Vector3Int position)
    {
        return tombstoneGridInfo[position.x + 6, position.y + 3] != null && !ExistPlant(position);
    }

    /// <summary>
    /// 获取当前格子的墓碑
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <returns></returns>
    public GameObject GetGridStone(Vector3Int cellPosition)
    {
        return tombstoneGridInfo[cellPosition.x + 6, cellPosition.y + 3];
    }
    #endregion

    #region 漂浮物信息
    /// <summary>
    /// 泳池漂浮父物体信息
    /// </summary>
    private GameObject[,] floatGridInfo;
    /// <summary>
    /// 查看当前格是否存在漂浮物
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool CheckFloatExist(Vector3Int position)
    {
        return floatGridInfo[position.x + 6, position.y + 3] != null;
    }

    /// <summary>
    /// 设置漂浮物
    /// </summary>
    /// <param name="position"></param>
    /// <param name="floatObj"></param>
    public void UpdateFloatGrid(Vector3Int position, GameObject floatObj)
    {
        if (floatGridInfo == null) return;

        int x = position.x + 6;
        int y = position.y + 3;

        floatGridInfo[x, y] = floatObj;
    }

    /// <summary>
    /// 获取当前格的漂浮物
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public GameObject GetFloatObj(Vector3Int position)
    {
        return floatGridInfo[position.x + 6, position.y + 3];
    }
    #endregion

    #region 底盘植物信息（存储的是睡莲或花盆等底盘植物的物体脚本，用于获取当前格子的睡莲）
    /// <summary>
    /// 底盘植物信息
    /// </summary>
    private Dictionary<Type, BaseGroundPlant>[,] baseGroundPlantGridInfo;

    public void AddGroundPlantGrid(Vector3Int position, BaseGroundPlant baseGroundPlant)
    {
        if (baseGroundPlantGridInfo == null) return;

        int x = position.x + 6;
        int y = position.y + 3;

        baseGroundPlantGridInfo[x, y].Add(baseGroundPlant.GetType(), baseGroundPlant);
    }

    public void RemoveBaseGroundPlantGrid(Vector3Int position, Type groundPlantType)
    {
        if (baseGroundPlantGridInfo == null) return;

        int x = position.x + 6;
        int y = position.y + 3;

        baseGroundPlantGridInfo[x, y].Remove(groundPlantType);
    }

    public BaseGroundPlant GetBaseGroundPlant(Vector3Int position, Type groundPlantType)
    {
        var dict = baseGroundPlantGridInfo[position.x + 6, position.y + 3];
        if (dict.TryGetValue(groundPlantType, out var value))
        {
            return value;
        }
        return null;
    }


    private void InitializedGroundPlantGrid(int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                baseGroundPlantGridInfo[i, j] = new Dictionary<Type, BaseGroundPlant>();
            }
        }
    }
    #endregion

    #region 冰道信息
    /// <summary>
    /// 冰道信息
    /// </summary>
    private bool[,] iceGridInfo;
    /// <summary>
    /// 更新网格状态，status = 0时为消除，= 1时为铺冰
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdateIceGrid(Vector3Int position, int status)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        iceGridInfo[x, y] = status == 1;
    }

    /// <summary>
    /// 查看该格子是否被占用，True 为存在， False 为不存在
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ExistIce(Vector3Int position)
    {
        return iceGridInfo[position.x + 6, position.y + 3];
    }
    #endregion

    #region 可叠种信息
    /// <summary>
    /// 可叠种信息
    /// </summary>
    private Dictionary<Type, BasePlant>[,] stackableGridInfo;
    public bool CheckStackableGridPlaceable(Vector3Int cellPosition, Type plant)
    {
        if (!CheckLegalGrid(cellPosition)) return false;

        // 如果在陆地上
        if (groundGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 0)
        {
            //       不存在该种植物                                不存在墓碑                       不存在冰道
            return !ExistStackablePlant(cellPosition, plant) && !ExistTombstone(cellPosition) && !ExistIce(cellPosition);
        }
        // 如果在水池上
        else if (groundGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 1)
        {
            //      不存在该种植物                                  存在睡莲
            return !ExistStackablePlant(cellPosition, plant) && GetBaseGroundPlant(cellPosition, typeof(LilyPad)) != null;
        }
        else
        {
            //      不存在该种植物                                  存在花盆
            return !ExistStackablePlant(cellPosition, plant) && GetBaseGroundPlant(cellPosition, typeof(Pot)) != null;
        }
    }

    /// <summary>
    /// 查看该格子是否存在该叠种植物
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plant"></param>
    public bool ExistStackablePlant(Vector3Int position, Type plant)
    {
        return stackableGridInfo[position.x + 6, position.y + 3].ContainsKey(plant);
    }

    /// <summary>
    /// 添加格子的叠种信息
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plantType"></param>
    public void AddStackableGrid(Vector3Int position, Type plantType, BasePlant plantObj)
    {
        if (stackableGridInfo[position.x + 6, position.y + 3].ContainsKey(plantType))
            return;
        stackableGridInfo[position.x + 6, position.y + 3].Add(plantType, plantObj);
    }

    /// <summary>
    /// 移除该格子对于该植物的信息
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plant"></param>
    public void RemoveStackableGrid(Vector3Int position, Type plant)
    {
        stackableGridInfo[position.x + 6, position.y + 3].Remove(plant);
    }

    /// <summary>
    /// 查找当前格子是否存在该种植物，存在返回该植物，否则返回 null
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plant"></param>
    /// <returns></returns>
    public BasePlant GetStackablePlant(Vector3Int position, Type plant)
    {
        var dict = stackableGridInfo[position.x + 6, position.y + 3];
        if (dict.TryGetValue(plant, out var value))
        {
            return value;
        }
        return null;
    }

    private void InitializedStackableGrid(int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                stackableGridInfo[i, j] = new Dictionary<Type, BasePlant>();
            }
        }
    }
    #endregion

    #region 底座植物信息
    /// <summary>
    /// 底座植物信息
    /// </summary>
    private Dictionary<Type, GameObject>[,] basePlantGridInfo;

    /// <summary>
    /// 更新底座网格信息
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plantType"></param>
    /// <param name="plant"></param>
    public void AddBasePlantGrid(Vector3Int position, Type plantType, GameObject plant)
    {
        if (plantType == null || plant == null)
            return;

        var dict = basePlantGridInfo[position.x + 6, position.y + 3];
        if (dict.ContainsKey(plantType))
        {
            Debug.LogWarning("当前格子存在该种植物，取消更新网格");
            return;
        }

        dict.Add(plantType, plant);
    }

    /// <summary>
    /// 移除底座网格信息
    /// </summary>
    /// <param name="position"></param>
    public void RemoveBasePlantGrid(Vector3Int position, Type plantType)
    {
        if (plantType == null) return;
        if (!CheckLegalGrid(position)) return;

        var dict = basePlantGridInfo[position.x + 6, position.y + 3];
        if (dict.ContainsKey(plantType))
            dict.Remove(plantType);
    }

    /// <summary>
    /// 查看当前格子是否为目标底座
    /// </summary>
    /// <param name="position"></param>
    /// <param name="plantType"></param>
    /// <returns></returns>
    public bool CheckIsTargetBase(Vector3Int position, Type plantType)
    {
        return basePlantGridInfo[position.x + 6, position.y + 3].ContainsKey(plantType);
    }

    /// <summary>
    /// 获取场上所有底座类植物
    /// </summary>
    /// <param name="plantType"></param>
    /// <returns></returns>
    public List<GameObject> GetAllBasePlant(Type plantType)
    {
        List<GameObject> result = new();

        int width = basePlantGridInfo.GetLength(0);
        int height = basePlantGridInfo.GetLength(1);

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                var dict = basePlantGridInfo[i, j];
                if (dict != null && dict.ContainsKey(plantType))
                {
                    result.Add(dict[plantType]);
                }
            }
        }
        return result;
    }

    private void InitializedBasePlantGrid(int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                basePlantGridInfo[i, j] = new Dictionary<Type, GameObject>();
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
            if (config.mapType == MapType.Roof)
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

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (grid == null) return;
        if (plantGridInfo == null) return;

        Vector3 cellSize = grid.cellSize;

        int width = plantGridInfo.GetLength(0);
        int height = plantGridInfo.GetLength(1);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int cellPosition = new Vector3Int(x - 6, y - 3);
                Vector3 worldPos = grid.CellToWorld(cellPosition) + grid.cellSize / 2;

                // 根据格子类型设置边框颜色
                if (groundGridInfo != null && groundGridInfo[x, y] == 0)
                {
                    // 陆地
                    if (CheckGridPlaceable(cellPosition))
                        Gizmos.color = Color.green;  // 可种植绿色边框
                    else if (ExistPlant(cellPosition))
                        Gizmos.color = Color.red;  // 有植物红色边框
                    else if (ExistTombstone(cellPosition))
                        Gizmos.color = Color.gray;  // 墓碑灰色边框
                    else
                        Gizmos.color = Color.yellow;  // 不可种植黄色边框
                }
                else if (groundGridInfo != null && groundGridInfo[x, y] == 1)
                {
                    // 水池
                    if (GetBaseGroundPlant(cellPosition, typeof(LilyPad)) != null)
                        Gizmos.color = Color.cyan;  // 有睡莲青色边框
                    else
                        Gizmos.color = Color.blue;  // 水池蓝色边框
                }
                else if (groundGridInfo != null && groundGridInfo[x, y] == 2)
                {
                    // 屋顶
                    if (CheckGridPlaceable(cellPosition))
                        Gizmos.color = Color.green;  // 可种植绿色边框
                    else if (ExistPlant(cellPosition))
                        Gizmos.color = Color.red;  // 有植物红色边框
                    else
                        Gizmos.color = Color.yellow;  // 不可种植黄色边框
                }
                else
                {
                    continue;
                }

                // 绘制边框（纯色，不填充内部）
                Gizmos.DrawWireCube(worldPos, cellSize * 0.9f);

                // 如果有冰道，绘制冰道边框
                if (iceGridInfo != null && iceGridInfo[x, y])
                {
                    Gizmos.color = new Color(0.2f, 0.6f, 1f);  // 亮蓝色
                    Gizmos.DrawWireCube(worldPos, cellSize * 0.9f);
                    // 冰道额外绘制内层边框
                    Gizmos.DrawWireCube(worldPos, cellSize * 0.7f);
                }
            }
        }

        // 绘制坐标文字
        if (UnityEditor.Selection.activeGameObject == gameObject)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontSize = 12;
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x - 6, y - 3);
                    Vector3 worldPos = grid.CellToWorld(cellPosition) + grid.cellSize / 2;
                    worldPos.y -= grid.cellSize.y / 3;

                    UnityEditor.Handles.BeginGUI();
                    Vector3 screenPos = UnityEditor.HandleUtility.WorldToGUIPoint(worldPos);

                    // 黑色背景框
                    GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
                    GUIContent content = new GUIContent($"{cellPosition.x},{cellPosition.y}");
                    Vector2 contentSize = boxStyle.CalcSize(content);

                    GUI.color = new Color(0, 0, 0, 0.7f);
                    GUI.Box(new Rect(screenPos.x - contentSize.x / 2, screenPos.y - contentSize.y / 2, contentSize.x, contentSize.y), "");

                    GUI.color = Color.white;
                    UnityEngine.GUI.Label(new Rect(screenPos.x - contentSize.x / 2, screenPos.y - contentSize.y / 2, contentSize.x, contentSize.y),
                        $"{cellPosition.x},{cellPosition.y}", style);
                    UnityEditor.Handles.EndGUI();
                }
            }
        }
    }
#endif
}
