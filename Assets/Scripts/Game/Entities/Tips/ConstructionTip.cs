using System;
using UnityEngine;
using UnityEngine.UIElements;

public class ConstructionTip : BaseTip
{
    /// <summary>
    /// 种子脚本
    /// </summary>
    private Seed seed;

    private LevelConfig levelConfig;

    private BaseConstruction baseConstruction;

    protected override void Awake()
    {
        character = Resources.Load<GameObject>($"Prefabs/Construction/{name.Replace("Tip(Clone)", "").Trim()}");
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
        baseConstruction = (BaseConstruction)DamageableObject;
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

    protected override bool TipShowableCondition()
    {
        return TipCondition();
    }

    protected override bool PlaceCondition()
    {
        return TipCondition();
    }

    protected bool TipCondition()
    {
        bool isInExtendableCol;
        // 僵尸方从右往左算
        if (GameState.PlayerFaction == GameFaction.Zombie)
        {
            isInExtendableCol = cellPosition.x >= levelConfig.gridConfig.grids[LevelRecorder.Instance.CurrentMap].Cols - levelConfig.maxConstructionExtendCols;
        }
        else
        {
            isInExtendableCol = cellPosition.x <= levelConfig.maxConstructionExtendCols;
        }

        return IsCellAllowed(cellPosition) && isInExtendableCol
        && GridManager.Instance.ConstructionPlaceable(baseConstruction, cellPosition);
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

    protected override void ExecutePlaceTip()
    {
        // 更新种植参数
        place = true;
        LevelManager.Instance.selectedSeed = false;

        if (levelConfig.enableColumnLikeYouSeeEm)
        {
            for (int i = 0; i < tips.Count; i++)
            {
                Vector3Int cellPosition = new(this.cellPosition.x, rowBase + i);

                if (!IsCellAllowed(cellPosition))
                    continue;
                if (!GridManager.Instance.ConstructionPlaceable(baseConstruction, cellPosition))
                    continue;

                PlaceConstruction(cellPosition);
            }
        }
        else
            PlaceConstruction(cellPosition);

        SeedFinishSelected();

        base.ExecutePlaceTip();
    }

    private void PlaceConstruction(Vector3Int cellPosition)
    {
        if (ConstructionRules.breakPlantConstructions.Contains(this.baseConstruction.constructionType))
            Util.BreakCellAllPlant(cellPosition);

        // 获取网格在世界坐标的中心位置
        Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
        GameObject characterObj = ObjectPool.Instance.GetFromPool(character.name);

        BaseConstruction baseConstruction = characterObj.GetComponent<BaseConstruction>();

        baseConstruction.Row = cellPosition.y;
        baseConstruction.UpdateSortingLayer();
        SetConstructionFinalPosition(characterObj, cellCenterWorldPos);

        baseConstruction.CellPosition = cellPosition;

        HandlePlaceSpecialEffect(baseConstruction);
        GridManager.Instance.UpdateGridAfterPlaceConstruction(baseConstruction, cellPosition);
    }

    /// <summary>
    /// 设置植物的最终位置
    /// </summary>
    private void SetConstructionFinalPosition(GameObject character, Vector3 cellCenterWorldPos)
    {
        // 使用精确的浮点数中心位置
        Vector3 placePos = cellCenterWorldPos;

        placePos = CalculateTargetPositionOffset(placePos) + character.GetComponent<BaseCharacter>().spawnOffset;

        if (placePos == targetPosition)
            character.transform.position = targetPosition;
        else
            character.transform.position = placePos;
    }

    /// <summary>
    /// 处理种植特效
    /// </summary>
    private void HandlePlaceSpecialEffect(BaseCharacter construction)
    {
        if (!(GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool))
        {
            HandleLandPlacement(construction);
            return;
        }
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

    private void SeedFinishSelected()
    {
        if (seed != null)
        {
            seed.FinishSelected();
            seed = null;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.selectedSeed = false;
        }
        else
        {
            Debug.LogWarning("LevelManager.Instance 为 null，无法设置 selectedSeed");
            var levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.selectedSeed = false;
            }
        }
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
        if (LevelManager.Instance.levelConfig.enableColumnLikeYouSeeEm)
        {
            if (tips.Count == 0)
                return;

            int col = cellPosition.x;
            for (int i = 0; i < tips.Count; i++)
            {
                Vector3Int cellPosition = new(col, rowBase + i);
                if (!GridManager.Instance.ConstructionPlaceable(baseConstruction, cellPosition))
                {
                    tips[i].SetActive(false);
                    continue;
                }
                // 使用精确的浮点数中心位置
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
            base.UpdateTipPosition();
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
        if (GameState.PlayerFaction == GameFaction.Zombie)
        {
            if (cell.x == grid.bottomRightCorner.y)
                return true;
        }
        else
        {
            if (cell.x == grid.topLeftCorner.y)
                return true;
        }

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
