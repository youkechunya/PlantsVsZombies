using UnityEngine;
using UnityEngine.InputSystem;

public class Prop : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    /// <summary>
    /// 是否获取植物焦点
    /// </summary>
    [SerializeField] protected bool focus;
    /// <summary>
    /// 获取到焦点的物体
    /// </summary>`
    public DamageableObject currentFocusObject;

    [SerializeField] protected PropMovement propMovement;

    [SerializeField] protected LayerMask plantLayer;

    protected static readonly bool MobileMode = Application.isMobilePlatform;

    protected virtual void Update()
    {
        UpdateFocus();
    }

    private void UpdateFocus()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position, plantLayer);
        if (hit != null)
        {
            focus = true;

            if (!hit.TryGetComponent<DamageableObject>(out var damageableObject))
                return;

            if (damageableObject is BaseZombie)
                return;

            if (currentFocusObject != null && currentFocusObject != damageableObject)
            {
                currentFocusObject.RestoreLight();
            }

            currentFocusObject = damageableObject;

            if (damageableObject is BaseGroundPlant groundPlant)
            {
                BasePlant onTop = groundPlant.Plant;

                // 只认真正还挂在它上面的植物，防止 Plant 引用是残留的旧对象
                if (onTop != null && onTop.baseGroundPlant == groundPlant)
                    currentFocusObject = onTop;
            }

            currentFocusObject.UpdateLight(4f);
        }
        else
        {
            focus = false;

            if (currentFocusObject != null)
            {
                currentFocusObject.RestoreLight();
            }
        }
    }

    /// <summary>
    /// 输入回调用：先把道具挪到指针位置，再重算焦点
    /// </summary>
    public void RefreshFocus()
    {
        if (propMovement != null)
            propMovement.SnapToPointer();

        UpdateFocus();
    }

    protected void Cancel(InputAction.CallbackContext _) => CancelEvent();

    public virtual void CancelEvent()
    {
        if (propMovement == null)
            return;
        propMovement.Cancel();
        if (currentFocusObject != null)
            currentFocusObject.RestoreLight();
    }
}
