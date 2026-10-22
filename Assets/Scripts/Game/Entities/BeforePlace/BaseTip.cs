using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 放置植物前的脚本
/// </summary>
public class BaseTip : MonoBehaviour, IReturnable
{
    protected SpriteRenderer spriteRenderer;

    /// <summary>
    /// 最大鼠标偏移位置（判断是否在屏幕内）
    /// </summary>
    protected const float MAX_POSITION_MAGNITUDE = 100f;

    /// <summary>
    /// 是否已经放置
    /// </summary>
    protected bool place;
    /// <summary>
    /// 鼠标位置
    /// </summary>
    protected Vector3 mousePos;

    /// <summary>
    /// 预放置体
    /// </summary>
    protected List<GameObject> tips = new();

    /// <summary>
    /// 格子坐标（整数，用于逻辑判定）
    /// </summary>
    protected Vector3Int cellPosition;

    /// <summary>
    /// 预制体
    /// </summary>
    protected GameObject character;
    /// <summary>
    /// 物体脚本
    /// </summary>
    protected DamageableObject DamageableObject { get; private set; }
    /// <summary>
    /// 费用
    /// </summary>
    protected int cost;

    /// <summary>
    /// 目标位置
    /// </summary>
    protected Vector3 targetPosition;

    protected Camera mainCamera;

    protected bool onRoof;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        DamageableObject = character.GetComponent<DamageableObject>();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public virtual void Initialized()
    {
        // 初始化即点击种子后产生的植物预制体，此时必定没被种植在草坪上
        place = false;
        // 订阅事件
        SubscribeEvents();

        onRoof = LevelManager.Instance.levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].onRoof;
    }

    protected void InitializedTip()
    {
        // 从对象池中获取对应提示体
        GameObject tip = ObjectPool.Instance.GetFromPool(name.Replace("(Clone)", "").Trim());
        tip.GetComponent<SpriteRenderer>().sortingOrder = 0;
        tip.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 168f / 255f);
        tip.GetComponent<BaseTip>().enabled = false;
        tips.Add(tip);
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
                GridManager.Instance.RoofLeftGrid(LevelRecorder.Instance.CurrentMap);
            else
                GridManager.Instance.RoofRightGrid(LevelRecorder.Instance.CurrentMap);
        }

        // 更新当前位置
        transform.position = mousePos;

        // 获取精确的格子坐标（基于距离检测）
        cellPosition = GetPreciseCellPosition(mousePos);

        bool canPlace = TipShowableCondition();
        if (canPlace)
        {
            UpdateTipPosition();
        }
        else if (tips != null)
        {
            foreach (var tip in tips)
                tip.SetActive(false);
        }
    }

    protected virtual bool TipShowableCondition() { return true; }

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
    protected virtual void UpdateTipPosition()
    {
        if (tips.Count == 0)
            return;

        Vector3 cellCenterWorldPos = GridManager.grid.GetCellCenterWorld(cellPosition);
        // 使用精确的浮点数中心位置
        Vector3 targetPos = cellCenterWorldPos;
        if (DamageableObject is BaseCharacter character)
            targetPos += character.spawnOffset;
        targetPosition = targetPos;

        targetPosition = CalculateTargetPositionOffset(targetPosition);

        tips[0].transform.position = targetPosition;
        tips[0].SetActive(true);
    }

    protected virtual Vector3 CalculateTargetPositionOffset(Vector3 position)
    {
        return position;
    }

    public void Place(InputAction.CallbackContext _)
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
        }
        bool canPlace = PlaceCondition();
        if (canPlace)
        {
            PlaceByPlayer();
        }
        else
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.CannotDeployHere);
        }
    }

    protected virtual bool PlaceCondition() { return false; }

    protected virtual void PlaceByPlayer() { }

    protected virtual void ExecutePlaceTip()
    {
        // 如果有提示体则将提示体丢回对象池
        if (tips.Count != 0)
        {
            foreach (var tip in tips)
                GameEvents.OnReturnToPool(tip.name, tip);
        }
        tips.Clear();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public virtual void Cancel()
    {
        // 如果有提示体则将提示体丢回对象池
        if (tips.Count != 0)
        {
            foreach (var tip in tips)
                GameEvents.OnReturnToPool(tip.name, tip);
        }
        tips.Clear();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Cancel(InputAction.CallbackContext _) => Cancel();

    protected void SubscribeEvents()
    {
        InputManager.Instance.gameInput.PlaceableObj.Place.performed += Place;
        InputManager.Instance.gameInput.PlaceableObj.Cancel.performed += Cancel;
        InputManager.Instance.SwitchToPlaceableObj();
    }

    protected void UnSubscribeEvents()
    {
        InputManager.Instance.gameInput.PlaceableObj.Place.performed -= Place;
        InputManager.Instance.gameInput.PlaceableObj.Cancel.performed -= Cancel;
        InputManager.Instance.DisableAll();
    }

    public void ReturnToPool()
    {
        UnSubscribeEvents();
        spriteRenderer.color = Color.white;
        spriteRenderer.sortingOrder = 1;
        enabled = true;
    }
}