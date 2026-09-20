using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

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

    public PlantSpawner plantSpawner;

    [SerializeField] private List<RowInfomation> rowInfos = new();

    private int totalRow;
    private float mapLength;

    /// <summary>
    /// 最高级威胁权重
    /// </summary>
    private const float MaxThreatWeight = 999f;

    private void Update()
    {
        for (int i = 0; i < rowInfos.Count; i++)
        {
            var info = rowInfos[i];
            if (!info.inTopThreat) continue;

            info.topThreatRemain -= Time.deltaTime;
            if (info.topThreatRemain <= 0f)
            {
                info.topThreatRemain = 0f;
                info.inTopThreat = false;
            }
        }
        bool counter = false;
        for (int i = 0; i < rowInfos.Count; i++)
        {
            if (rowInfos[i].inTopThreat)
                counter = true;
        }
        plantSpawner.Counter = counter;
    }

    public void Initialized(LevelConfig levelConfig)
    {
        totalRow = levelConfig.gridConfig.Rows;
        mapLength = levelConfig.gridConfig.Cols / 2;
        rowInfos.Clear();
        // 生成行数
        for (int i = 0; i < totalRow; i++)
        {
            rowInfos.Add(new());
        }
        if (levelConfig.zombieFaction)
        {
            GameObject enemyPlantAdjutant = new();
            PlantSpawner plantSpawner = enemyPlantAdjutant.AddComponent<PlantSpawner>();
            plantSpawner.Config = levelConfig;
            plantSpawner.name = "PlantSpawner";
            this.plantSpawner = plantSpawner;
        }
    }

    public void AddZombie(int row, BaseZombie zombie)
    {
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
        if (rowInfos[row].zombieCount.ContainsKey(zombie.zombieData.type))
            rowInfos[row].zombieCount[zombie.zombieData.type]--;

        rowInfos[row].zombieList.Remove(zombie.gameObject);
    }

    public float CalculateThreat(int row)
    {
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

        return mapLength / minDistance;
    }

    /// <summary>
    /// 查看是否有哪行进入僵尸靠近的高威胁状态
    /// </summary>
    /// <returns>第一个值为行数，第二个值为僵尸所在最近的网格 x 坐标</returns>
    public (int, int) CheckCloseThreat()
    {
        for (int i = 0; i < totalRow; i++)
        {
            RowInfomation rowInfo = rowInfos[i];
            foreach (var zombie in rowInfo.zombieList)
            {
                float distance = zombie.transform.position.x - transform.position.x;
                if (distance < transform.position.x + mapLength / 4)
                {
                    Vector3Int cellPosition = GridManager.grid.WorldToCell(zombie.transform.position);
                    return (i, cellPosition.x);
                }
            }
        }
        return (-1, 0);
    }

    public void AddAttackPlant(int row)
    {
        RowInfomation rowInfo = rowInfos[row];
        rowInfo.attackPlantCount++;
    }

    public void LostAttackPlant(int row)
    {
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
