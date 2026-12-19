using System;
using UnityEngine;

public class ZombieTip : BaseTip
{
    private BaseZombie baseZombie;
    private ZombieType zombieType;

    private LevelConfig levelConfig;

    private bool onTombstoneSpawn;

    protected override void Awake()
    {
        character = Resources.Load<GameObject>($"Prefabs/Zombie/{name.Replace("Tip(Clone)", "").Trim()}");
        base.Awake();
    }

    public void InitializedConfig(Seed seed, int cost)
    {
        this.seed = seed;
        this.cost = cost;
    }

    public override void Initialized()
    {
        base.Initialized();
        baseZombie = (BaseZombie)DamageableObject;
        zombieType = baseZombie.zombieType;
        levelConfig = LevelManager.Instance.levelConfig;
        rowBase = levelConfig.gridConfig.grids[LevelRecorder.Instance.CurrentMap].topLeftCorner.x;
        if (levelConfig.enableColumnLikeYouSeeEm)
        {
            int bottom = levelConfig.gridConfig.grids[LevelRecorder.Instance.CurrentMap].bottomRightCorner.x;
            for (int i = rowBase; i <= bottom; i++)
            {
                InitializedTip();
            }
        }
        else
        {
            InitializedTip();
        }
    }

    protected override void ExecutePlaceTip()
    {
        // 更新种植参数
        place = true;
        LevelManager.Instance.selectedSeed = false;

        if (levelConfig.enableColumnLikeYouSeeEm)
        {
            for (int i = 0; i < tips.Count; i++)
            {
                PlaceZombie(i);
            }
        }
        else
        {
            PlaceZombie(cellPosition.y);
        }

        SeedFinishSelected();

        base.ExecutePlaceTip();
    }

    protected override bool TipShowableCondition()
    {
        return TipCondition();
    }

    protected override bool PlaceCondition()
    {
        return TipCondition();
    }

    private bool TipCondition()
    {
        bool result = true;
        onTombstoneSpawn = false;
        BaseConstruction construction = GridManager.Instance.GetConstruction(cellPosition);
        if (construction != null)
        {
            if (construction.TryGetComponent<AggressiveTombstone>(out var spawnTombstone))
            {
                onTombstoneSpawn = spawnTombstone != null;

                if (onTombstoneSpawn)
                    result = result && !spawnTombstone.HasNextZombie();

                if (ZombieRules.unspawnableInTombstone.Contains(zombieType))
                    result = false;
            }
        }
        if (GridManager.Instance.GetMapCellType(cellPosition) == MapCellType.Pool)
        {
            result = result && ZombieRules.swimmableZombie.Contains(zombieType);
        }
        else
        {
            result = result && !ZombieRules.spawnOnPoolOnly.Contains(zombieType);
        }
        return result && GridManager.Instance.CheckLegalGrid(cellPosition);
    }

    protected override void PlaceByPlayer()
    {
        if (place)
            return;

        if (seed != null)
        {
            if (seed is ConveyorbeltSeed || seed is DisposableSeed || seed is ParachSeed)
            {
                Destroy(seed.gameObject);
            }
            else
            {
                // 更新种子脚本中生成植物的参数
                seed.isSpawning = false;
                // 使种子开始冷却
                seed.StartCooldown();
            }
        }
        ExecutePlaceTip();
        // 更新阳光
        SunManager.Instance.Sun -= cost;
        base.PlaceByPlayer();
    }

    private void PlaceZombie(int row)
    {
        if (onTombstoneSpawn)
        {
            AggressiveTombstone spawnTombstone = (AggressiveTombstone)GridManager.Instance.GetConstruction(cellPosition);
            spawnTombstone.NextZombie(zombieType);
        }
        else
            ZombieSpawner.Instance.PlayerAddZombie(zombieType, row, cellPosition);
        if (ZombieRules.limitExistZombie.ContainsKey(baseZombie.zombieType))
            GameState.AddLimitExistZombie(baseZombie.zombieType);
        AudioManager.Instance.sfxPool.PlaySFX("plant1");
    }

    public override void Cancel()
    {
        if (!enabled)
            return;

        if (!gameObject.activeInHierarchy)
            return;

        try
        {
            SeedFinishSelected();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SeedFinishSelected 执行失败: {e.Message}");
        }

        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Cancel);

        base.Cancel();
    }

    protected override void UpdateTipPosition()
    {
        if (MobileMode)
            focusLines?.Show(cellPosition);

        if (tips.Count == 0)
            return;

        // 获取当前地图索引
        int mapIndex = LevelRecorder.Instance.CurrentMap;
        // 计算列数
        int lastCol = levelConfig.gridConfig.grids[mapIndex].bottomRightCorner.y;

        // 柱子模式
        if (LevelManager.Instance.levelConfig.enableColumnLikeYouSeeEm)
        {
            if (tips.Count == 0)
                return;

            for (int i = 0; i < tips.Count; i++)
            {
                Vector3Int cellPosition = new(lastCol, rowBase + i);
                if (zombieType == ZombieType.BungiZombie || onTombstoneSpawn)
                {
                    cellPosition = new(this.cellPosition.x, rowBase + i);
                }
                Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
                Vector3 targetPos = cellCenterWorldPos;
                if (DamageableObject is BaseCharacter character)
                    targetPos += character.spawnOffset;
                Vector3 targetPosition = targetPos;

                targetPosition = CalculateTargetPositionOffset(targetPosition);

                tips[i].transform.position = targetPosition;
                tips[i].SetActive(true);
            }
        }
        else
        {
            // 获取底线坐标
            Vector3Int cellPosition = new(lastCol, this.cellPosition.y);
            // 蹦极僵尸则直接获取当前坐标
            if (zombieType == ZombieType.BungiZombie || onTombstoneSpawn)
            {
                cellPosition = this.cellPosition;
            }
            Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
            Vector3 targetPos = cellCenterWorldPos;
            targetPosition = targetPos;

            targetPosition = CalculateTargetPositionOffset(targetPosition);

            tips[0].transform.position = targetPosition;
            tips[0].SetActive(true);
        }
    }
}
