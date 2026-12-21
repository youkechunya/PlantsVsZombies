using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PropMovement : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public PropType propType;

    public Transform bankPosition;

    public bool select;
    private bool mouseFocus;

    [SerializeField] private Vector2 offset;
    private Vector2 updatedOffset;
    [SerializeField] private Prop prop;

    private bool cooldowning;
    private float cooldownDuration;
    private float cooldownRemain;
    public float CooldownRemain => cooldownRemain;
    public void StartCooldown() => cooldownRemain = cooldownDuration;
    [SerializeField] private Image cooldownMask;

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

    protected FocusLines focusLines;

    private static readonly bool MobileMode = Application.isMobilePlatform;

    public bool Pressing { get; private set; }

    protected bool onRoof;

    private void OnEnable()
    {
        prop = GetComponentInChildren<Prop>();
        if (prop != null)
            prop.enabled = false;

        if (MobileMode)
            focusLines = new FocusLines();

        if (LevelRecorder.Instance != null)
            onRoof = LevelManager.Instance.levelConfig.mapConfig.maps[LevelRecorder.Instance.CurrentMap].onRoof;
    }

    public void Initialized()
    {
        cooldownDuration = DifficultManager.Instance.GetCurrentDifficultConfig().wheelbarrowCooldown;
    }

    private void Update()
    {
        if (!LevelManager.Instance.IsStart)
            return;

        SnapToPointer();
        UpdateCooldown();

        if (!MobileMode)
            return;

        if (!select)
        {
            focusLines?.Hide();
            return;
        }

        if (onRoof)
        {
            if (transform.position.x < 1.33f)
                GridManager.Instance.RoofLeftGrid(LevelRecorder.Instance.CurrentMap);
            else
                GridManager.Instance.RoofRightGrid(LevelRecorder.Instance.CurrentMap);
        }
        RefreshFocusPreview();
    }

    private void UpdateCooldown()
    {
        if (cooldownMask == null)
            return;
        cooldowning = true;
        if (cooldownRemain > 0)
        {
            cooldownRemain -= Time.deltaTime;
            cooldownRemain = Mathf.Max(cooldownRemain, 0f);
            cooldownMask.fillAmount = cooldownRemain / cooldownDuration;
            return;
        }
        cooldowning = false;
        cooldownRemain = 0f;
        cooldownMask.fillAmount = 0f;
    }

    private void RefreshFocusPreview()
    {
        Vector3 pointerWorld = MainCamera.ScreenToWorldPoint(PointerInput.Position);
        pointerWorld.z = 0;

        Vector3Int focusCell = GridManager.GetPreciseCell(MainCamera, pointerWorld);

        if (!GridManager.Instance.CheckLegalGrid(focusCell))
        {
            focusLines?.Hide();
            return;
        }

        focusLines?.Show(focusCell);
    }

    private void OnDisable()
    {
        focusLines?.Dispose();
        focusLines = null;
    }

    /// <summary>
    /// 立刻把道具挪到当前指针位置。
    /// 输入回调和 Update 的顺序不确定，回调里要手动调一次。
    /// </summary>
    public void SnapToPointer()
    {
        if (!select || this == null || gameObject == null)
            return;

        UpdateOffset();
        Vector3 mousePosition = PointerInput.Position + updatedOffset;
        Vector3 targetPos = MainCamera.ScreenToWorldPoint(mousePosition);
        targetPos.z = 0;
        transform.position = targetPos;
    }

    /// <summary>
    /// 左键选中
    /// </summary>
    private void Selected()
    {
        if (this == null || gameObject == null || cooldowning) return;

        if (!mouseFocus)
            return;
        if (LevelManager.Instance.selectedSeed)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.sfxPool.PlaySFX("buzzer");
            return;
        }
        if (select)
        {
            CancelSelect();
            return;
        }
        ActivateProp();
    }

    public void Cancel()
    {
        CancelSelect();
    }

    private void CancelSelect()
    {
        if (this == null || gameObject == null) return;
        if (prop != null)
        {
            prop.enabled = false;
            select = false;
            if (gameObject != null)
            {
                try
                {
                    tag = "Button";
                }
                catch (System.NullReferenceException)
                {
                    Debug.LogWarning("对象已被销毁，无法设置tag");
                    return;
                }
            }
            if (bankPosition != null)
                transform.position = bankPosition.position;

            if (LevelManager.Instance != null)
                LevelManager.Instance.selectedProp = false;

            if (LevelManager.Instance.selectedSeed)
            {
                Seed activeSeed = FindObjectOfType<Seed>();
                if (activeSeed != null && activeSeed.isSpawning)
                {
                    activeSeed.FinishSelected();
                }
            }
            InputManager.Instance.DisableAll();
            focusLines?.Hide();
            SetIconRaycast(true);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (this != null && gameObject != null)
            mouseFocus = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cooldowning)
            return;

        if (select)
            return;

        Selected();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (this != null && gameObject != null)
            mouseFocus = false;
    }

    /// <summary>
    /// 快捷键选中
    /// </summary>
    protected void OnSelectingProp(InputAction.CallbackContext _, PropType targetType)
    {
        if (this == null || gameObject == null) return;
        if (!LevelManager.Instance.IsStart) return;
        if (LevelManager.Instance.selectedSeed) return;
        if (LevelManager.Instance.selectedProp) return;

        if (propType == targetType)
        {
            // 手推车特殊处理冷却
            if (targetType == PropType.WheelBarrow && cooldowning)
                return;

            ActivateProp();
        }
        else
        {
            Cancel();
        }
    }

    private void ActivateProp()
    {
        if (this == null || gameObject == null)
        {
            Debug.LogWarning("试图激活已销毁的Prop");
            return;
        }

        try
        {
            select = true;

            if (gameObject != null)
            {
                tag = "Untagged";
            }
            else
            {
                Debug.LogError("gameObject为null，无法设置tag");
                return;
            }

            if (AudioManager.Instance != null)
                AudioManager.Instance.sfxPool.PlaySFX("shovel");

            LevelManager.Instance.selectedProp = true;

            if (prop != null)
                prop.enabled = true;
            SetIconRaycast(false);
        }
        catch (System.NullReferenceException e)
        {
            Debug.LogError($"ActivateProp失败: {e.Message}\n对象: {gameObject.name}");
        }
    }

    /// <summary>
    /// 屏幕适配
    /// </summary>
    private void UpdateOffset()
    {
        updatedOffset.x = Screen.width / 1920f * offset.x;
        updatedOffset.y = Screen.height / 1080f * offset.y;
    }

    public void RestoreCooldown(float remain)
    {
        if (remain <= 0f)
            return;

        if (cooldownDuration <= 0f)
            cooldownDuration = DifficultManager.Instance.GetCurrentDifficultConfig().wheelbarrowCooldown;

        cooldownRemain = remain;
    }

    /// <summary>
    /// 移动端：按下刷新位置并显示聚焦线
    /// </summary>
    public void OnPressPreview()
    {
        if (!select)
            return;

        Pressing = true;
        SnapToPointer();
        RefreshFocusPreview();
    }

    /// <summary>
    /// 移动端：松开返回是否该执行真正的使用动作
    /// </summary>
    public bool OnReleaseUse()
    {
        if (!Pressing)
            return false;

        Pressing = false;
        SnapToPointer();
        return select;
    }

    private void SetIconRaycast(bool value)
    {
        foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = value;
    }
}
