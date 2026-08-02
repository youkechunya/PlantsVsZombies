using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 放置植物前的脚本
/// </summary>
public class BeforePlace : MonoBehaviour, IReturnable
{
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// 最大鼠标偏移位置（判断是否在屏幕内）
    /// </summary>
    private const float MAX_POSITION_MAGNITUDE = 100f;

    /// <summary>
    /// 是否已经种植
    /// </summary>
    [SerializeField] private bool place;
    /// <summary>
    /// 鼠标位置
    /// </summary>
    private Vector3 mousePos;

    /// <summary>
    /// 种子脚本
    /// </summary>
    public Seed seed;

    /// <summary>
    /// 预放置体
    /// </summary>
    private GameObject tip;

    /// <summary>
    /// 格子坐标（整数，用于逻辑判定）
    /// </summary>
    private Vector3Int cellPosition;

    /// <summary>
    /// 格子中心的世界坐标（浮点数，用于显示）
    /// </summary>
    private Vector3 cellCenterWorldPos;

    /// <summary>
    /// 植物预制体
    /// </summary>
    [SerializeField] private GameObject plant;
    /// <summary>
    /// 植物脚本
    /// </summary>
    public BasePlant BasePlant { get; private set; }
    /// <summary>
    /// 费用
    /// </summary>
    public int cost;

    private Game gameInput;
    private bool subscribed;

    public int originRank;

    /// <summary>
    /// 种植位置
    /// </summary>
    public Vector3 targetPosition;

    public PlantType plantType;
    [Header("需要的底座类型")]
    public BasePlantType requireBaseType;

    /// <summary>
    /// x 轴可种植范围
    /// </summary>
    public Vector2 xRange;
    /// <summary>
    /// y 轴可种植范围
    /// </summary>
    public Vector2 yRange;

    private Camera mainCamera;

    private List<GameObject> currentBasePlants = new();
    private bool onRoof;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originRank = 1;
        mainCamera = Camera.main;

        plant = Resources.Load<GameObject>($"Prefabs/Plant/{name.Replace("Tip(Clone)", "").Trim()}");
        BasePlant = plant.GetComponent<BasePlant>();

        onRoof = LevelManager.Instance.levelConfig.mapType == MapType.RoofDay || LevelManager.Instance.levelConfig.mapType == MapType.RoofNight;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Initialized()
    {
        // 初始化即点击种子后产生的植物预制体，此时必定没被种植在草坪上
        place = false;
        // 创建新的 InputAction
        gameInput ??= new Game();
        // 启用 InputAction
        gameInput.GamePlay.Enable();
        // 订阅事件
        SubscribeEvents();
        if (!plantType.HasFlag(PlantType.BaseRequired))
        {
            // 从对象池中获取对应提示体
            tip = ObjectPool.Instance.GetFromPool(name.Replace("(Clone)", "").Trim());
            tip.GetComponent<SpriteRenderer>().sortingOrder = 0;
            tip.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 168f / 255f);
            tip.GetComponent<BeforePlace>().enabled = false;
        }
        if (plantType.HasFlag(PlantType.BaseRequired))
        {
            currentBasePlants = GridManager.Instance.GetAllBasePlant(requireBaseType);
            UpdateBasePlantsLight(4);
        }
    }

    private void UpdateBasePlantsLight(float lightness)
    {
        foreach (GameObject basePlant in currentBasePlants)
        {
            basePlant.GetComponent<BasePlant>().UpdateLight(lightness);
        }
    }

    void Update()
    {
        // 如果已经种植则直接跳出
        if (place)
            return;

        // 获取鼠标的世界坐标
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        if (onRoof)
        {
            if (mousePos.x < 1.33f)
                GridManager.RoofLeftGrid();
            else
                GridManager.RoofRightGrid();
        }

        // 更新当前位置
        transform.position = mousePos;

        // 获取精确的格子坐标（基于距离检测）
        cellPosition = GetPreciseCellPosition(mousePos);
        cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
        cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);

        // 获取格子中心的精确世界坐标（浮点数，用于显示）
        cellCenterWorldPos = GridManager.grid.GetCellCenterWorld(cellPosition);

        bool canPlace = GridManager.Instance.PlantPlaceable(BasePlant, cellPosition, true);
        if (canPlace)
        {
            if (!plantType.HasFlag(PlantType.BaseRequired))
                UpdateTipPosition();
        }
        else if (tip != null && !plantType.HasFlag(PlantType.BaseRequired))
        {
            tip.SetActive(false);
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
                Vector3Int testCell = new(baseCell.x + dx, baseCell.y + dy, 0);

                // 获取格子中心的世界坐标
                Vector3 cellCenter = GridManager.grid.GetCellCenterWorld(testCell);

                // 计算鼠标到格子中心的距离（只考虑 X 和 Y）
                float distance = Vector2.Distance(worldPos, cellCenter);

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

        // 使用精确的浮点数中心位置
        targetPosition = cellCenterWorldPos + BasePlant.spawnOffset;

        targetPosition = CalculateTargetPositionOffset(targetPosition);

        tip.transform.position = targetPosition;
        tip.SetActive(true);
    }

    private Vector3 CalculateTargetPositionOffset(Vector3 position)
    {
        // 如果是普通植物
        if (!plantType.HasFlag(PlantType.LilyPad) && !plantType.HasFlag(PlantType.Pot))
        {
            BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
            if (baseGroundPlant != null)
            {
                if (baseGroundPlant is LilyPad)
                {
                    position += new Vector3(0, Util.ON_LILYPAD_OFFSET);
                }
                else if (baseGroundPlant is Pot)
                {
                    position += new Vector3(0, Util.ON_POT_OFFSET);
                }
            }

            if (LevelManager.Instance.totalRow == 6)
                position += new Vector3(0, 0.1f);
        }
        return position;
    }

    public void Place(InputAction.CallbackContext ctx)
    {
        if (this == null || gameObject == null || !gameObject.activeInHierarchy)
        {
            Debug.LogWarning("BeforePlace 对象已销毁或未激活，忽略放置事件");
            return;
        }

        // 检查植物是否在屏幕内（没有被移出屏幕）
        if (Mathf.Abs(transform.position.x) > MAX_POSITION_MAGNITUDE || Mathf.Abs(transform.position.y) > MAX_POSITION_MAGNITUDE)
        {
            Debug.LogWarning("植物位置异常，忽略放置");
            return;
        }

        if (cellPosition == Vector3Int.zero && transform.position != Vector3.zero)
        {
            Debug.LogWarning("格子坐标未更新，重新计算");
            cellPosition = GetPreciseCellPosition(transform.position);
            cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
            cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);
            cellCenterWorldPos = GridManager.grid.GetCellCenterWorld(cellPosition);
        }

        bool canPlace = GridManager.Instance.PlantPlaceable(BasePlant, cellPosition, true);
        if (canPlace)
        {
            PlaceByPlayer();
        }
        else
        {
            AudioManager.Instance.adjutant.PlaySound("unableplace");
        }
    }

    private void PlaceByPlayer()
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
        ExecutePlacePlant();
        // 更新阳光
        SunManager.Instance.Sun -= cost;
    }

    private void ExecutePlacePlant()
    {
        // 更新种植参数
        place = true;
        GameObject plantObj = ObjectPool.Instance.GetFromPool(plant.name);
        BasePlant basePlant = plantObj.GetComponent<BasePlant>();
        LevelManager.Instance.selectedSeed = false;

        // 将当前信息赋给 cellPosition 脚本
        basePlant.cellPosition = cellPosition;
        basePlant.row = LevelManager.Instance.totalRow - cellPosition.y - 4;
        basePlant.OriginRank = originRank;
        basePlant.UpdateSortingLayer();
        if (basePlant.regularUnit && LevelManager.Instance.eliteReverseTeamEffect)
            basePlant.OriginRank = 3;

        UpdateBasePlantsLight(1);
        GridManager.Instance.UpdateGridAfterPlace(basePlant, cellPosition, false);

        SetPlantFinalPosition(plantObj);

        HandlePlaceSpecialEffect(basePlant);

        SeedFinishSelected();

        // 处理睡莲关系
        if (!(basePlant.plantType.HasFlag(PlantType.LilyPad) || basePlant.plantType.HasFlag(PlantType.Pot)))
        {
            AttachToBaseGroundPlant(basePlant);
        }

        // 如果有提示体则将提示体丢回对象池
        if (tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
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
        GameObject dirt = ParticlePool.Instance.GetFromPool("Dirt");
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
        GameObject water = ParticlePool.Instance.GetFromPool("Water");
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
        BaseGroundPlant baseGroundPlant = GridManager.Instance.GetGroundPlant(cellPosition);
        if (baseGroundPlant != null)
        {
            baseGroundPlant.Plant = plant;
            plant.baseGroundPlant = baseGroundPlant;
        }
    }

    /// <summary>
    /// 设置植物的最终位置
    /// </summary>
    private void SetPlantFinalPosition(GameObject plant)
    {
        // 使用精确的浮点数中心位置
        Vector3 placePos = cellCenterWorldPos + BasePlant.spawnOffset;

        placePos = CalculateTargetPositionOffset(placePos);

        if (placePos == targetPosition)
            plant.transform.position = targetPosition;
        else
            plant.transform.position = placePos;
    }

    public void Cancel()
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

        AudioManager.Instance.adjutant.PlaySound("cancel");

        if (plantType.HasFlag(PlantType.BaseRequired))
        {
            UpdateBasePlantsLight(1);
        }

        if (tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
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

    public void Cancel(InputAction.CallbackContext ctx) => Cancel();

    private void SubscribeEvents()
    {
        gameInput.GamePlay.PlacePlant.performed += Place;
        gameInput.GamePlay.Cancel.performed += Cancel;
        InputManager.gameInput.GamePlay.Shovel.performed += Cancel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed += Cancel;
        subscribed = true;
    }

    private void UnSubscribeEvents()
    {
        if (gameInput != null)
        {
            gameInput.GamePlay.PlacePlant.performed -= Place;
            gameInput.GamePlay.Cancel.performed -= Cancel;
            gameInput.GamePlay.Disable();
        }
        if (InputManager.gameInput != null)
        {
            InputManager.gameInput.GamePlay.Shovel.performed -= Cancel;
            InputManager.gameInput.GamePlay.WheelBarrow.performed -= Cancel;
        }
        subscribed = false;
    }

    public void ReturnToPool()
    {
        if (subscribed)
            UnSubscribeEvents();
        spriteRenderer.color = Color.white;
        spriteRenderer.sortingOrder = 1;
        enabled = true;
    }
}