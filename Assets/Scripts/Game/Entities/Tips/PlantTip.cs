using System;
using System.Collections.Generic;
using UnityEngine;

public class PlantTip : BaseTip
{
    /// <summary>
    /// 种子脚本
    /// </summary>
    private Seed seed;

    private int originRank;

    private PlantType plantType;
    private BasePlantType requireBaseType;

    private List<GameObject> currentBasePlants = new();

    private BasePlant basePlant;

    private LevelConfig levelConfig;

    protected override void Awake()
    {
        originRank = 1;
        character = Resources.Load<GameObject>($"Prefabs/Plant/{name.Replace("Tip(Clone)", "").Trim()}");
        base.Awake();
    }

    public void InitializedConfig(Seed seed, int originRank, int cost)
    {
        this.seed = seed;
        this.originRank = originRank;
        this.cost = cost;
    }

    public override void Initialized()
    {
        base.Initialized();
        basePlant = (BasePlant)DamageableObject;
        plantType = basePlant.plantType;
        requireBaseType = basePlant.requirePlantType;
        levelConfig = LevelManager.Instance.levelConfig;
        rowBase = levelConfig.gridConfig.grids[LevelRecorder.Instance.CurrentMap].topLeftCorner.x;
        if (!PlantRules.baseRequiredPlant.Contains(plantType))
        {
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
        else
        {
            currentBasePlants = GridManager.Instance.GetAllBasePlant(requireBaseType);
            UpdateBasePlantsLight(4);
        }
    }

    private void UpdateBasePlantsLight(float lightness)
    {
        foreach (GameObject baseCharacter in currentBasePlants)
        {
            if (baseCharacter == null)
                continue;

            if (baseCharacter.TryGetComponent(out BaseCharacter character))
                character.SetDefaultLight(lightness);
        }
    }

    protected override bool TipShowableCondition()
    {
        bool baseCondition = GridManager.Instance.PlantPlaceable(basePlant, cellPosition, true) && !PlantRules.baseRequiredPlant.Contains(plantType);
        if (PlantRules.repairablePlant.Contains(plantType))
            return baseCondition || GridManager.Instance.GetPlantInPosition(plantType, cellPosition) != null;
        return baseCondition;
    }

    protected override bool PlaceCondition()
    {
        bool baseCondition = GridManager.Instance.PlantPlaceable(basePlant, cellPosition, true);
        if (PlantRules.repairablePlant.Contains(plantType))
            return baseCondition || GridManager.Instance.GetPlantInPosition(plantType, cellPosition) != null;
        return baseCondition;
    }

    protected override Vector3 CalculateTargetPositionOffset(Vector3 position)
    {
        // 如果是普通植物
        if (!PlantRules.groundPlant.Contains(plantType))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
            if (baseGroundPlant != null)
            {
                if (baseGroundPlant is LilyPad)
                {
                    position += new Vector3(0, Util.onLilyPadOffset);
                }
                else if (baseGroundPlant is Pot)
                {
                    position += new Vector3(0, Util.onPotOffset);
                }
            }

            if (levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].hasPool)
                position += new Vector3(0, 0.1f);
        }
        return position;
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

        if (levelConfig.enableColumnLikeYouSeeEm && !PlantRules.baseRequiredPlant.Contains(plantType))
        {
            for (int i = 0; i < tips.Count; i++)
            {
                Vector3Int cellPosition = new(this.cellPosition.x, rowBase + i);
                if (!GridManager.Instance.PlantPlaceable(basePlant, cellPosition, true))
                    continue;
                PlacePlant(cellPosition);
            }
        }
        else
            PlacePlant(cellPosition);

        UpdateBasePlantsLight(1);

        SeedFinishSelected();

        base.ExecutePlaceTip();
    }

    private void PlacePlant(Vector3Int cellPosition)
    {
        BasePlant cellPlant = GridManager.Instance.GetPlantInPosition(plantType, cellPosition);
        if (PlantRules.repairablePlant.Contains(plantType) && cellPlant != null)
        {
            cellPlant.Health = (int)cellPlant.maxHealth.GetValue();
            HandlePlaceSpecialEffect(cellPlant);
        }
        else
        {
            // 获取网格在世界坐标的中心位置
            Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
            GameObject characterObj = ObjectPool.Instance.GetFromPool(character.name);

            BasePlant baseCharacter = characterObj.GetComponent<BasePlant>();

            baseCharacter.Row = cellPosition.y;
            baseCharacter.UpdateSortingLayer();
            SetPlantFinalPosition(characterObj, cellCenterWorldPos);

            // 将当前信息赋给 cellPosition 脚本
            baseCharacter.CellPosition = cellPosition;
            baseCharacter.OriginRank = originRank;
            if (baseCharacter.regularUnit && LevelManager.Instance.eliteReverseTeamEffect)
                baseCharacter.OriginRank = 3;
            HandlePlaceSpecialEffect(baseCharacter);
            GridManager.Instance.UpdateGridAfterPlacePlant(baseCharacter, cellPosition, false);
            // 处理睡莲关系
            if (!PlantRules.groundPlant.Contains(baseCharacter.plantType))
            {
                AttachToBaseGroundPlant(baseCharacter);
            }
        }
    }

    /// <summary>
    /// 设置植物的最终位置
    /// </summary>
    private void SetPlantFinalPosition(GameObject character, Vector3 cellCenterWorldPos)
    {
        // 使用精确的浮点数中心位置
        Vector3 placePos = cellCenterWorldPos + basePlant.spawnOffset;

        placePos = CalculateTargetPositionOffset(placePos);

        if (placePos == targetPosition)
            character.transform.position = targetPosition;
        else
            character.transform.position = placePos;
    }

    /// <summary>
    /// 处理种植特效
    /// </summary>
    private void HandlePlaceSpecialEffect(BasePlant plant)
    {
        if (!(GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool))
        {
            HandleLandPlacement(plant);
            return;
        }

        HandleWaterPlacement(plant);

    }

    /// <summary>
    /// 处理陆地种植
    /// </summary>
    private void HandleLandPlacement(BasePlant plant)
    {
        // 获取种植土特效
        GameObject dirt = ObjectPool.Instance.GetFromPool("Dirt");
        Vector3 ground = plant.transform.position;
        ground.y -= 0.3f;
        dirt.transform.position = ground;

        // 播放种植声音
        AudioManager.Instance.sfxPool.PlaySFX("plant1");
    }

    /// <summary>
    /// 处理水池种植
    /// </summary>
    private void HandleWaterPlacement(BasePlant plant)
    {
        // 水池特效
        GameObject water = ObjectPool.Instance.GetFromPool("Water");
        Vector3 ground = plant.transform.position;
        ground.y -= 0.3f;
        water.transform.position = ground;

        AudioManager.Instance.sfxPool.PlaySFX("plant_water");

        // 如果当前格存在漂浮物
        GameObject floatObj = GridManager.Instance.GetFloatObj(cellPosition);
        // 设置为父物体
        plant.transform.SetParent(floatObj.transform);
    }

    /// <summary>
    /// 附着到底盘植物上
    /// </summary>
    private void AttachToBaseGroundPlant(BasePlant plant)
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

        if (PlantRules.baseRequiredPlant.Contains(plantType))
        {
            UpdateBasePlantsLight(1);
        }

        base.Cancel();
    }

    protected override void UpdateTipPosition()
    {
        if (MobileMode)
            focusLines?.Show(cellPosition);

        if (tips.Count == 0)
            return;

        if (LevelManager.Instance.levelConfig.enableColumnLikeYouSeeEm)
        {
            if (tips.Count == 0)
                return;

            int col = cellPosition.x;
            for (int i = 0; i < tips.Count; i++)
            {
                Vector3Int cellPosition = new(col, rowBase + i);
                if (!GridManager.Instance.PlantPlaceable(basePlant, cellPosition, true))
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
}
