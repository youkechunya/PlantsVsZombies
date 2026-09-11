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
    [SerializeField] protected DamageableObject currentFocusObject;

    [SerializeField] protected PropMovement propMovement;

    [SerializeField] protected LayerMask plantLayer;

    protected readonly int focusConstructionHash = Animator.StringToHash("FocusConstruction");

    protected virtual void Update()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position, plantLayer);
        if (hit != null)
        {
            focus = true;

            if (!hit.TryGetComponent<DamageableObject>(out var damageableObject))
                return;

            if (damageableObject is BaseZombie)
                return;

            if (animator != null)
            {
                if (damageableObject is BaseConstruction)
                    animator.SetBool(focusConstructionHash, true);
                else
                    animator.SetBool(focusConstructionHash, false);
            }

            if (currentFocusObject != null && currentFocusObject != damageableObject)
            {
                currentFocusObject.UpdateLight(1f);
            }

            currentFocusObject = damageableObject;

            if (damageableObject is BaseGroundPlant groundPlant)
            {
                if (groundPlant.Plant != null)
                    currentFocusObject = groundPlant.Plant;
            }

            currentFocusObject.UpdateLight(4f);
        }
        else
        {
            focus = false;

            if (animator != null)
                animator.SetBool(focusConstructionHash, false);

            if (currentFocusObject != null)
            {
                currentFocusObject.UpdateLight(1f);
            }
        }
    }

    protected void Cancel(InputAction.CallbackContext _) => CancelEvent();

    public virtual void CancelEvent()
    {
        if (propMovement == null)
            return;
        if (animator != null)
            animator.SetBool(focusConstructionHash, false);
        propMovement.Cancel();
        if (currentFocusObject != null)
            currentFocusObject.UpdateLight(1f);
    }
}
