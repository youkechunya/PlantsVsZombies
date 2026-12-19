using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ZombieCommander : MonoBehaviour
{
    public int brain;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;
            zombieSeed = levelConfig.zombieSeeds;

            cooldown.Clear();
            currentCooldown.Clear();
            int maxConsume = 0;
            for (int i = 0; i < zombieSeed.Count; i++)
            {
                cooldown.Add(zombieSeed[i].cooldown);
                currentCooldown.Add(0);
                if (Util.TryGetSeedScriptType(zombieSeed[i], out BaseConstruction c) && ZombieRules.produceConstruction.Contains(c.constructionType))
                {
                    produceSeedIndex = i;
                }
                if (zombieSeed[i].cost > maxConsume)
                    maxConsume = zombieSeed[i].cost;
            }

            commanderData = DifficultManager.Instance.GetZombieCommanderData();
            brain = commanderData.originBrain;
            placeDuration = commanderData.actionDuration;
            lowBrainThreshold = maxConsume;
        }
    }

    private ZombieCommanderData commanderData;

    /// <summary>
    /// 可放置的僵尸卡片
    /// </summary>
    private List<SeedData> zombieSeed;
    /// <summary>
    /// 可放置僵尸的冷却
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

    /// <summary>
    /// 生产型卡片在 seed 列表中的索引
    /// </summary>
    private int produceSeedIndex = -1;

    /// <summary>
    /// 产能低于这个值就优先补生产者墓碑
    /// </summary>
    private int lowBrainThreshold = 100;

    private int produceConstructionCount = 0;

    private void Update()
    {
        if (LevelManager.Instance.PlantCommanderDie || !LevelRecorder.Instance.startGame)
            return;

        UpdateCooldown();
        Place();
    }

    private void UpdateCooldown()
    {
        for (int i = 0; i < currentCooldown.Count; i++)
        {
            if (currentCooldown[i] > 0)
                currentCooldown[i] -= Time.deltaTime;
        }
    }

    private bool IsOnCooldown(int seedIndex)
        => currentCooldown[seedIndex] > 0f;

    private bool CanAfford(int seedIndex)
        => brain >= zombieSeed[seedIndex].cost;

    private bool IsCardUsable(int seedIndex)
        => !IsOnCooldown(seedIndex) && CanAfford(seedIndex);


    private void Place()
    {
        if (nextPlaceTimeRemain > 0)
        {
            nextPlaceTimeRemain -= Time.deltaTime;
            return;
        }
        int seedIndex = ChooseSeedIndex();
        if (seedIndex < 0)
            return;

        if (!Util.TryGetSeedScriptType(zombieSeed[seedIndex], out BaseCharacter character))
            return;

        if (character is BaseConstruction construction)
        {
            List<Vector3Int> placeable = new();

            for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
            {
                GridConfig.Grid grid = levelConfig.gridConfig.grids[i];

                for (int j = grid.topLeftCorner.x; j <= grid.bottomRightCorner.x; j++)
                {
                    for (int k = grid.topLeftCorner.y; k <= grid.bottomRightCorner.y; k++)
                    {
                        Vector3Int cellPosition = new(k, j);

                        if (Util.GetRowInMapIndex(cellPosition.y, levelConfig.gridConfig) != i)
                            continue;

                        if (GridManager.Instance.ConstructionPlaceable(construction, cellPosition)
                            && IsCellAllowed(cellPosition))
                        {
                            placeable.Add(cellPosition);
                        }
                    }
                }
            }

            if (placeable.Count == 0)
                return;

            Vector3Int cell = placeable[Random.Range(0, placeable.Count)];
            PlaceConstruction(seedIndex, cell);
        }
        else if (character is BaseZombie zombie)
        {
            if (!ZombieRules.unspawnableInTombstone.Contains(zombie.zombieType))
            {
                AggressiveTombstone[] spawnerTombstones = FindObjectsOfType<AggressiveTombstone>();
                List<AggressiveTombstone> empty = new();

                for (int i = 0; i < spawnerTombstones.Length; i++)
                {
                    if (!spawnerTombstones[i].HasNextZombie())
                        empty.Add(spawnerTombstones[i]);
                }

                if (empty.Count > 0)
                {
                    empty[Random.Range(0, empty.Count)].NextZombie(zombie.zombieType);

                    brain -= zombieSeed[seedIndex].cost;
                    currentCooldown[seedIndex] = cooldown[seedIndex];
                    nextPlaceTimeRemain = placeDuration;
                    return;
                }
            }

            List<int> spawnableRow = new();

            if (ZombieRules.spawnOnPoolOnly.Contains(zombie.zombieType))
            {
                for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
                {
                    List<int> poolRows = levelConfig.gridConfig.grids[i].poolRows;

                    if (poolRows == null)
                        continue;

                    for (int j = 0; j < poolRows.Count; j++)
                        spawnableRow.Add(poolRows[j]);
                }
            }
            else
            {
                bool swimmable = ZombieRules.swimmableZombie.Contains(zombie.zombieType);

                for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
                {
                    GridConfig.Grid grid = levelConfig.gridConfig.grids[i];

                    for (int row = grid.topLeftCorner.x; row <= grid.bottomRightCorner.x; row++)
                    {
                        bool isPool = grid.poolRows != null && grid.poolRows.Contains(row);

                        if (isPool && !swimmable)
                            continue;

                        spawnableRow.Add(row);
                    }
                }
            }

            if (spawnableRow.Count == 0)
                return;

            int spawnRow = spawnableRow[Random.Range(0, spawnableRow.Count)];
            ZombieSpawner.Instance.PlayerAddZombie(zombie.zombieType, spawnRow);
        }
        else
        {
            return;
        }
        brain -= zombieSeed[seedIndex].cost;
        currentCooldown[seedIndex] = cooldown[seedIndex];
        nextPlaceTimeRemain = placeDuration;
    }

    private int ChooseSeedIndex()
    {
        if (brain < lowBrainThreshold && produceSeedIndex != -1 && IsCardUsable(produceSeedIndex) && produceConstructionCount < commanderData.atLeaseProduce)
            return produceSeedIndex;

        // 随机挑一张可用卡
        List<int> candidates = new();
        for (int i = 0; i < zombieSeed.Count; i++)
        {
            if (i == produceSeedIndex)
                continue;
            if (IsCardUsable(i))
                candidates.Add(i);
        }

        if (candidates.Count == 0) return -1;
        return candidates[Random.Range(0, candidates.Count)];
    }

    private void PlaceConstruction(int seedIndex, Vector3Int cellPosition)
    {
        Util.BreakCellAllPlant(cellPosition);
        Vector3 cellCenter = GridManager.GetCellCenterWorld(cellPosition);

        GameObject characterObj = ObjectPool.Instance.GetFromPool(zombieSeed[seedIndex].prefab.name);
        BaseConstruction baseConstruction = characterObj.GetComponent<BaseConstruction>();

        baseConstruction.Row = cellPosition.y;
        baseConstruction.UpdateSortingLayer();
        baseConstruction.CellPosition = cellPosition;
        SetConstructionFinalPosition(baseConstruction, cellCenter);

        HandlePlaceSpecialEffect(baseConstruction, cellPosition);
        GridManager.Instance.UpdateGridAfterPlaceConstruction(baseConstruction, cellPosition);

        if (seedIndex == produceSeedIndex)
            produceConstructionCount++;
    }

    private void SetConstructionFinalPosition(BaseConstruction baseConstruction, Vector3 cellCenterWorldPos)
    {
        // 使用精确的浮点数中心位置
        Vector3 placePos = cellCenterWorldPos + baseConstruction.spawnOffset;
        baseConstruction.transform.position = placePos;
    }

    private void HandlePlaceSpecialEffect(BaseConstruction construction, Vector3Int cellPosition)
    {
        if (GridManager.Instance.CheckGrid(cellPosition) != MapCellType.Pool)
            HandleLandPlacement(construction);
    }

    /// <summary>
    /// 处理陆地种植
    /// </summary>
    private void HandleLandPlacement(BaseCharacter construction)
    {
        // 获取种植土特效
        GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
        Vector3 ground = construction.transform.position;
        ground.y -= 0.3f;
        dirt.transform.position = ground;

        // 播放种植声音
        AudioManager.Instance.sfxPool.PlaySFX("plant1");
    }

    /// <summary>
    /// 墓碑只能长在已有墓碑的上下左右，且不能往右长；最右一列永远能种
    /// </summary>
    private bool IsCellAllowed(Vector3Int cell)
    {
        int mapIndex = Util.GetRowInMapIndex(cell.y, levelConfig.gridConfig);
        if (mapIndex < 0)
            return false;

        GridConfig.Grid grid = levelConfig.gridConfig.grids[mapIndex];

        // 起始列
        if (cell.x == grid.bottomRightCorner.y)
            return true;

        // 上下左右相邻有建筑就能种
        if (HasTombstone(new Vector3Int(cell.x + 1, cell.y))) return true;
        if (HasTombstone(new Vector3Int(cell.x - 1, cell.y))) return true;
        if (HasTombstone(new Vector3Int(cell.x, cell.y - 1))) return true;
        if (HasTombstone(new Vector3Int(cell.x, cell.y + 1))) return true;

        return false;
    }

    private bool HasTombstone(Vector3Int cell)
    {
        if (!GridManager.Instance.CheckLegalGrid(cell))
            return false;

        BaseConstruction construction = GridManager.Instance.GetConstruction(cell);
        return construction is RegularTombstone;
    }
}
