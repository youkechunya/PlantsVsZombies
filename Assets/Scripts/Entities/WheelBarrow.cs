using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class WheelBarrow : Prop
{
    /// <summary>
    /// 当前拾取的植物
    /// </summary>
    [SerializeField] private BasePlant currentPlant;
    private Vector3 originScale;
    [SerializeField] private GameObject tip;

    private Vector3 mousePos;
    [SerializeField] private Vector3Int cellPosition;
    private Vector3 cellCenterWorldPos; // 新增：格子中心的浮点数世界坐标
    Vector3 targetPosition;

    /// <summary>
    /// 是否拾取了植物
    /// </summary>
    [SerializeField] private bool isPick;

    private int totalRow;
    private Vector2 xRange;
    private Vector2 yRange;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get => levelConfig;
        set
        {
            levelConfig = value;
            switch (levelConfig.mapType)
            {
                case MapType.FrontyardDay:
                case MapType.FrontyardNight:
                case MapType.RoofDay:
                case MapType.RoofNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 1);
                    totalRow = 5;
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 2);
                    totalRow = 6;
                    break;
            }
        }
    }

    [SerializeField] private Transform objectPool;

    private string beforeTag;

    protected void OnEnable()
    {
        gameInput.GamePlay.PickPlant.performed += Pick;
        gameInput.GamePlay.PlacePlant.performed += Place;
    }

    protected override void Update()
    {
        base.Update();
        if (!propMovement.select)
        {
            if (tip != null)
                tip.SetActive(false);
            return;
        }

        UpdateCellPosition();

        if (!isPick)
            return;

        if (CanPlacePlant())
        {
            tip.GetComponent<BeforePlace>().enabled = false;
            UpdateTipPosition();
        }
        else if (tip != null)
        {
            tip.SetActive(false);
        }
    }

    private void UpdateCellPosition()
    {
        // 获取鼠标的世界坐标
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // 获取精确的格子坐标（基于距离检测）
        cellPosition = GetPreciseCellPosition(mousePos);
        cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
        cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);

        // 获取格子中心的精确世界坐标（浮点数，用于显示）
        cellCenterWorldPos = GridManager.grid.GetCellCenterWorld(cellPosition);

        if (levelConfig.mapType == MapType.RoofDay || levelConfig.mapType == MapType.RoofNight)
        {
            if (cellPosition.x + 6 > 4)
                GridManager.RoofRightGrid();
            else
                GridManager.RoofLeftGrid();
        }
    }

    /// <summary>
    /// 精确获取等距网格的格子坐标（基于距离检测）
    /// </summary>
    private Vector3Int GetPreciseCellPosition(Vector3 worldPos)
    {
        // 先用 WorldToCell 获取基础格子坐标
        Vector3Int baseCell = GridManager.grid.WorldToCell(worldPos);

        // 检查周围 3x3 范围的格子，找到距离鼠标最近的格子中心
        Vector3Int nearestCell = baseCell;
        float minDistance = float.MaxValue;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                Vector3Int testCell = new Vector3Int(baseCell.x + dx, baseCell.y + dy, 0);

                // 获取格子中心的世界坐标
                Vector3 cellCenter = GridManager.grid.GetCellCenterWorld(testCell);

                // 计算鼠标到格子中心的距离（只考虑 X 和 Y）
                float distance = Vector2.Distance(new Vector2(worldPos.x, worldPos.y),
                                                   new Vector2(cellCenter.x, cellCenter.y));

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestCell = testCell;
                }
            }
        }

        return nearestCell;
    }

    /// <summary>
    /// 更新当前 Tip 的位置
    /// </summary>
    private void UpdateTipPosition()
    {
        if (tip == null)
            return;

        targetPosition = cellCenterWorldPos + currentPlant.spawnOffset;

        targetPosition = CalculateTargetPositionOffset(targetPosition);

        tip.transform.position = targetPosition;
        tip.SetActive(true);
    }

    private Vector3 CalculateTargetPositionOffset(Vector3 position)
    {
        // 如果是普通植物
        if (!currentPlant.plantType.HasFlag(PlantType.LilyPad) && !currentPlant.plantType.HasFlag(PlantType.Pot))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
            if (baseGroundPlant is LilyPad)
            {
                position += new Vector3(0, Util.ON_LILYPAD_OFFSET);
            }
            else if (baseGroundPlant is Pot)
            {
                position += new Vector3(0, Util.ON_POT_OFFSET);
            }

            if (LevelManager.Instance.totalRow == 6)
                position += new Vector3(0, 0.1f);
        }
        return position;
    }

    private void OnDisable()
    {
        cellPosition = new Vector3Int(99, 99);
        gameInput.GamePlay.PickPlant.performed -= Pick;
        gameInput.GamePlay.PlacePlant.performed -= Place;
    }

    void Pick(InputAction.CallbackContext ctx)
    {
        if (!CanPickPlant())
        {
            propMovement.Cancel();
            return;
        }

        AudioManager.Instance.sfxPool.PlaySFX("plant2");

        CapturePlant();
        InitializePlantTip();

        isPick = true;
        propMovement.Cancel();
    }

    /// <summary>
    /// 检查是否可以拾取植物
    /// </summary>
    private bool CanPickPlant()
    {
        // 基础条件检查
        if (!focus || isPick || currentFocusPlant == null ||
            !currentFocusPlant.gameObject.activeInHierarchy)
        {
            return false;
        }

        if (currentFocusPlant.plantType.HasFlag(PlantType.Gravebuster) ||
            currentFocusPlant.plantType.HasFlag(PlantType.LilyPad) ||
            currentFocusPlant.plantType.HasFlag(PlantType.Aquatic))
        {
            return false;
        }

        // 可移动性检查
        if (!currentFocusPlant.movable)
        {
            return false;
        }

        // 被搭梯子的不可移动
        if (GridManager.Instance.GetLadder(currentFocusPlant.cellPosition) != null)
        {
            return false;
        }

        // 受力场护盾保护的不可移动
        if (currentFocusPlant.ForceProtecting)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// 捕获植物
    /// </summary>
    private void CapturePlant()
    {
        currentPlant = currentFocusPlant;

        GridManager.Instance.UpdateGridAfterRemove(currentPlant, currentPlant.cellPosition);
        SetupPlantForCarry();
    }

    /// <summary>
    /// 设置植物为被携带状态
    /// </summary>
    private void SetupPlantForCarry()
    {
        // 暂停植物逻辑
        currentPlant.Pause = true;

        // 保存并修改标签（无敌状态）
        beforeTag = currentPlant.tag;
        currentPlant.tag = "AbsoluteImmunity";

        // 调整大小和层级
        originScale = currentPlant.transform.localScale;
        currentPlant.transform.localScale = originScale / 2;
        if (currentPlant.TryGetComponent(out SortingGroup sortingGroup))
        {
            sortingGroup.sortingLayerName = "Tip";
        }

        // 设置位置和父物体
        currentPlant.transform.position = propMovement.bankPosition.position + new Vector3(0.1f, 0.24f);
        currentPlant.transform.SetParent(objectPool);

        // 订阅死亡事件
        currentPlant.OnPlantDeadOnWheelBarrow += PlantDeadOnWheelBarrow;

        if (currentPlant.baseGroundPlant != null)
        {
            currentPlant.baseGroundPlant.RemoveFromBaseGroundPlant();
        }
    }

    /// <summary>
    /// 初始化植物的提示体
    /// </summary>
    private void InitializePlantTip()
    {
        string tipName = currentPlant.name.Replace("(Clone)", "").Trim() + "Tip";
        tip = ObjectPool.Instance.GetFromPool(tipName);
        tip.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 168f / 255f);
        tip.GetComponent<BeforePlace>().enabled = false;

        if (tip == null)
        {
            Debug.LogError($"无法从对象池获取Tip: {tipName}");
            RevertPlantCapture();
            return;
        }

        tip.SetActive(false);
    }

    /// <summary>
    /// 回滚植物捕获操作
    /// </summary>
    private void RevertPlantCapture()
    {
        if (currentPlant != null)
        {
            currentPlant.Pause = false;
            currentPlant.tag = beforeTag;
        }

        currentPlant = null;
        isPick = false;
        propMovement.Cancel();
    }

    void Place(InputAction.CallbackContext ctx)
    {
        if (currentPlant == null || tip == null || !isPick || !GridManager.Instance.CheckLegalGrid(cellPosition))
            return;

        if (CanPlacePlant())
        {
            ExecutePlacePlant();
            return;
        }

        AudioManager.Instance.adjutant.PlaySound("unableplace");
        AudioManager.Instance.sfxPool.PlaySFX("buzzer");
        currentFocusPlant.UpdateLight(1);
    }

    /// <summary>
    /// 检查是否可以放置植物
    /// </summary>
    private bool CanPlacePlant()
    {
        return GridManager.Instance.PlantPlaceable(currentPlant, cellPosition, false);
    }

    /// <summary>
    /// 执行植物放置
    /// </summary>
    private void ExecutePlacePlant()
    {
        GridManager.Instance.UpdateGridAfterPlace(currentPlant, cellPosition, true);
        HandlePlaceSpecialEffect();
        // 处理睡莲关系
        if (!(currentPlant.plantType.HasFlag(PlantType.LilyPad) || currentPlant.plantType.HasFlag(PlantType.Pot)))
        {
            AttachToBaseGroundPlant();
        }
        RestorePlantVisuals();
        FinalizePlantPlacement();
        CleanupAfterPlacement();
    }

    /// <summary>
    /// 处理种植特效
    /// </summary>
    private void HandlePlaceSpecialEffect()
    {
        if (!(GridManager.Instance.CheckGrid(cellPosition) == 1))
        {
            HandleLandPlacement();
            return;
        }

        HandleWaterPlacement();
    }

    /// <summary>
    /// 处理陆地种植
    /// </summary>
    private void HandleLandPlacement()
    {
        // 获取种植土特效
        GameObject dirt = ParticlePool.Instance.GetFromPool("Dirt");
        Vector3 ground = targetPosition;
        ground.y -= 0.3f;
        dirt.transform.position = ground;

        // 播放种植声音
        AudioManager.Instance.sfxPool.PlaySFX("plant1");
    }

    /// <summary>
    /// 处理水池种植
    /// </summary>
    private void HandleWaterPlacement()
    {
        // 水池特效
        GameObject water = ParticlePool.Instance.GetFromPool("Water");
        Vector3 ground = targetPosition;
        ground.y -= 0.3f;
        water.transform.position = ground;

        AudioManager.Instance.sfxPool.PlaySFX("plant_water");

        // 如果当前格存在漂浮物
        GameObject floatObj = GridManager.Instance.GetFloatObj(cellPosition);
        // 设置为父物体
        currentPlant.transform.SetParent(floatObj.transform);
    }

    /// <summary>
    /// 附着到底盘植物上
    /// </summary>
    private void AttachToBaseGroundPlant()
    {
        BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
        if (baseGroundPlant != null)
        {
            baseGroundPlant.Plant = currentPlant;
            currentPlant.baseGroundPlant = baseGroundPlant;
        }
    }

    /// <summary>
    /// 恢复植物的视觉效果
    /// </summary>
    private void RestorePlantVisuals()
    {
        // 恢复大小
        currentPlant.transform.localScale = originScale;

        // 恢复层级
        if (currentPlant.TryGetComponent(out SortingGroup sortingGroup))
        {
            sortingGroup.sortingLayerName = "Character";
        }

        // 设置最终位置
        SetPlantFinalPosition();

        // 更新行信息
        currentPlant.row = totalRow - cellPosition.y - 4;

        currentPlant.UpdateSortingLayer();
    }

    /// <summary>
    /// 设置植物的最终位置
    /// </summary>
    private void SetPlantFinalPosition()
    {
        Vector3 placePos = cellCenterWorldPos + currentPlant.spawnOffset;

        placePos = CalculateTargetPositionOffset(placePos);

        if (placePos == targetPosition)
            currentPlant.transform.position = targetPosition;
        else
            currentPlant.transform.position = placePos;
    }

    /// <summary>
    /// 完成植物放置的后续处理
    /// </summary>
    private void FinalizePlantPlacement()
    {
        // 取消事件订阅
        currentPlant.OnPlantDeadOnWheelBarrow -= PlantDeadOnWheelBarrow;

        // 恢复植物逻辑
        currentPlant.Pause = false;
        StartCoroutine(ReTaggedPlant(currentPlant));
    }

    /// <summary>
    /// 清理放置后的资源
    /// </summary>
    private void CleanupAfterPlacement()
    {
        // 将提示体丢回对象池
        if (tip != null && tip.activeInHierarchy)
        {
            GameEvents.OnReturnToPool(tip.name, tip);
        }

        // 进入冷却
        if (!levelConfig.wheelBarrowNoCooling)
        {
            StartCoroutine(propMovement.Cooldown());
        }

        tip = null;
        currentPlant = null;
        isPick = false;
        propMovement.Cancel();
    }

    private IEnumerator ReTaggedPlant(BasePlant plant)
    {
        yield return null;
        plant.tag = beforeTag;
    }

    private void PlantDeadOnWheelBarrow()
    {
        if (currentPlant != null)
        {
            currentPlant.IsInvincible = false;
            currentPlant.transform.localScale = originScale;

            if (currentPlant.TryGetComponent<BasePlant>(out var plant))
                plant.OnPlantDeadOnWheelBarrow -= PlantDeadOnWheelBarrow;

            if (currentPlant.gameObject.activeInHierarchy)
            {
                GameEvents.OnReturnToPool(currentPlant.name, currentPlant.gameObject);
            }
            currentPlant = null;
        }

        if (tip != null)
        {
            GameEvents.OnReturnToPool(tip.name, tip);
            tip = null;
        }

        isPick = false;
    }

    public override void CancelEvent()
    {
        if (!isPick)
        {
            base.CancelEvent();
            focus = false;
            currentFocusPlant = null;
        }
        else
        {
            if (tip == null)
                return;

            if (tip.activeInHierarchy)
                tip.SetActive(false);
        }
    }
}