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
    /// 种子脚本
    /// </summary>
    protected Seed seed;

    /// <summary>
    /// 最大鼠标偏移位置（判断是否在屏幕内）
    /// </summary>
    protected const float MAX_POSITION_MAGNITUDE = 100f;

    /// <summary>
    /// 是否已经放置
    /// </summary>
    protected bool place;
    /// <summary>
    /// 是否已经放置成功
    /// </summary>
    public bool Placed => place;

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

    private Camera mainCamera;
    private Camera MainCamera
    {
        get
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
            return mainCamera;
        }
    }

    protected bool onRoof;

    protected FocusLines focusLines;

    protected static readonly bool MobileMode = Application.isMobilePlatform;

    /// <summary>
    /// 是否正按着（只在移动端会变 true）
    /// </summary>
    private bool pressing;

    protected int rowBase;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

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

        if (MobileMode && PointerInput.Pressed)
        {
            pressing = true;
            UpdatePointerState();
        }

        onRoof = LevelManager.Instance.levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].onRoof;

        if (MobileMode)
            focusLines = new FocusLines();
    }

    protected void InitializedTip()
    {
        // 从对象池中获取对应提示体
        GameObject tip = ObjectPool.Instance.GetFromPool(name.Replace("(Clone)", "").Trim());
        tip.GetComponentInChildren<SpriteRenderer>().sortingOrder = 0;
        tip.GetComponentInChildren<SpriteRenderer>().color = new Color(1, 1, 1, 168f / 255f);
        tip.GetComponent<BaseTip>().enabled = false;
        tips.Add(tip);
    }

    void Update()
    {
        // 如果已经种植则直接跳出
        if (place)
            return;

        if (MobileMode && pressing && !PointerInput.Pressed)
        {
            pressing = false;
            ReleasePlace();
            return;
        }

        // 获取鼠标的世界坐标
        mousePos = MainCamera.ScreenToWorldPoint(PointerInput.Position);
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
        cellPosition = GridManager.GetPreciseCell(MainCamera,mousePos);

        bool canPlace = TipShowableCondition();
        if (canPlace)
        {
            UpdateTipPosition();
        }
        else if (tips != null)
        {
            foreach (var tip in tips)
                tip.SetActive(false);
            focusLines?.Hide();
        }
    }

    protected virtual bool TipShowableCondition() { return true; }

    /// <summary>
    /// 更新当前 Tip 的位置
    /// </summary>
    protected virtual void UpdateTipPosition()
    {
        if (MobileMode)
            focusLines?.Show(cellPosition);

        if (tips.Count == 0)
            return;

        Vector3 cellCenterWorldPos = GridManager.GetCellCenterWorld(cellPosition);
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

        mousePos = MainCamera.ScreenToWorldPoint(PointerInput.Position);
        mousePos.z = 0;
        transform.position = mousePos;
        cellPosition = GridManager.GetPreciseCell(MainCamera, mousePos);

        // 检查植物是否在屏幕内（没有被移出屏幕）
        if (Mathf.Abs(transform.position.x) > MAX_POSITION_MAGNITUDE || Mathf.Abs(transform.position.y) > MAX_POSITION_MAGNITUDE)
        {
            Debug.LogWarning("植物位置异常，忽略放置");
            return;
        }

        if (cellPosition == Vector3Int.zero && transform.position != Vector3.zero)
        {
            Debug.LogWarning("格子坐标未更新，重新计算");
            cellPosition = GridManager.GetPreciseCell(MainCamera, mousePos);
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

    /// <summary>
    /// 用当前指针位置刷新世界坐标和格子坐标。
    /// 输入回调早于本帧 Update，必须自己刷一次。
    /// </summary>
    private void UpdatePointerState()
    {
        mousePos = MainCamera.ScreenToWorldPoint(PointerInput.Position);
        mousePos.z = 0;
        transform.position = mousePos;
        cellPosition = GridManager.GetPreciseCell(MainCamera, mousePos);
    }

    /// <summary>
    /// 移动端：按下，显示聚焦线
    /// </summary>
    private void OnPress(InputAction.CallbackContext _)
    {
        if (this == null || gameObject == null || !gameObject.activeInHierarchy)
            return;

        pressing = true;
        UpdatePointerState();
        focusLines?.Show(cellPosition);
    }

    private void ReleasePlace()
    {
        if (this == null || gameObject == null || !gameObject.activeInHierarchy)
            return;

        UpdatePointerState();

        if (Mathf.Abs(transform.position.x) > MAX_POSITION_MAGNITUDE ||
            Mathf.Abs(transform.position.y) > MAX_POSITION_MAGNITUDE)
        {
            focusLines?.Hide();
            return;
        }

        if (PlaceCondition())
        {
            PlaceByPlayer();
        }
        else
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.CannotDeployHere);
            focusLines?.Hide();
            Cancel();
        }
    }

    /// <summary>
    /// 移动端：松手，真正放置
    /// </summary>
    private void OnRelease(InputAction.CallbackContext _)
    {
        if (!pressing)
            return;

        pressing = false;
        ReleasePlace();
    }

    protected virtual bool PlaceCondition() { return false; }

    protected virtual void PlaceByPlayer()
    {
        if (MobileMode)
        {
            focusLines?.Dispose();
            focusLines = null;
        }
    }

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

    protected void SeedFinishSelected()
    {
        Seed current = seed;
        seed = null;

        if (current != null)
            current.FinishSelected();

        LevelManager.Instance.selectedSeed = false;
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
        if (MobileMode)
        {
            focusLines?.Dispose();
            focusLines = null;
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Cancel(InputAction.CallbackContext _) => Cancel();

    protected void SubscribeEvents()
    {
        if (MobileMode)
        {
            InputManager.Instance.gameInput.PlaceableObj.Place.started += OnPress;
            InputManager.Instance.gameInput.PlaceableObj.Place.canceled += OnRelease;
        }
        else
        {
            InputManager.Instance.gameInput.PlaceableObj.Place.performed += Place;
        }

        InputManager.Instance.gameInput.PlaceableObj.Cancel.performed += Cancel;
        InputManager.Instance.SwitchToPlaceableObj();
    }

    protected void UnSubscribeEvents()
    {
        if (MobileMode)
        {
            InputManager.Instance.gameInput.PlaceableObj.Place.started -= OnPress;
            InputManager.Instance.gameInput.PlaceableObj.Place.canceled -= OnRelease;
        }
        else
        {
            InputManager.Instance.gameInput.PlaceableObj.Place.performed -= Place;
        }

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
