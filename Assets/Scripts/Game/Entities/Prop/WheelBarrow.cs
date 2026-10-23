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
    private Vector3 cellCenterWorldPos;
    Vector3 targetPosition;

    /// <summary>
    /// 是否拾取了植物
    /// </summary>
    [SerializeField] private bool isPick;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get => levelConfig;
        set
        {
            levelConfig = value;
        }
    }

    [SerializeField] private Transform objectPool;

    private string beforeTag;

    private Camera mainCamera;

    protected void OnEnable()
    {
        InputManager.Instance.SwitchToWheelBarrow();
    }

    protected void Start()
    {
        InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed += Pick;
        InputManager.Instance.gameInput.WheelBarrow.Cancel.performed += Cancel;
        mainCamera = Camera.main;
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
            tip.GetComponent<BaseTip>().enabled = false;
            UpdateTipPosition();
        }
        else if (tip != null)
        {
            tip.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        cellPosition = new Vector3Int(99, 99);
        InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed -= Pick;
        InputManager.Instance.gameInput.WheelBarrow.Cancel.performed -= Cancel;
    }

    private void UpdateCellPosition()
    {
        // 获取鼠标的世界坐标
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        // 获取精确的格子坐标（基于距离检测）
        cellPosition = GetPreciseCellPosition(mousePos);

        // 获取格子中心的精确世界坐标（浮点数，用于显示）
        cellCenterWorldPos = GridManager.grid.GetCellCenterWorld(cellPosition);

        if (levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].onRoof)
        {
            if (cellPosition.x > 4)
                GridManager.Instance.RoofRightGrid(LevelRecorder.Instance.CurrentMap);
            else
                GridManager.Instance.RoofLeftGrid(LevelRecorder.Instance.CurrentMap);
        }
    }

    /// <summary>
    /// 精确获取等距网格的格子坐标（基于距离检测）
    /// </summary>
    private Vector3Int GetPreciseCellPosition(Vector3 worldPos)
    {
        // 先用 WorldToCell 获取基础格子坐标
        Vector3Int baseCell = GridManager.grid.WorldToCell(worldPos);

        // 把鼠标世界坐标投影到屏幕空间
        Vector3 mouseScreenPos = mainCamera.WorldToScreenPoint(worldPos);

        int searchRange = 3;
        Vector3Int nearestCell = baseCell;
        float minDistance = float.MaxValue;

        for (int dx = -searchRange; dx <= searchRange; dx++)
        {
            for (int dy = -searchRange; dy <= searchRange; dy++)
            {
                Vector3Int testCell = new(baseCell.x + dx, baseCell.y + dy, 0);

                // 获取格子中心的世界坐标
                Vector3 cellCenter = GridManager.grid.GetCellCenterWorld(testCell);

                // 把格子中心也投影到屏幕空间
                Vector3 cellScreenPos = mainCamera.WorldToScreenPoint(cellCenter);

                // 在屏幕空间比较距离（只考虑 X 和 Y，忽略深度）
                float distance = Vector2.Distance(
                    new(mouseScreenPos.x, mouseScreenPos.y),
                    new(cellScreenPos.x, cellScreenPos.y)
                );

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
                position += new Vector3(0, Util.onLilyPadOffset);
            }
            else if (baseGroundPlant is Pot)
            {
                position += new Vector3(0, Util.onPotOffset);
            }

            if (levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].hasPool)
                position += new Vector3(0, 0.1f);
        }
        return position;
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

        InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed -= Pick;
        InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed += Place;
    }

    /// <summary>
    /// 检查是否可以拾取植物
    /// </summary>
    private bool CanPickPlant()
    {
        // 基础条件检查
        if (!focus || isPick || currentFocusObject == null ||
            !currentFocusObject.gameObject.activeInHierarchy)
        {
            return false;
        }

        if (currentFocusObject is not BasePlant plant)
            return false;

        if (plant.plantType.HasFlag(PlantType.Gravebuster) ||
            plant.plantType.HasFlag(PlantType.LilyPad) ||
            plant.plantType.HasFlag(PlantType.Aquatic) ||
            plant.plantType.HasFlag(PlantType.LowFly) || 
            plant.plantType.HasFlag(PlantType.HighFly))
        {
            return false;
        }

        // 可移动性检查
        if (!plant.movable)
        {
            return false;
        }

        // 被搭梯子的不可移动
        if (GridManager.Instance.GetLadder(plant.CellPosition) != null)
        {
            return false;
        }

        // 受力场护盾保护的不可移动
        if (plant.ForceProtecting)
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
        currentPlant = (BasePlant)currentFocusObject;

        GridManager.Instance.UpdateGridAfterRemovePlant(currentPlant, currentPlant.CellPosition);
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
        tip.GetComponent<BaseTip>().enabled = false;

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

        currentPlant.UpdateLight(1);
        if (CanPlacePlant())
        {
            ExecutePlacePlant();
            InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed -= Place;
            InputManager.Instance.gameInput.WheelBarrow.PickOrPlace.performed += Pick;

            return;
        }

        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.CannotDeployHere);
        AudioManager.Instance.sfxPool.PlaySFX("buzzer");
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
        GridManager.Instance.UpdateGridAfterPlacePlant(currentPlant, cellPosition, true);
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
        if (!(GridManager.Instance.CheckGrid(cellPosition) == MapCellType.Pool))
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

        // 恢复速度
        currentPlant.UpdateSpeed();

        // 设置最终位置
        SetPlantFinalPosition();

        // 更新行信息
        currentPlant.Row = cellPosition.y;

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
        base.CancelEvent();
        focus = false;
        currentFocusObject = null;
        if (tip == null)
            return;

        if (tip.activeInHierarchy)
            tip.SetActive(false);
    }
}
