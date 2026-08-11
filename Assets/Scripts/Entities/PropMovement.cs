using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PropMovement : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public enum PropType
    {
        Shovel,
        WheelBarrow
    }

    public PropType propType;

    public Transform bankPosition;

    public bool select;
    private bool mouseFocus;

    [SerializeField] private Vector3 offset;
    private Vector3 updatedOffset;
    [SerializeField] private Prop prop;

    private bool cooldowning;
    private float cooldownDuration;
    [SerializeField] private Image cooldownMask;

    private void Awake()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed += OnSelectingShovel;
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed += OnSelectingWheelBarrow;
    }

    private void OnEnable()
    {
        prop = GetComponentInChildren<Prop>();
        if (prop != null)
            prop.enabled = false;

        cooldownDuration = DifficultManager.WheelbarrowCooldown;
    }

    private void Update()
    {
        if (select && this != null && gameObject != null)
        {
            UpdateOffset();
            Vector3 mousePosition = Input.mousePosition + updatedOffset;
            Vector3 targetPos = Camera.main.ScreenToWorldPoint(mousePosition);
            targetPos.z = 0;
            transform.position = targetPos;
        }
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed += OnSelectingShovel;
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed += OnSelectingWheelBarrow;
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

        if (LevelManager.Instance != null)
            LevelManager.Instance.selectedProp = true;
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
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (this != null && gameObject != null)
            mouseFocus = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!cooldowning)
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
    /// <param name="ctx"></param>
    private void OnSelectingShovel(InputAction.CallbackContext ctx)
    {
        if (this == null || gameObject == null) return;

        if (LevelManager.Instance.selectedSeed)
            return;

        if (propType == PropType.Shovel)
        {
            ActivateProp();
        }
        else
        {
            Cancel();
        }
    }

    /// <summary>
    /// 快捷键选中
    /// </summary>
    /// <param name="ctx"></param>
    private void OnSelectingWheelBarrow(InputAction.CallbackContext ctx)
    {
        if (this == null || gameObject == null) return;

        if (LevelManager.Instance.selectedSeed)
            return;

        if (propType == PropType.WheelBarrow)
        {
            if (cooldowning)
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

            if (prop != null)
                prop.enabled = true;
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
        updatedOffset.x = Screen.width / 1980f * offset.x;
        updatedOffset.y = Screen.height / 1080f * offset.y;
        updatedOffset.z = 0;
    }


    public IEnumerator Cooldown()
    {
        float timer = cooldownDuration;
        cooldowning = true;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            cooldownMask.fillAmount = timer / cooldownDuration;
            yield return null;
        }
        cooldowning = false;
    }
}
