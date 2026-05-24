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
                case MapType.Roof:
                    plantGridInfo = new bool[9, 5];
                    plantObjGridInfo = new BasePlant[9, 5];
                    crateGridInfo = new bool[9, 5];
                    poolGridInfo = new int[9, 5];
                    tombstoneGridInfo = new GameObject[9, 5];
                    floatGridInfo = new GameObject[9, 5];
                    lilyPadGridInfo = new LilyPad[9, 5];
                    iceGridInfo = new bool[9, 5];
                    stackableGridInfo = new Dictionary<Type, BasePlant>[9, 5];
                    InitializedStackableGrid(9, 5);
                    basePlantGridInfo = new Dictionary<Type, GameObject>[9, 5];
                    InitializedBasePlantGrid(9, 5);
                    hasPool = false;
                    InitializedPool(9, 5);
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    plantGridInfo = new bool[9, 6];
                    plantObjGridInfo = new BasePlant[9, 6];
                    crateGridInfo = new bool[9, 6];
                    poolGridInfo = new int[9, 6];
                    tombstoneGridInfo = new GameObject[9, 6];
                    floatGridInfo = new GameObject[9, 6];
                    lilyPadGridInfo = new LilyPad[9, 6];
                    iceGridInfo = new bool[9, 6];
                    stackableGridInfo = new Dictionary<Type, BasePlant>[9, 6];
                    InitializedStackableGrid(9, 6);
                    basePlantGridInfo = new Dictionary<Type, GameObject>[9, 6];
                    InitializedBasePlantGrid(9, 6);
                    hasPool = true;
                    InitializedPool(9, 6);
                    break;
            }
        }
    }

    private bool hasPool;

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
        if (poolGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 2)
        {
            //       不存在植物                    不存在墓碑                       不存在冰道
            return !ExistPlant(cellPosition) && !ExistTombstone(cellPosition) && !ExistIce(cellPosition);
        }
        // 如果在水池上
        else
        {
            //      不存在植物                   存在睡莲
            return !ExistPlant(cellPosition) && ExistLilyPad(cellPosition);
        }

    }

    /// <summary>
    /// 更新网格状态，status = 0时为放置，= 1时为销毁
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdatePlantGrid(Vector3Int position, int status, BasePlant plant)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        plantGridInfo[x, y] = status == 0;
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
        return !ExistPlant(cellPosition) && !ExistCrate(cellPosition) && !ExistLilyPad(cellPosition);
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

    #region 泳池信息
    /// <summary>
    /// 泳池网格信息  为 2 即陆地，否则为泳池：0为无睡莲   1为有睡莲
    /// </summary>
    private int[,] poolGridInfo;
    public bool CheckGridCanPlaceLilyPad(Vector3Int cellPosition)
    {
        if (poolGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 2)
            return false;

        return !ExistLilyPad(cellPosition);
    }

    /// <summary>
    /// 更新水池网格状态，status = 0时为销毁睡莲，= 1时为放置睡莲， = 2时为陆地标记
    /// </summary>
    /// <param name="position"></param>
    /// <param name="status"></param>
    public void UpdatePoolGrid(Vector3Int position, int status)
    {
        int x = position.x + 6;
        int y = position.y + 3;

        poolGridInfo[x, y] = status;
        if (status == 0) RemoveLilyPadGrid(position);
    }

    /// <summary>
    /// 查看该水格子是否存在睡莲 
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool ExistLilyPad(Vector3Int position)
    {
        return poolGridInfo[position.x + 6, position.y + 3] == 1;
    }

    /// <summary>
    /// 判断当前格子是否为水池  True:水池    False:陆地
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public bool CheckIsPool(Vector3Int position)
    {
        return poolGridInfo[position.x + 6, position.y + 3] != 2;
    }

    /// <summary>
    /// 初始化水池
    /// </summary>
    private void InitializedPool(int width, int height)
    {
        for (int x = -6; x < width - 6; x++)
        {
            for (int y = -3; y <= height - 4; y++)
            {
                UpdatePoolGrid(new Vector3Int(x, y), 2);
            }
        }
        if (hasPool)
        {
            for (int x = -6; x <= 2; x++)
            {
                for (int y = -1; y < 1; y++)
                {
                    UpdatePoolGrid(new Vector3Int(x, y), 0);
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

    #region 睡莲信息（存储的是睡莲的物体脚本，用于获取当前格子的睡莲）
    /// <summary>
    /// 泳池睡莲信息
    /// </summary>
    private LilyPad[,] lilyPadGridInfo;

    public void AddLilyPadGrid(Vector3Int position, LilyPad lilyPad)
    {
        if (lilyPadGridInfo == null) return;

        int x = position.x + 6;
        int y = position.y + 3;

        lilyPadGridInfo[x, y] = lilyPad;
    }

    private void RemoveLilyPadGrid(Vector3Int position)
    {
        if (lilyPadGridInfo == null) return;

        int x = position.x + 6;
        int y = position.y + 3;

        lilyPadGridInfo[x, y] = null;
    }

    public LilyPad GetLilyPad(Vector3Int position)
    {
        return lilyPadGridInfo[position.x + 6, position.y + 3];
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
        if (poolGridInfo[cellPosition.x + 6, cellPosition.y + 3] == 2)
        {
            //       不存在该种植物                                不存在墓碑                       不存在冰道
            return !ExistStackablePlant(cellPosition, plant) && !ExistTombstone(cellPosition) && !ExistIce(cellPosition);
        }
        // 如果在水池上
        else
        {
            //      不存在该种植物                                  存在睡莲
            return !ExistStackablePlant(cellPosition, plant) && ExistLilyPad(cellPosition);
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
            Debug.LogWarning($"底座植物 {plantType.Name} 已存在于位置 {position}，跳过添加");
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
        if (CheckIsPool(position))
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

        Gizmos.color = Color.white;
        Vector3 cellSize = grid.cellSize;

        int width = plantGridInfo.GetLength(0);
        int height = plantGridInfo.GetLength(1);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int cellPosition = new Vector3Int(x - 6, y - 3);
                Vector3 worldPos = grid.CellToWorld(cellPosition) + grid.cellSize / 2;

                // 根据格子类型设置颜色
                if (poolGridInfo != null && poolGridInfo[x, y] == 2)
                {
                    // 陆地
                    if (CheckGridPlaceable(cellPosition))
                        Gizmos.color = new Color(0, 1, 0, 0.3f);  // 可种植绿色
                    else if (ExistPlant(cellPosition))
                        Gizmos.color = new Color(1, 0, 0, 0.3f);  // 有植物红色
                    else if (ExistTombstone(cellPosition))
                        Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);  // 墓碑灰色
                    else
                        Gizmos.color = new Color(1, 1, 0, 0.2f);  // 不可种植黄色
                }
                else if (poolGridInfo != null)
                {
                    // 水池
                    if (ExistLilyPad(cellPosition))
                        Gizmos.color = new Color(0, 1, 1, 0.3f);  // 有睡莲青色
                    else
                        Gizmos.color = new Color(0, 0, 1, 0.2f);  // 水池蓝色
                }
                else
                {
                    continue;
                }

                // 绘制格子
                Gizmos.DrawCube(worldPos, cellSize * 0.9f);

                // 绘制边框
                Gizmos.color = Color.white;
                Gizmos.DrawWireCube(worldPos, cellSize * 0.9f);

                // 如果有冰道，绘制冰道标记
                if (iceGridInfo != null && iceGridInfo[x, y])
                {
                    Gizmos.color = new Color(0.5f, 0.8f, 1f, 0.5f);
                    Gizmos.DrawCube(worldPos, cellSize * 0.7f);
                }
            }
        }

        // 绘制坐标文字（可选，在Scene视图中显示格子坐标）
        if (UnityEditor.Selection.activeGameObject == gameObject)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontSize = 12;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x - 6, y - 3);
                    Vector3 worldPos = grid.CellToWorld(cellPosition) + grid.cellSize / 2;
                    worldPos.y -= grid.cellSize.y / 3;

                    UnityEditor.Handles.BeginGUI();
                    Vector3 screenPos = UnityEditor.HandleUtility.WorldToGUIPoint(worldPos);
                    UnityEngine.GUI.Label(new Rect(screenPos.x - 20, screenPos.y - 10, 40, 20),
                        $"{cellPosition.x},{cellPosition.y}", style);
                    UnityEditor.Handles.EndGUI();
                }
            }
        }
    }
#endif
}
