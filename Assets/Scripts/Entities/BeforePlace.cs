using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 放置植物前的脚本
/// </summary>
public class BeforePlace : MonoBehaviour, IReturnable
{
    private Func<Vector3Int, bool> placementCondition;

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
    /// 格子坐标
    /// </summary>
    Vector3Int cellPosition;
    /// <summary>
    /// 植物预制体
    /// </summary>
    [SerializeField] private GameObject plant;
    /// <summary>
    /// 植物脚本
    /// </summary>
    private BasePlant basePlant;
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

    /// <summary>
    /// 睡莲上的额外偏移
    /// </summary>
    private float onLilyPadOffset = -0.05f;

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

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originRank = 1;
        mainCamera = Camera.main;

        plant = Resources.Load<GameObject>($"Prefabs/Plant/{name.Replace("Tip(Clone)", "").Trim()}");
        basePlant = plant.GetComponent<BasePlant>();

        if (plantType.HasFlag(PlantType.Gravebuster))
            placementCondition = pos => GridManager.Instance.ExistTombstone(pos);
        else if (plantType.HasFlag(PlantType.LilyPad))
            placementCondition = pos => GridManager.Instance.CheckGridCanPlaceLilyPad(pos)
            && !GridManager.Instance.ExistPlant(pos);
        else if (plantType.HasFlag(PlantType.Aquatic))
            placementCondition = pos => GridManager.Instance.CheckIsPool(pos)
            && !GridManager.Instance.ExistLilyPad(pos)
            && !GridManager.Instance.ExistPlant(pos);
        else if (plantType.HasFlag(PlantType.CannotPlaceOnLilyPad))
            placementCondition = pos => !GridManager.Instance.CheckIsPool(pos)
            && GridManager.Instance.CheckGridPlaceable(pos);
        else if (plantType.HasFlag(PlantType.Stackable))
            placementCondition = pos => GridManager.Instance.CheckStackableGridPlaceable(pos, basePlant.GetType());
        else if (plantType.HasFlag(PlantType.BaseRequired))
            placementCondition = pos => GridManager.Instance.CheckIsTargetBase(pos, Util.GetBasePlantType(requireBaseType));
        else
            placementCondition = pos => GridManager.Instance.CheckGridPlaceable(pos);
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
            currentBasePlants = GridManager.Instance.GetAllBasePlant(Util.GetBasePlantType(requireBaseType));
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
            if (!plantType.HasFlag(PlantType.BaseRequired))
                GetTip();
        }
        else if (tip != null && !plantType.HasFlag(PlantType.BaseRequired))
        {
            tip.SetActive(false);
        }
    }

    private void GetTip()
    {
        targetPosition += basePlant.spawnOffset;
        // 如果是普通植物
        if (!plantType.HasFlag(PlantType.LilyPad))
        {
            if (GridManager.Instance.CheckIsPool(cellPosition))
                targetPosition += new Vector3(0, onLilyPadOffset);
            if (LevelManager.Instance.totalRow == 6)
                targetPosition += new Vector3(0, 0.1f);
        }
        tip.transform.position = targetPosition;
        tip.SetActive(true);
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
        if (place)
            return;

        if (seed != null)
        {
            if (seed is ConveyedbeltSeed || seed is DisposableSeed || seed is ParachSeed)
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
        PlaceEvent();
        // 更新阳光
        SunManager.Instance.Sun -= cost;
    }

    private void PlaceEvent()
    {
        // 更新种植参数
        place = true;
        GameObject plantObj = ObjectPool.Instance.GetFromPool(plant.name);
        BasePlant basePlant = plantObj.GetComponent<BasePlant>();
        if (plantType.HasFlag(PlantType.BaseRequired))
        {
            UpdateBasePlantsLight(1);
            GameObject plant = GridManager.Instance.GetCellPlant(cellPosition).gameObject;
            if (plant != null)
            {
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, plant.GetComponent<BasePlant>().GetType());
                GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
                GameEvents.OnReturnToPool(plant.name, plant);
            }
            LevelManager.Instance.AddOnlyOneUnit(basePlant.GetType());
        }
        if (plantType.HasFlag(PlantType.LilyPad))
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
            GridManager.Instance.UpdatePoolGrid(cellPosition, 1);
            GridManager.Instance.AddLilyPadGrid(cellPosition, plantObj.GetComponent<LilyPad>());
        }
        else
        {
            // 更新当前格子信息
            if (plantType.HasFlag(PlantType.Stackable))
            {
                GridManager.Instance.AddStackableGrid(cellPosition, basePlant.GetType(), basePlant);
            }
            else
            {
                GridManager.Instance.UpdatePlantGrid(cellPosition, 0, basePlant);
            }
        }
        LevelManager.Instance.selectedSeed = false;

        // 将当前信息赋给 cellPosition 脚本
        basePlant.cellPosition = cellPosition;
        basePlant.row = LevelManager.Instance.totalRow - cellPosition.y - 4;
        basePlant.UpdateSortingLayer();

        if (GridManager.Instance.CheckIsPool(cellPosition))
        {
            if (!plantType.HasFlag(PlantType.LilyPad))
                targetPosition.y += onLilyPadOffset;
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
                plantObj.transform.SetParent(GridManager.Instance.GetFloatObj(cellPosition).transform);
            }
            else
            {
                GameObject floatObj = new();
                floatObj.transform.position = cellPosition;
                floatObj.AddComponent<FloatOnPool>();
                plantObj.transform.SetParent(floatObj.transform);
                GridManager.Instance.UpdateFloatGrid(cellPosition, floatObj);
            }
            if (!plantType.HasFlag(PlantType.LilyPad))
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
        Vector3 placePos = GridManager.grid.GetCellCenterWorld(cellPosition) + basePlant.spawnOffset;
        // 如果是普通植物
        if (!plantType.HasFlag(PlantType.LilyPad))
        {
            if (GridManager.Instance.CheckIsPool(cellPosition))
                placePos += new Vector3(0, onLilyPadOffset);
            if (LevelManager.Instance.totalRow == 6)
                placePos += new Vector3(0, 0.1f);
            if (placePos == targetPosition)
                plantObj.transform.position = targetPosition;
            else
                plantObj.transform.position = placePos;
        }
        // 如果是睡莲
        else
        {
            if (placePos == targetPosition)
                plantObj.transform.position = targetPosition;
            else
                plantObj.transform.position = placePos;
        }
        SeedFinishSelected();
        if (plantType.HasFlag(PlantType.IsBase))
        {
            GridManager.Instance.AddBasePlantGrid(cellPosition, basePlant.GetType(), plantObj);
        }
        basePlant.OriginRank = originRank;

        // 如果有提示体则将提示体丢回对象池
        if (tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    private void Cancel()
    {
        if (!enabled)
            return;

        if (!gameObject.activeInHierarchy)
            return;

        SeedFinishSelected();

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
            // 更新种子脚本
            seed.FinishSelected();
            seed = null;
        }
        LevelManager.Instance.selectedSeed = false;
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
