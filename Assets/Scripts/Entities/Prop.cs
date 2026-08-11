using UnityEngine;
using UnityEngine.InputSystem;

public class Prop : MonoBehaviour
{
    /// <summary>
    /// 是否获取植物焦点
    /// </summary>
    [SerializeField] protected bool focus;
    /// <summary>
    /// 获取到焦点的物体
    /// </summary>
    [SerializeField] protected BasePlant currentFocusPlant;

    [SerializeField] protected PropMovement propMovement;

    [SerializeField] protected LayerMask plantLayer;

    protected virtual void Update()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position, plantLayer);
        if (hit != null)
        {
            focus = true;

            if (!hit.TryGetComponent<BasePlant>(out var plant))
                return;

            if (currentFocusPlant != null && currentFocusPlant != plant)
            {
                currentFocusPlant.UpdateLight(1f);
            }

            currentFocusPlant = plant;

            if (plant is BaseGroundPlant groundPlant)
            {
                if (groundPlant.Plant != null)
                    currentFocusPlant = groundPlant.Plant;
            }

            currentFocusPlant.UpdateLight(4f);
        }
        else
        {
            focus = false;

            if (currentFocusPlant != null)
            {
                currentFocusPlant.UpdateLight(1f);
            }
        }
    }

    protected void Cancel(InputAction.CallbackContext ctx) => CancelEvent();

    public virtual void CancelEvent()
    {
        propMovement.Cancel();
        if (currentFocusPlant != null)
            currentFocusPlant.UpdateLight(1f);
        LevelManager.Instance.selectedProp = false;
        InputManager.Instance.DisableAll();
    }
}
