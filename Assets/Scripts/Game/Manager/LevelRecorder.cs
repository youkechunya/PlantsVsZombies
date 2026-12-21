using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 关卡实时记录器
/// </summary>
public class LevelRecorder : MonoBehaviour
{
    public static LevelRecorder Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    [Serializable]
    /// <summary>
    /// 每行的具体信息
    /// </summary>
    private class RowInfomation
    {
        /// <summary>
        /// 此行存在的攻击性植物数量
        /// </summary>
        public int attackPlantCount = 0;
        /// <summary>
        /// 出现过的僵尸种类（用于计算权重）
        /// </summary>
        public List<ZombieType> allZombieType = new();
        /// <summary>
        /// 对每种僵尸的数量存储
        /// </summary>
        public Dictionary<ZombieType, int> zombieCount = new();
        /// <summary>
        /// 对每种僵尸的威胁权重存储
        /// </summary>
        public Dictionary<ZombieType, float> threat = new();
        /// <summary>
        /// 存在的僵尸列表
        /// </summary>
        public List<GameObject> zombieList = new();

        /// <summary>
        /// 是否处于最高威胁状态
        /// </summary>
        public bool inTopThreat;

        /// <summary>
        /// 最高威胁剩余时间（秒）
        /// </summary>
        public float topThreatRemain;
    }

    public bool startGame;

    public PlantCommander plantCommander;
    public ZombieCommander zombieCommander;

    private readonly Dictionary<int, RowInfomation> rowInfos = new();

    private LevelConfig levelConfig;

    private int currentMap;
    /// <summary>
    /// 玩家当前看的地图
    /// </summary>
    public int CurrentMap
    {
        get { return currentMap; }
        set
        {
            currentMap = value;
            Vector3 targetPosition = levelConfig.mapConfig.maps[currentMap].cameraPosition;
            targetPosition.z = -10;
            Camera.main.transform.position = targetPosition;
            grid.transform.SetLocalPositionAndRotation(levelConfig.gridConfig.grids[currentMap].gridPosition, Quaternion.Euler(180, 0, 0));
            grid.cellLayout = GridLayout.CellLayout.Rectangle;
            grid.cellSize = levelConfig.gridConfig.grids[currentMap].gridCellSize;
            grid.cellGap = levelConfig.gridConfig.grids[currentMap].gridCellGap;
        }
    }

    /// <summary>
    /// 最高级威胁权重
    /// </summary>
    private const float MaxThreatWeight = 999f;

    public Grid grid;

    private int plantCount = 0;
    public int PlantCount
    {
        get { return plantCount; }
        set
        {
            plantCount = value;
        }
    }

    private void Update()
    {
        foreach (var item in rowInfos)
        {
            if (!item.Value.inTopThreat)
                continue;

            item.Value.topThreatRemain -= Time.deltaTime;
            if (item.Value.topThreatRemain <= 0f)
            {
                item.Value.topThreatRemain = 0f;
                item.Value.inTopThreat = false;
            }
        }
        bool counter = false;
        foreach (var item in rowInfos)
        {
            if (item.Value.inTopThreat)
                counter = true;
        }
        if (plantCommander != null)
            plantCommander.Counter = counter;
    }

    public void Initialized(LevelConfig levelConfig)
    {
        this.levelConfig = levelConfig;
        rowInfos.Clear();
        for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
        {
            for (int j = levelConfig.gridConfig.grids[i].topLeftCorner.x; j <= levelConfig.gridConfig.grids[i].bottomRightCorner.x; j++)
            {
                rowInfos.Add(j, new());
            }
        }
        if (GameState.PlayerFaction == GameFaction.Zombie)
        {
            GameObject plantCommander = new();
            PlantCommander plantCommanderConfig = plantCommander.AddComponent<PlantCommander>();
            plantCommanderConfig.LevelConfig = levelConfig;
            plantCommanderConfig.name = "PlantCommander";
            plantCommanderConfig.plantCountText = LevelManager.Instance.plantRemainText;
            this.plantCommander = plantCommanderConfig;
            LevelManager.Instance.plantCommander = plantCommanderConfig;
        }
        else
            LevelManager.Instance.plantRemainText.gameObject.SetActive(false);

        if (levelConfig.zombieCommanderAppear)
        {
            GameObject zombieCommander = new();
            ZombieCommander zombieCommanderConfig = zombieCommander.AddComponent<ZombieCommander>();
            zombieCommanderConfig.LevelConfig = levelConfig;
            zombieCommanderConfig.name = "ZombieCommander";
            this.zombieCommander = zombieCommanderConfig;
            LevelManager.Instance.zombieCommander = zombieCommanderConfig;
        }

        grid = GridManager.grid;
        CurrentMap = 0;
    }

    public void AddZombie(int row, BaseZombie zombie)
    {
        if (row < 0)
            return;

        if (!rowInfos[row].allZombieType.Contains(zombie.zombieData.type))
            rowInfos[row].allZombieType.Add(zombie.zombieData.type);

        if (rowInfos[row].zombieCount.ContainsKey(zombie.zombieData.type))
            rowInfos[row].zombieCount[zombie.zombieData.type]++;
        else
            rowInfos[row].zombieCount.Add(zombie.zombieData.type, 1);

        if (!rowInfos[row].threat.ContainsKey(zombie.zombieData.type))
            rowInfos[row].threat.Add(zombie.zombieData.type, zombie.zombieData.threatWeight);

        rowInfos[row].zombieList.Add(zombie.gameObject);
    }

    public void RemoveZombie(int row, BaseZombie zombie)
    {
        if (row < 0)
            return;

        if (rowInfos[row].zombieCount.ContainsKey(zombie.zombieData.type))
            rowInfos[row].zombieCount[zombie.zombieData.type]--;

        rowInfos[row].zombieList.Remove(zombie.gameObject);
    }

    public float CalculateThreat(int row)
    {
        if (row < 0)
            return 0;

        float result = 1.0f;
        RowInfomation rowInfo = rowInfos[row];
        if ((rowInfo.attackPlantCount == 0 && rowInfo.zombieList.Count != 0) || rowInfo.inTopThreat)
        {
            return MaxThreatWeight;
        }
        foreach (var zombie in rowInfo.allZombieType)
        {
            result += rowInfo.zombieCount[zombie] * rowInfo.threat[zombie];
        }
        result += CalculateXWeight(row);
        return result;
    }

    private float CalculateXWeight(int row)
    {
        if (row < 0)
            return 0;

        RowInfomation rowInfo = rowInfos[row];
        if (rowInfo.zombieList.Count == 0) return 0f;

        float minDistance = Mathf.Infinity;
        foreach (var zombie in rowInfo.zombieList)
        {
            if (zombie == null) continue;
            float distance = zombie.transform.position.x - transform.position.x;
            if (distance < 0.01f) distance = 0.01f;
            if (distance < minDistance) minDistance = distance;
        }

        if (minDistance <= 0.01f) minDistance = 0.01f;

        int mapIndex = Util.GetRowInMapIndex(row, levelConfig.gridConfig);
        float mapLength = levelConfig.gridConfig.grids[mapIndex].Cols;
        return mapLength / minDistance;
    }

    /// <summary>
    /// 查看是否有哪行进入僵尸靠近的高威胁状态
    /// </summary>
    /// <returns>第一个值为行数，第二个值为僵尸所在最近的网格 x 坐标，返回 -1 说明没有僵尸离家很近</returns>
    public (int, int) CheckCloseThreat()
    {
        // 遍历行信息
        foreach (var row in rowInfos)
        {
            // 遍历该行的僵尸列表
            foreach (var zombie in row.Value.zombieList)
            {
                // 计算僵尸离家的距离
                float distance = zombie.transform.position.x - transform.position.x;
                // 计算该僵尸的地图索引
                int mapIndex = Util.GetRowInMapIndex(zombie.GetComponent<BaseZombie>().Row, levelConfig.gridConfig);
                // 获取该地图的长度
                float mapLength = levelConfig.gridConfig.grids[mapIndex].Cols;
                // 如果离家距离小于临界值
                if (distance < transform.position.x + mapLength / 4)
                {
                    // 获取僵尸在网格中的坐标
                    Vector3Int cellPosition = GridManager.grid.WorldToCell(zombie.transform.position);
                    return (row.Key, cellPosition.x);
                }
            }
        }
        return (-1, 0);
    }

    public void AddAttackPlant(int row)
    {
        if (row < 0)
            return;

        RowInfomation rowInfo = rowInfos[row];
        rowInfo.attackPlantCount++;
    }

    public void LostAttackPlant(int row)
    {
        if (row < 0)
            return;

        RowInfomation rowInfo = rowInfos[row];
        rowInfo.attackPlantCount--;
    }

    /// <summary>
    /// 强制该行进入最高威胁状态，持续 duration 秒
    /// </summary>
    public void SetRowTopThreat(int row, float duration = 5f)
    {
        if (row < 0 || row >= rowInfos.Count) return;

        rowInfos[row].inTopThreat = true;
        rowInfos[row].topThreatRemain = duration;
    }
}
