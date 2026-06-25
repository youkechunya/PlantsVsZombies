using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class BaseSkill : MonoBehaviour
{
    protected Seed seed;
    protected int cost;

    private Game gameInput;

    protected bool place;
    protected Vector3 mousePos;
    protected Camera mainCamera;

    public LayerMask playerLayer;
    public LayerMask enemyLayer;

    protected virtual void Awake()
    {
        mainCamera = Camera.main;
    }

    protected virtual void Update()
    {
        // 如果已经种植则直接跳出
        if (place)
            return;

        // 获取鼠标的世界坐标
        mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        // 更新当前位置
        transform.position = mousePos;
    }

    protected virtual void OnDisable()
    {
        if (gameInput != null)
        {
            UnSubscribeEvents();
            gameInput.GamePlay.Disable();
        }
        InputManager.gameInput.GamePlay.Shovel.performed -= Cancel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed -= Cancel;
    }

    public virtual void Initialized(Seed seed,int cost)
    {
        this.seed = seed;
        this.cost = cost;
        Initialized();
    }

    protected virtual void Initialized()
    {
        place = false;
        // 创建新的 InputAction
        gameInput ??= new Game();
        // 启用 InputAction
        gameInput.GamePlay.Enable();
        // 订阅事件
        SubscribeEvents();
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
        // 禁用 InputAction
        gameInput.GamePlay.Disable();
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

        AudioManager.Instance.adjutant.PlaySound("cancel");

        // 禁用 InputAction
        gameInput.GamePlay.Disable();
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }

    public void Cancel(InputAction.CallbackContext ctx) => Cancel();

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
