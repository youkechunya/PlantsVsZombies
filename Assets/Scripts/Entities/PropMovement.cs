using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PropMovement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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

    private Game gameInput;

    private bool cooldowning;
    private float cooldownDuration;
    [SerializeField] private Image cooldownMask;

    private void Awake()
    {
        gameInput = new Game();
        gameInput.Enable();
        gameInput.GamePlay.SelectingProp.performed += Selected;
        gameInput.GamePlay.Cancel.performed += Cancel;
    }

    private void OnEnable()
    {
        prop = GetComponentInChildren<Prop>();
        if (prop != null)
            prop.enabled = false;
        Subscribe();

        cooldownDuration = DifficultManager.WheelbarrowCooldown;

        GameEvents.OnGamePause += UnSubscribe;
        GameEvents.OnGameUnPause += Subscribe;
        GameEvents.OnGameOver += UnSubscribe;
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

    private void OnDisable()
    {
        UnSubscribe();
        GameEvents.OnGamePause -= UnSubscribe;
        GameEvents.OnGameUnPause -= Subscribe;
        GameEvents.OnGameOver -= UnSubscribe;
    }

    private void Subscribe()
    {
        if (InputManager.gameInput == null) return;

        InputManager.gameInput.GamePlay.Shovel.performed += OnSelectingShovel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed += OnSelectingWheelBarrow;
    }

    private void UnSubscribe()
    {
        if (InputManager.gameInput == null) return;

        InputManager.gameInput.GamePlay.Shovel.performed -= OnSelectingShovel;
        InputManager.gameInput.GamePlay.WheelBarrow.performed -= OnSelectingWheelBarrow;
    }

    /// <summary>
    /// 左键选中
    /// </summary>
    /// <param name="ctx"></param>
    private void Selected(InputAction.CallbackContext ctx)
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
        if (prop != null)
            prop.CancelEvent();

        CancelSelect();
    }

    private void Cancel(InputAction.CallbackContext ctx) => Cancel();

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

            if (prop is Shovel shovel)
            {
                shovel.CancelEvent();
            }
            else if (prop is WheelBarrow wheelBarrow)
            {
                wheelBarrow.CancelEvent();
            }

            if (LevelManager.Instance.selectedSeed)
            {
                Seed activeSeed = FindObjectOfType<Seed>();
                if (activeSeed != null && activeSeed.isSpawning)
                {
                    activeSeed.FinishSelected();
                }
            }
            if (gameObject != null && gameObject.activeInHierarchy)
            {
                StartCoroutine(DelaySubscribe());
            }
        }
    }

    private IEnumerator DelaySubscribe()
    {
        yield return new WaitForSeconds(0.1f);
        if (this != null && gameObject != null && gameInput != null)
        {
            gameInput.GamePlay.SelectingProp.performed += Selected;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (this != null && gameObject != null)
            mouseFocus = true;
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
            prop.clickCount = 1;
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

            if (gameInput != null)
                gameInput.GamePlay.SelectingProp.performed -= Selected;
        }
        catch (System.NullReferenceException e)
        {
            Debug.LogError($"ActivateProp失败: {e.Message}\n对象: {gameObject?.name}");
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
        InputManager.gameInput.GamePlay.WheelBarrow.performed -= OnSelectingWheelBarrow;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            cooldownMask.fillAmount = timer / cooldownDuration;
            yield return null;
        }
        cooldowning = false;
        InputManager.gameInput.GamePlay.WheelBarrow.performed += OnSelectingWheelBarrow;
    }

}
