using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlantCommander : MonoBehaviour
{
    [Serializable]
    private class PlantContribution
    {
        public PlantType plantType;
        /// <summary>
        /// 贡献点
        /// </summary>
        public float contributePoint;
        /// <summary>
        /// 种植时间
        /// </summary>
        public float placeTime;

        public PlantContribution(PlantType plantType, float contributePoint, float placeTime)
        {
            this.plantType = plantType;
            this.contributePoint = contributePoint;
            this.placeTime = placeTime;
        }
    }

    public int sun;

    private int numberOfSunshineProduced;
    private float nextSunDuration;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;
            naturalSun = levelConfig.mapConfig.spawnSun;
            plantSeed = levelConfig.plantSeeds;

            cooldown.Clear();
            currentCooldown.Clear();
            int maxConsume = 0;
            for (int i = 0; i < plantSeed.Count; i++)
            {
                cooldown.Add(plantSeed[i].cooldown);
                currentCooldown.Add(0);
                if (Util.TryGetSeedObjectType(plantSeed[i], out PlantType result))
                    if (PlantRules.producePlant.Contains(result))
                        producePlantIndex = i;
                if (plantSeed[i].cost > maxConsume)
                    maxConsume = plantSeed[i].cost;
            }

            commanderData = DifficultManager.Instance.GetPlantCommanderDatas();
            sun = commanderData.originSun + levelConfig.plantCommanderOriginSun;
            placeDuration = commanderData.actionDuration;
            nextRemoveTimeRemain = commanderData.updateUselessPlantDuration;
            lowSunThreshold = maxConsume;
        }
    }

    /// <summary>
    /// 当前难度的习惯
    /// </summary>
    private PlantCommanderData commanderData;

    /// <summary>
    /// 可种植植物卡片
    /// </summary>
    private List<SeedData> plantSeed;
    /// <summary>
    /// 可种植植物的冷却
    /// </summary>
    private readonly List<float> cooldown = new();
    /// <summary>
    /// 当前冷却列表
    /// </summary>
    [SerializeField] private List<float> currentCooldown = new();

    /// <summary>
    /// 行动频率
    /// </summary>
    private float placeDuration;
    [SerializeField] private float nextPlaceTimeRemain;

    private bool naturalSun;

    /// <summary>
    /// 生产型植物在 seed 列表中的索引
    /// </summary>
    private int producePlantIndex = -1;

    /// <summary>
    /// 阳光低于这个值就优先补向日葵
    /// </summary>
    private int lowSunThreshold = 100;

    private int producePlantCount = 0;

    /// <summary>
    /// 植物贡献表
    /// </summary>
    private readonly Dictionary<Vector3Int, PlantContribution> plantContributionDict = new();

    /// <summary>
    /// 优化频率
    /// </summary>
    [SerializeField] private float nextRemoveTimeRemain;
    /// <summary>
    /// 每株植物的最短存在时间
    /// </summary>
    private readonly float minAliveTime = 60f;
    private readonly int removeProduceSunThreshold = 1000;
    private readonly int existProducePlantAtLease = 5;
    private int stableAttackPlants = 0;
    private readonly int overflowAttackPlant = 20;

    public Dictionary<int, GameObject> plantList = new();

    /// <summary>
    /// 阳光紧缺时，低费防御卡的价格上限
    /// </summary>
    [SerializeField] private int cheapDefenceCost = 75;
    /// <summary>
    /// 阳光紧缺但还买得起向日葵时，穿插一张低费防御的概率
    /// </summary>
    [SerializeField] private float lowSunDefenceChance = 0.35f;

    /// <summary>
    /// 是否处于反击状态
    /// </summary>
    private bool counter;
    public bool Counter
    {
        get => counter;
        set
        {
            counter = value;
            if (counter)
            {
                placeDuration = commanderData.enterHouseDefentDuration;
            }
            else
            {
                placeDuration = commanderData.actionDuration;
            }
        }
    }

    public TMP_Text plantCountText;

    private void Update()
    {
        if (LevelManager.Instance.PlantCommanderDie || !LevelRecorder.Instance.startGame)
            return;

        NaturalSunSpawn();
        UpdateCooldown();
        PlacePlant();
    }

    private void NaturalSunSpawn()
    {
        if (!naturalSun) return;
        if (nextSunDuration > 0)
        {
            nextSunDuration -= Time.deltaTime;
            return;
        }
        numberOfSunshineProduced++;
        sun += 25;
        CalculateNextSunDuration();
    }

    private void CalculateNextSunDuration()
    {
        int a = Mathf.Clamp(10 * numberOfSunshineProduced + 425, 0, 950);
        int b = UnityEngine.Random.Range(0, 274);
        nextSunDuration = (a + b) / 100f;
    }

    private void UpdateCooldown()
    {
        for (int i = 0; i < currentCooldown.Count; i++)
        {
            if (currentCooldown[i] > 0)
                currentCooldown[i] -= Time.deltaTime;
        }


        if (nextRemoveTimeRemain > 0)
        {
            nextRemoveTimeRemain -= Time.deltaTime;
        }
    }

    private bool IsOnCooldown(int seedIndex)
        => currentCooldown[seedIndex] > 0f;

    private bool CanAfford(int seedIndex)
        => sun >= plantSeed[seedIndex].cost;

    private bool IsCardUsable(int seedIndex)
        => !IsOnCooldown(seedIndex) && CanAfford(seedIndex);

    private void PlacePlant()
    {
        if (nextPlaceTimeRemain > 0)
        {
            nextPlaceTimeRemain -= Time.deltaTime;
            return;
        }

        // 获取僵尸最靠近家的一行
        (int row, int cellX) = LevelRecorder.Instance.CheckCloseThreat();
        // 计算该行的地图索引
        int mapIndex = Util.GetRowInMapIndex(row, levelConfig.gridConfig);
        if (row != -1)
        {
            // 获取灰烬种子
            int charredIndex = FindCharredSeed();
            // 如果存在灰烬种子
            if (charredIndex != -1)
            {
                BasePlant prefabPlant = plantSeed[charredIndex].prefab.GetComponent<BasePlant>();
                // 获取僵尸的网格坐标
                Vector3Int center = new(cellX, row, 0);
                // 获取可种植灰烬的坐标
                bool findCellToPlaceCharred = TryFindCellAroundCenter(prefabPlant, center, out Vector3Int target);
                if (findCellToPlaceCharred)
                {
                    // 种植灰烬植物
                    if (ExecutePlacePlant(mapIndex, charredIndex, target))
                        return;
                }
            }
        }

        // 先选卡（选卡失败就不重置计时器，下帧继续尝试，避免空转 5 秒）
        PickWeightedCellRow(out _, out int targetRow);
        int seedIndex = ChooseSeedIndex(targetRow);
        if (seedIndex < 0)
        {
            // 所有卡都不可用 → 不重置计时，稍后再试
            return;
        }

        Vector3Int cell = FindPlaceableCell(seedIndex, targetRow);
        if (cell.x < 0)
        {
            if (nextRemoveTimeRemain <= 0)
                RemoveUselessPlant();
            Debug.Log("无位置可种植，跳过此次种植");
            return;
        }
        mapIndex = Util.GetRowInMapIndex(cell.y, levelConfig.gridConfig);
        if (!ExecutePlacePlant(mapIndex, seedIndex, cell))
        {
            // 多半是阳光不够，一秒后再看一次
            nextPlaceTimeRemain = 1f;
            return;
        }

        if (!plantSeed[seedIndex].prefab.TryGetComponent(out BaseGroundPlant _))
            // 重置行动间隔
            nextPlaceTimeRemain = placeDuration;
    }

    /// <summary>
    /// 在 center 周围 3×3 区域内找到可种植的格子并查找范围内最大僵尸数的格子
    /// 优先顺序：中心 → 上下左右 → 四个角。
    /// </summary>
    private bool TryFindCellAroundCenter(BasePlant prefabPlant, Vector3Int center, out Vector3Int result)
    {
        // 优先顺序：中心、上下、左右、四角
        int[] dx = { 0, 0, 0, -1, 1, -1, 1, -1, 1 };
        int[] dy = { 0, 1, -1, 0, 0, 1, 1, -1, -1 };

        List<Vector3Int> placeablePositionList = new();

        for (int i = 0; i < 9; i++)
        {
            Vector3Int cell = new(center.x + dx[i], center.y + dy[i], 0);

            if (!GridManager.Instance.CheckLegalGrid(cell)) continue;
            if (!GridManager.Instance.PlantPlaceable(prefabPlant, cell, true)) continue;

            placeablePositionList.Add(cell);
        }

        result = new Vector3Int(-1, -1, 0);
        if (placeablePositionList.Count == 0)
        {
            return false;
        }

        CharredPlant charredPlant = (CharredPlant)prefabPlant;
        int maxZombieCount = 0;
        foreach (var position in placeablePositionList)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(GridManager.GetCellCenterWorld(position), charredPlant.ExplodeRange, charredPlant.enemyLayer);
            int enemiesCount = enemies.Length;
            if (maxZombieCount < enemiesCount)
            {
                maxZombieCount = enemiesCount;
                result = position;
            }
        }


        if (result.x < 0)
            return false;
        else
            return true;
    }

    private int FindCharredSeed()
    {
        for (int i = 0; i < plantSeed.Count; i++)
        {
            if (Util.TryGetSeedObjectType(plantSeed[i], out PlantType result))
                if (PlantRules.cherryPlant.Contains(result) && IsCardUsable(i))
                    return i;
        }
        return -1;
    }

    private int FindSeed(Type seedType)
    {
        for (int i = 0; i < plantSeed.Count; i++)
        {
            if (plantSeed[i].prefab.GetComponent<BaseCharacter>().GetType() == seedType)
                return i;
        }
        return -1;
    }

    /// <summary>
    /// 选卡：阳光不足优先向日葵；否则从可用的攻击卡里随机
    /// </summary>
    private int ChooseSeedIndex(int targetRow)
    {
        List<int> candidates = new();
        for (int i = 0; i < plantSeed.Count; i++)
        {
            if (i == producePlantIndex)
                continue;

            if (Util.TryGetSeedObjectType(plantSeed[i], out PlantType result)
                && PlantRules.cherryPlant.Contains(result))
                continue;

            if (!IsDefenceSeed(i))
                continue;

            if (!CanPlantInRow(i, targetRow))
                continue;

            if (IsCardUsable(i))
                candidates.Add(i);
        }

        if (sun < lowSunThreshold)
        {
            int produceCost = producePlantIndex != -1 ? plantSeed[producePlantIndex].cost : 0;
            bool canProduce = producePlantIndex != -1 && IsCardUsable(producePlantIndex);

            int cheapDefence = -1;
            int cheapCost = int.MaxValue;
            foreach (int index in candidates)
            {
                int cost = plantSeed[index].cost;
                if (cost > cheapDefenceCost || cost >= cheapCost)
                    continue;

                cheapDefence = index;
                cheapCost = cost;
            }

            // 已经有产阳光植物在干活，花掉一张低费防御也不会绝收
            bool producerRunning = producePlantCount > 0;

            if (canProduce)
            {
                bool canAffordBoth = sun - produceCost >= cheapCost;
                if (cheapDefence >= 0 && (canAffordBoth || producerRunning)
                    && UnityEngine.Random.value < lowSunDefenceChance)
                    return cheapDefence;

                return producePlantIndex;
            }

            if (cheapDefence >= 0 && (producerRunning || sun - cheapCost >= produceCost))
                return cheapDefence;

            return -1;
        }
        // 阳光充足：先把产阳光植物补到目标数量，别让经济掉链子
        if (producePlantIndex != -1
            && producePlantCount < existProducePlantAtLease
            && IsCardUsable(producePlantIndex))
            return producePlantIndex;

        if (candidates.Count == 0)
            return -1;

        return candidates[UnityEngine.Random.Range(0, candidates.Count)];
    }

    /// <summary>
    /// 找一个可种植的格子。
    /// </summary>
    private Vector3Int FindPlaceableCell(int seedIndex, int targetRow)
    {
        BasePlant prefabPlant = plantSeed[seedIndex].prefab.GetComponent<BasePlant>();
        bool isProducePlant = (seedIndex == producePlantIndex);

        int randomMap = UnityEngine.Random.Range(0, levelConfig.gridConfig.grids.Count);

        if (isProducePlant)
        {
            if (Util.TryGetSeedObjectType(plantSeed[seedIndex], out PlantType result))
            {
                return FindRandomCell(randomMap, prefabPlant,
                    commanderData.GetMinCol(result),
                    commanderData.GetMaxCol(result));
            }
        }
        else if (targetRow >= 0 && Util.TryGetSeedObjectType(plantSeed[seedIndex], out PlantType result))
        {
            Vector3Int cell = FindCellInRow(prefabPlant, targetRow,
                commanderData.GetMinCol(result),
                commanderData.GetMaxCol(result));

            if (cell.x >= 0)
                return cell;
        }

        int maxCol = levelConfig.gridConfig.grids[randomMap].bottomRightCorner.y;
        int minCol = levelConfig.gridConfig.grids[randomMap].topLeftCorner.y;
        return FindRandomCell(randomMap, prefabPlant, minCol, maxCol);
    }

    /// <summary>
    /// 根据权重选择种植行
    /// </summary>
    /// <returns></returns>
    private bool PickWeightedCellRow(out int mapIndex, out int row)
    {
        mapIndex = -1;
        row = -1;

        float total = 0f;
        List<(int map, int row, float weight)> candidates = new();

        for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
        {
            GridConfig.Grid grid = levelConfig.gridConfig.grids[i];
            int rowBase = grid.topLeftCorner.x;
            int rows = grid.bottomRightCorner.x - rowBase + 1;

            for (int y = 0; y < rows; y++)
            {
                int globalRow = rowBase + y;
                float weight = LevelRecorder.Instance.CalculateThreat(globalRow);

                candidates.Add((i, globalRow, weight));
                total += weight;
            }
        }

        if (candidates.Count == 0 || total <= 0f)
            return false;

        float roll = UnityEngine.Random.Range(0f, total);
        float cumulative = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            cumulative += candidates[i].weight;

            if (roll <= cumulative)
            {
                mapIndex = candidates[i].map;
                row = candidates[i].row;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 在指定行的列范围内随机找可种植格
    /// </summary>
    private Vector3Int FindCellInRow(BasePlant prefabPlant, int row, int minCol, int maxCol)
    {
        List<int> validCols = new();

        int lilypadId = FindSeed(typeof(LilyPad));
        BasePlant lilyPad = lilypadId >= 0 ? plantSeed[lilypadId].prefab.GetComponent<BasePlant>() : null;
        int potId = FindSeed(typeof(Pot));
        BasePlant pot = potId >= 0 ? plantSeed[potId].prefab.GetComponent<BasePlant>() : null;

        for (int x = minCol; x < maxCol; x++)
        {
            Vector3Int cell = new(x, row, 0);

            if (GridManager.Instance.PlantPlaceable(prefabPlant, cell, true))
            {
                validCols.Add(x);
                continue;
            }

            var cellType = GridManager.Instance.CheckGrid(cell);
            switch (cellType)
            {
                case MapCellType.Pool:
                    if (lilyPad == null)
                        continue;

                    if (GridManager.Instance.PlantPlaceable(lilyPad, cell, true))
                        validCols.Add(x);
                    break;
                case MapCellType.Roof:
                    if (pot == null)
                        continue;

                    if (GridManager.Instance.PlantPlaceable(pot, cell, true))
                        validCols.Add(x);
                    break;
            }
        }

        if (validCols.Count == 0)
            return new Vector3Int(-1, -1, 0);

        int col;

        if (DifficultManager.currentDifficult == 5)
            col = validCols[0];
        else
            col = validCols[UnityEngine.Random.Range(0, validCols.Count)];

        return new Vector3Int(col, row, 0);
    }

    /// <summary>
    /// 范围内随机找可种植格
    /// </summary>
    private Vector3Int FindRandomCell(int mapIndex, BasePlant prefabPlant, int minCol, int maxCol)
    {
        const int maxTry = 40;
        int tryCount = 0;

        GridConfig.Grid grid = levelConfig.gridConfig.grids[mapIndex];
        int rowBase = grid.topLeftCorner.x;
        int rowCount = grid.bottomRightCorner.x - rowBase + 1;

        while (tryCount++ < maxTry)
        {
            int col = UnityEngine.Random.Range(minCol, maxCol);
            int row = rowBase + UnityEngine.Random.Range(0, rowCount);
            Vector3Int cell = new(col, row, 0);

            if (GridManager.Instance.PlantPlaceable(prefabPlant, cell, true))
                return cell;
        }

        return new Vector3Int(-1, -1, 0);
    }

    private bool ExecutePlacePlant(int mapIndex, int seedIndex, Vector3Int cellPosition)
    {
        if (IsOnCooldown(seedIndex))
            return false;

        MapCellType cellType = GridManager.Instance.CheckGrid(cellPosition);

        if (cellType == MapCellType.None)
            return false;

        int groundId = -1;

        if (cellType == MapCellType.Pool)
            groundId = FindSeed(typeof(LilyPad));
        else if (cellType == MapCellType.Roof)
            groundId = FindSeed(typeof(Pot));

        bool needGround = groundId >= 0 && GridManager.Instance.GetGroundPlant(cellPosition) == null;

        if (needGround)
        {
            if (IsOnCooldown(groundId))
                return false;

            if (sun - plantSeed[groundId].cost - plantSeed[seedIndex].cost < 0)
                return false;

            PlacePlant(mapIndex, groundId, cellPosition);
        }

        if (sun - plantSeed[seedIndex].cost < 0)
            return false;

        if (!GridManager.Instance.PlantPlaceable(plantSeed[seedIndex].prefab.GetComponent<BasePlant>(), cellPosition, true))
            return false;

        PlacePlant(mapIndex, seedIndex, cellPosition);
        return true;
    }

    private void PlacePlant(int mapIndex, int seedIndex, Vector3Int cellPosition)
    {
        Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
        GameObject characterObj = ObjectPool.Instance.GetFromPool(plantSeed[seedIndex].prefab.name);

        BasePlant basePlant = characterObj.GetComponent<BasePlant>();

        basePlant.Row = cellPosition.y;
        basePlant.UpdateSortingLayer();
        SetPlantFinalPosition(mapIndex, basePlant, cellCenterWorldPos, cellPosition);

        basePlant.CellPosition = cellPosition;
        basePlant.OriginRank = 1;

        plantList.Add(characterObj.GetInstanceID(), characterObj);
        SetPlantRemainText();

        HandlePlaceSpecialEffect(basePlant, cellPosition);
        GridManager.Instance.UpdateGridAfterPlacePlant(basePlant, cellPosition, false);

        if (!PlantRules.groundPlant.Contains(basePlant.plantType))
        {
            AttachToBaseGroundPlant(basePlant, cellPosition);
        }

        if (Util.TryGetSeedObjectType(plantSeed[seedIndex], out PlantType result))
        {
            if (PlantRules.frontAttackablePlant.Contains(result)
            || PlantRules.rearAttackablePlant.Contains(result))
            {
                LevelRecorder.Instance.AddAttackPlant(basePlant.Row);
                stableAttackPlants++;
            }
        }

        if (!PlantRules.noContributeNeeded.Contains(basePlant.plantType))
        {
            PlantContribution contribution;
            if (!plantContributionDict.ContainsKey(cellPosition))
            {
                contribution = new PlantContribution(basePlant.plantType, 0, Time.time);
                plantContributionDict.Add(cellPosition, contribution);
            }
            else
            {
                contribution = new PlantContribution(basePlant.plantType, 0, Time.time);
                plantContributionDict[cellPosition] = contribution;
            }

            if (PlantRules.producePlant.Contains(result))
                producePlantCount++;
        }
        sun -= plantSeed[seedIndex].cost;
        currentCooldown[seedIndex] = cooldown[seedIndex];
    }

    private void SetPlantFinalPosition(int mapIndex, BasePlant basePlant, Vector3 cellCenterWorldPos, Vector3Int cellPosition)
    {
        Vector3 placePos = cellCenterWorldPos + basePlant.spawnOffset;
        placePos = CalculateTargetPositionOffset(mapIndex, basePlant, placePos, cellPosition);
        basePlant.transform.position = placePos;
    }

    private Vector3 CalculateTargetPositionOffset(int mapIndex, BasePlant basePlant, Vector3 position, Vector3Int cellPosition)
    {
        if (!PlantRules.groundPlant.Contains(basePlant.plantType))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
            if (baseGroundPlant != null)
            {
                if (baseGroundPlant is LilyPad) position += new Vector3(0, Util.onLilyPadOffset);
                else if (baseGroundPlant is Pot) position += new Vector3(0, Util.onPotOffset);
            }
            if (levelConfig.gridConfig.grids[mapIndex].poolRows != null)
                position += new Vector3(0, 0.1f);
        }
        return position;
    }

    private void HandlePlaceSpecialEffect(BasePlant plant, Vector3Int cellPosition)
    {
        if (GridManager.Instance.CheckGrid(cellPosition) != MapCellType.Pool)
            HandleLandPlacement(plant);
        else
            HandleWaterPlacement(plant, cellPosition);
    }

    private void HandleLandPlacement(BasePlant plant)
    {
        GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
        Vector3 ground = plant.transform.position;
        ground.y -= 0.3f;
        dirt.transform.position = ground;
        AudioManager.Instance.sfxPool.PlaySFX("plant1");
    }

    private void HandleWaterPlacement(BasePlant plant, Vector3Int cellPosition)
    {
        GameObject water = ObjectPool.Instance.GetFromPool("Water");
        Vector3 ground = plant.transform.position;
        ground.y -= 0.3f;
        water.transform.position = ground;
        AudioManager.Instance.sfxPool.PlaySFX("plant_water");

        GameObject floatObj = GridManager.Instance.GetFloatObj(cellPosition);
        plant.transform.SetParent(floatObj.transform);
    }

    private void AttachToBaseGroundPlant(BasePlant plant, Vector3Int cellPosition)
    {
        if (PlantRules.cannotAttachToBaseGroundPlant.Contains(plant.plantType))
            return;
        BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
        if (baseGroundPlant != null)
        {
            baseGroundPlant.Plant = plant;
            plant.baseGroundPlant = baseGroundPlant;
        }
    }

    public void PlantDead(Vector3Int cellPosition)
    {
        if (!plantContributionDict.TryGetValue(cellPosition, out var contribution))
            return;

        if (PlantRules.producePlant.Contains(contribution.plantType))
            producePlantCount--;

        plantContributionDict.Remove(cellPosition);
        stableAttackPlants--;
    }

    /// <summary>
    /// 植物获取贡献
    /// </summary>
    /// <param name="cellPosition"></param>
    /// <param name="contribution"></param>
    public void PlantGetContribution(Vector3Int cellPosition, float contribution)
    {
        if (plantContributionDict.ContainsKey(cellPosition))
            plantContributionDict[cellPosition].contributePoint += contribution;
    }

    private void RemoveUselessPlant()
    {
        if (plantContributionDict.Count == 0) return;

        float minContribute = Mathf.Infinity;
        Vector3Int removePosition = Vector3Int.zero;
        bool found = false;

        // 阳光过剩
        bool sunOverflow = sun > removeProduceSunThreshold;
        // 产能过剩
        bool produceOverflow = producePlantCount > existProducePlantAtLease;
        // 稳定输出过剩
        bool attackerOverflow = stableAttackPlants > overflowAttackPlant;

        // 判断当前处于哪个规则
        // R1：阳光多 + 向日葵多 → 铲向日葵
        // R2：向日葵少 + 攻击多 → 铲高保留级攻击型
        // R3：其它 → 铲非高保留级
        bool ruleR1 = sunOverflow && produceOverflow;
        bool ruleR2 = !produceOverflow && attackerOverflow;

        foreach (var item in plantContributionDict)
        {
            // 新手保护
            if (Time.time - item.Value.placeTime < minAliveTime)
                continue;

            bool isProduce = PlantRules.producePlant.Contains(item.Value.plantType);
            bool isTopKeep = PlantRules.topPriorityKeepPlant.Contains(item.Value.plantType);

            bool canRemove;

            if (ruleR1)
            {
                // R1：只铲向日葵
                canRemove = isProduce;
            }
            else if (ruleR2)
            {
                // R2：只铲高保留级攻击型
                canRemove = isTopKeep;
            }
            else
            {
                // R3：铲非高保留级
                canRemove = !isTopKeep;
            }

            if (!canRemove) continue;

            if (item.Value.contributePoint < minContribute)
            {
                minContribute = item.Value.contributePoint;
                removePosition = item.Key;
                found = true;
            }
        }

        // 无论是否找到，都重置冷却，避免每帧重试
        nextRemoveTimeRemain = commanderData.updateUselessPlantDuration;

        if (found)
            Util.ShovelRemovePlant(removePosition);
    }

    public void ResetAllCooldown()
    {
        nextPlaceTimeRemain = 0;
        for (int i = 0; i < currentCooldown.Count; i++)
        {
            currentCooldown[i] = 0;
        }
    }

    public void EnterHouseDefence() => sun += commanderData.enterHouseDefentSun;

    /// <summary>
    /// 更新剩余植物提示
    /// </summary>
    public void SetPlantRemainText()
    {
        plantCountText.text = "剩余植物数：" + plantList.Count;
    }

    /// <summary>
    /// 是不是攻击 / 防御型植物
    /// </summary>
    private bool IsDefenceSeed(int seedIndex)
    {
        if (!Util.TryGetSeedObjectType(plantSeed[seedIndex], out PlantType type))
            return false;

        return PlantRules.frontAttackablePlant.Contains(type)
            || PlantRules.rearAttackablePlant.Contains(type)
            || PlantRules.defencePlant.Contains(type);
    }

    /// <summary>
    /// 该行是不是水路（泳池行）
    /// </summary>
    private bool IsPoolRow(int row)
    {
        if (row < 0) return false;

        int mapIndex = Util.GetRowInMapIndex(row, levelConfig.gridConfig);
        GridConfig.Grid grid = levelConfig.gridConfig.grids[mapIndex];
        return grid.poolRows != null && grid.poolRows.Contains(row);
    }

    /// <summary>
    /// 这张卡能不能种在这一行（水路要水生植物或睡莲垫）
    /// </summary>
    private bool CanPlantInRow(int seedIndex, int row)
    {
        if (row < 0)
            return true;

        if (!Util.TryGetSeedObjectType(plantSeed[seedIndex], out PlantType type))
            return true;

        bool aquatic = PlantRules.aquaticPlant.Contains(type);

        if (IsPoolRow(row))
            return aquatic || FindSeed(typeof(LilyPad)) >= 0;

        return !aquatic;
    }
}
