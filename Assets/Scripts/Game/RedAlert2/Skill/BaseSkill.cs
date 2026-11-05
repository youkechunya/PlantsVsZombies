using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class BaseSkill : MonoBehaviour
{
    protected Seed seed;
    protected int cost;

    protected bool place;
    protected Vector3 mousePos;
    protected Camera mainCamera;

    public LayerMask playerLayer;
    public LayerMask enemyLayer;

    private static readonly bool MobileMode = Application.isMobilePlatform;

    protected virtual void Awake()
    {
        mainCamera = Camera.main;
    }

    protected virtual void Update()
    {
        // 如果已经种植则直接跳出
        if (place)
            return;

        MoveTip(default);
    }

    protected virtual void OnDisable()
    {
        UnSubscribeEvents();
        InputManager.Instance.gameInput.GamePlay.Shovel.performed -= Cancel;
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed -= Cancel;
    }

    public virtual void Initialized(Seed seed, int cost)
    {
        this.seed = seed;
        this.cost = cost;
        Initialized();
    }

    protected virtual void Initialized()
    {
        place = false;
        // 订阅事件
        SubscribeEvents();
    }

    public void MoveTip(InputAction.CallbackContext _)
    {
        // 获取鼠标的世界坐标
        mousePos = mainCamera.ScreenToWorldPoint(PointerInput.Position);
        mousePos.z = 0;
        // 更新当前位置
        transform.position = mousePos;
    }

    /// <summary>
    /// 手机：按下只是把目标挪到手指下，不释放技能
    /// </summary>
    private void OnPress(InputAction.CallbackContext ctx)
    {
        MoveTip(ctx);
    }

    /// <summary>
    /// 手机：松手才真正释放
    /// </summary>
    private void OnRelease(InputAction.CallbackContext ctx)
    {
        Place(ctx);
    }

    public virtual void Place(InputAction.CallbackContext ctx)
    {
        if (seed != null)
        {
            // 更新种子脚本中生成植物的参数
            seed.isSpawning = false;
            // 使种子开始冷却
            seed.StartCooldown();
            seed.FinishSelected();
        }
        place = true;
        // 取消订阅事件
        UnSubscribeEvents();
        LevelManager.Instance.selectedSeed = false;
        SkillAction();
        SunManager.Instance.Sun -= cost;
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    protected virtual void SkillAction()
    {

    }

    protected virtual void Cancel()
    {
        // 恢复子图像层级
        if (TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Character";
        if (seed != null)
        {
            // 更新种子脚本
            seed.FinishSelected();
            seed = null;
        }

        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Cancel);

        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Cancel(InputAction.CallbackContext ctx) => Cancel();

    private void SubscribeEvents()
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

    private void UnSubscribeEvents()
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
}
