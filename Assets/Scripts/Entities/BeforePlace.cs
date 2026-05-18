using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

/// <summary>
/// 放置植物前的脚本
/// </summary>
public class BeforePlace : MonoBehaviour
{
    private Func<Vector3Int, bool> placementCondition;

    /// <summary>
    /// 最大鼠标偏移位置（判断是否在屏幕内）
    /// </summary>
    private const float MAX_POSITION_MAGNITUDE = 100f;

    // 动画组件
    private Animator animator;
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
    /// 一次性种子脚本
    /// </summary>
    public DisposableSeed disposableSeed;
    /// <summary>
    /// 传送带种子脚本
    /// </summary>
    public ConveyedbeltSeed conveyedbeltSeed;
    /// <summary>
    /// 空降种子脚本
    /// </summary>
    public ParachSeed parachSeed;

    /// <summary>
    /// 阴影
    /// </summary>
    [SerializeField] private GameObject shadow;
    /// <summary>
    /// 提示体
    /// </summary>
    [SerializeField] private GameObject tip;
    /// <summary>
    /// 格子坐标
    /// </summary>
    Vector3Int cellPosition;
    /// <summary>
    /// 植物脚本
    /// </summary>
    private BasePlant plant;
    /// <summary>
    /// 资历脚本
    /// </summary>
    private VeterancySystem veterancySystem;
    /// <summary>
    /// 费用
    /// </summary>
    public int cost;

    /// <summary>
    /// 是否需要提示体（用于不需要鼠标的直接放置）
    /// </summary>
    private bool needTipObj;
    public bool NeedTipObj
    {
        get => needTipObj;
        set
        {
            needTipObj = value;
            // 每次修改该值时都初始化一次脚本
            Initialized();
        }
    }

    private Game gameInput;

    public int originRank;

    /// <summary>
    /// 种植位置
    /// </summary>
    public Vector3 targetPosition;

    [Header("种植时 y 轴偏移量")]
    public float offset = 0;
    /// <summary>
    /// 后院额外偏移
    /// </summary>
    public float backyardOffset = 0.1f;


    [Header("特殊植物标记")]
    [Header("墓碑吞噬者")]
    public bool gravebuster;
    [Header("睡莲")]
    public bool lilyPad;
    [Header("水生植物")]
    public bool aquatic;
    [Header("不可种植于睡莲")]
    public bool cannotPlaceOnLilyPad;
    [Header("是否可以叠种")]
    public bool stackable;
    [Header("是否为底座类植物")]
    public bool isBase;
    [Header("是否需要底座")]
    public bool baseRequired;
    [Header("需要的底座类型")]
    public BasePlantType requireBaseType;

    /// <summary>
    /// 底座植物闪烁协程
    /// </summary>
    private Coroutine basePlantHighlightCoroutine;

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

    public bool directPlace = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        // 获取常规植物的行为脚本
        plant = GetComponent<BasePlant>();
        // 获取常规植物的资历脚本
        veterancySystem = GetComponent<VeterancySystem>();
        originRank = 1;
        mainCamera = Camera.main;

        if (LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight)
            offset += backyardOffset;

        if (gravebuster)
            placementCondition = pos => GridManager.Instance.ExistTombstone(pos);
        else if (lilyPad)
            placementCondition = pos => GridManager.Instance.CheckGridCanPlaceLilyPad(pos)
            && !GridManager.Instance.ExistPlant(pos);
        else if (aquatic)
            placementCondition = pos => GridManager.Instance.CheckIsPool(pos)
            && !GridManager.Instance.ExistLilyPad(pos)
            && !GridManager.Instance.ExistPlant(pos);
        else if (cannotPlaceOnLilyPad)
            placementCondition = pos => !GridManager.Instance.CheckIsPool(pos)
            && GridManager.Instance.CheckGridPlaceable(pos);
        else if (stackable)
            placementCondition = pos => GridManager.Instance.CheckStackableGridPlaceable(pos, plant.GetType());
        else if (baseRequired)
            placementCondition = pos => GridManager.Instance.CheckIsTargetBase(pos, Util.GetBasePlantType(requireBaseType));
        else
            placementCondition = pos => GridManager.Instance.CheckGridPlaceable(pos);
    }

    private void OnEnable()
    {
        InputManager.gameInput.GamePlay.Shovel.performed += Cancel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed += Cancel;
        plant.OnHealthBarUpdate?.Invoke();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    void Initialized()
    {
        // 初始化即点击种子后产生的植物预制体，此时必定没被种植在草坪上
        place = false;
        if (shadow != null)
        {
            // 将植物的阴影先隐藏
            shadow.SetActive(false);
        }
        // 将植物的碰撞体先关闭防止选择位置的时候被僵尸啃咬或其他触发事件
        GetComponent<Collider2D>().enabled = false;
        // 创建新的 InputAction
        gameInput ??= new Game();
        // 启用 InputAction
        gameInput.GamePlay.Enable();
        // 订阅事件
        SubscribeEvents();
        if (!baseRequired)
        {
            // 如果需要提示体
            if (NeedTipObj)
            {
                // 从对象池中获取对应提示体
                tip = ObjectPool.Instance.GetFromPool(name.Replace("(Clone)", "").Trim() + "Tip");
            }
        }
        plant.enabled = false;
        veterancySystem.Initialized();
        veterancySystem.enabled = false;
        if (baseRequired && !directPlace)
        {
            if (basePlantHighlightCoroutine != null)
                StopCoroutine(basePlantHighlightCoroutine);
            basePlantHighlightCoroutine = StartCoroutine(BasePlantHighlight(Util.GetBasePlantType(requireBaseType)));
        }
        if (TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Tip";
    }

    private IEnumerator BasePlantHighlight(Type plantType)
    {
        currentBasePlants = GridManager.Instance.GetAllBasePlant(plantType);
        while (true)
        {
            float light = 0.3f * Mathf.Sin(Time.time * 4) + 0.3f;
            UpdateBasePlantsLight(light);
            yield return null;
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
        // 更新当前位置
        transform.position = mousePos;
        // 获取当前位置的格子坐标
        cellPosition = GridManager.grid.WorldToCell(transform.position);
        cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
        cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);

        bool canPlace = placementCondition?.Invoke(cellPosition) ?? false;

        if (canPlace)
        {
            targetPosition = GridManager.grid.GetCellCenterWorld(cellPosition);
            targetPosition.y += offset;
            if (!baseRequired)
                GetTip();
        }
        else if (NeedTipObj && tip != null && !baseRequired)
        {
            tip.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (gameInput != null)
        {
            gameInput.GamePlay.PlacePlant.performed -= Place;
            gameInput.GamePlay.Cancel.performed -= Cancel;
            gameInput.GamePlay.Disable();
        }
        InputManager.gameInput.GamePlay.Shovel.performed -= Cancel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed -= Cancel;
    }

    private void GetTip()
    {
        if (NeedTipObj)
        {
            tip.SetActive(true);
            tip.transform.position = targetPosition;
        }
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
            cellPosition = GridManager.grid.WorldToCell(transform.position);
            cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
            cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);
        }

        bool canPlace = placementCondition?.Invoke(cellPosition) ?? false;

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
        if (seed != null)
        {
            // 更新种子脚本中生成植物的参数
            seed.isSpawning = false;
            // 使种子开始冷却
            seed.StartCooldown();
        }
        if (conveyedbeltSeed != null)
        {
            Destroy(conveyedbeltSeed.gameObject);
        }
        if (disposableSeed != null)
        {
            Destroy(disposableSeed.gameObject);
        }
        if (parachSeed != null)
        {
            Destroy(parachSeed.gameObject);
        }
        PlaceEvent();
        // 更新阳光
        SunManager.Instance.Sun -= cost;
    }

    private void PlaceEvent()
    {
        // 更新种植参数
        place = true;
        // 取消订阅事件
        UnSubscribeEvents();
        // 禁用 InputAction
        gameInput.GamePlay.Disable();
        if (baseRequired && !directPlace)
        {
            if (basePlantHighlightCoroutine != null)
            {
                StopCoroutine(basePlantHighlightCoroutine);
                basePlantHighlightCoroutine = null;
                UpdateBasePlantsLight(1);
            }
            GameObject plant = GridManager.Instance.GetCellPlant(cellPosition).gameObject;
            if (plant != null)
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, plant.GetComponent<BasePlant>().GetType());
                GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
                GameEvents.OnReturnToPool(plant.name, plant);
            }
            LevelManager.Instance.AddOnlyOneUnit(this.plant.GetType());
        }
        if (lilyPad)
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
            GridManager.Instance.UpdatePoolGrid(cellPosition, 1);
            GridManager.Instance.AddLilyPadGrid(cellPosition, plant.GetComponent<LilyPad>());
        }
        else
        {
            // 更新当前格子信息
            if (stackable)
            {
                GridManager.Instance.AddStackableGrid(cellPosition, plant.GetType(), plant);
            }
            else
            {
                GridManager.Instance.UpdatePlantGrid(cellPosition, 0, plant);
            }
        }
        LevelManager.Instance.selectedSeed = false;
        // 启用植物碰撞体
        GetComponent<Collider2D>().enabled = true;
        // 恢复子图像层级
        if (TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Character";
        // 将当前格子赋给 cellPosition 脚本
        BasePlant basePlant = GetComponent<BasePlant>();
        basePlant.cellPosition = cellPosition;
        basePlant.row = LevelManager.Instance.totalRow - cellPosition.y - 4;
        // 更新动画
        animator.SetTrigger("Idle");
        if (GridManager.Instance.CheckIsPool(cellPosition))
        {
            if (!lilyPad)
                targetPosition.y += backyardOffset;
            GameObject water = ParticlePool.Instance.GetFromPool("Water");
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            water.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant_water");

            // 如果当前格存在漂浮物
            if (GridManager.Instance.CheckFloatExist(cellPosition))
            {
                // 设置为父物体
                transform.SetParent(GridManager.Instance.GetFloatObj(cellPosition).transform);
            }
            else
            {
                GameObject floatObj = new();
                floatObj.transform.position = cellPosition;
                floatObj.AddComponent<FloatOnPool>();
                transform.SetParent(floatObj.transform);
                GridManager.Instance.UpdateFloatGrid(cellPosition, floatObj);
            }
            if (!lilyPad)
            {
                LilyPad pad = GridManager.Instance.GetLilyPad(cellPosition);
                if (pad != null)
                {
                    pad.plant = basePlant;
                    basePlant.lilyPad = pad;
                }
            }
        }
        else
        {
            // 获取种植土特效
            GameObject dirt = ParticlePool.Instance.GetFromPool("Dirt");
            // 获取种植土特效的位置
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            dirt.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant1");
        }
        // 确认放置位置
        Vector3 placePos = GridManager.grid.GetCellCenterWorld(cellPosition) + new Vector3(0, offset);
        // 如果是普通植物
        if (!lilyPad)
        {
            if (GridManager.Instance.CheckIsPool(cellPosition))
                placePos += new Vector3(0, backyardOffset);
            // 再次确认当前位置
            if (placePos == targetPosition)
                // 更新当前位置
                transform.position = targetPosition;
            else
                transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);
        }
        // 如果是睡莲
        else
        {
            // 再次确认当前位置
            if (placePos == targetPosition)
                // 更新当前位置
                transform.position = targetPosition;
            else
                transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);
        }
        if (shadow != null)
        {
            // 启用阴影
            shadow.SetActive(true);
        }
        // 如果有提示体则将提示体丢回对象池
        if (NeedTipObj && tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        // 如果是常规植物
        if (plant != null)
        {
            // 启用常规植物的脚本
            plant.enabled = true;
            plant.cellPosition = cellPosition;
            plant.onDeadEvent += DeadEvent;
            // 启用资历脚本
            veterancySystem.enabled = true;
            plant.OriginRank = originRank;
        }
        plant.UpdateSortingLayer();
        SeedFinishSelected();
        if (isBase)
        {
            GridManager.Instance.UpdateBasePlantGrid(cellPosition, plant.GetType(), plant.gameObject);
        }
        // 将当前脚本禁用
        enabled = false;
    }

    private void DeadEvent()
    {
        // 取消订阅事件
        plant.onDeadEvent -= DeadEvent;
        // 播放被吃掉的音效
        AudioManager.Instance.sfxPool.PlaySFX("gulp");
        // 丢回对象池
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void Cancel()
    {
        // 恢复子图像层级
        if (TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Character";

        SeedFinishSelected();

        AudioManager.Instance.adjutant.PlaySound("cancel");

        if (baseRequired && basePlantHighlightCoroutine != null)
        {
            StopCoroutine(basePlantHighlightCoroutine);
            basePlantHighlightCoroutine = null;
            UpdateBasePlantsLight(1);
        }

        // 禁用 InputAction
        gameInput.GamePlay.Disable();
        if (tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void SeedFinishSelected()
    {
        if (seed != null)
        {
            // 更新种子脚本
            seed.FinishSelected();
            seed = null;
        }
        if (conveyedbeltSeed != null)
        {
            conveyedbeltSeed.FinishSelected();
            conveyedbeltSeed = null;
        }
        if (disposableSeed != null)
        {
            disposableSeed.FinishSelected();
            disposableSeed = null;
        }
        if (parachSeed != null)
        {
            parachSeed.FinishSelected();
            parachSeed = null;
        }
        LevelManager.Instance.selectedSeed = false;
    }

    public void Cancel(InputAction.CallbackContext ctx) => Cancel();

    public void PlacePosition(Vector3Int position)
    {
        directPlace = true;
        // 不需要提示体
        NeedTipObj = false;
        cellPosition = position;
        targetPosition = GridManager.grid.GetCellCenterWorld(position);
        targetPosition.y += offset;
        PlaceEvent();
    }

    private void SubscribeEvents()
    {
        gameInput.GamePlay.PlacePlant.performed += Place;
        gameInput.GamePlay.Cancel.performed += Cancel;
    }

    private void UnSubscribeEvents()
    {
        gameInput.GamePlay.PlacePlant.performed -= Place;
        gameInput.GamePlay.Cancel.performed -= Cancel;
    }
}
