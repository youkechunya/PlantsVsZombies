using UnityEngine;
using UnityEngine.InputSystem;

public class WateringCan : Prop
{
    [SerializeField] private GameObject wateringCan;

    private void OnEnable()
    {
        InputManager.Instance.SwitchToWateringCan();
    }

    private void Start()
    {
        InputAction use = InputManager.Instance.gameInput.WateringCan.Watering;

        if (MobileMode)
        {
            use.started += OnUsePress;
            use.canceled += OnUseRelease;
        }
        else
        {
            use.performed += Watering;
        }

        InputManager.Instance.gameInput.WateringCan.Cancel.performed += Cancel;
    }

    private void OnUsePress(InputAction.CallbackContext _)
    {
        propMovement.OnPressPreview();
    }

    private void OnUseRelease(InputAction.CallbackContext _)
    {
        if (propMovement != null && !propMovement.OnReleaseUse())
            return;

        Watering(default);
    }

    private void OnDestroy()
    {
        InputAction use = InputManager.Instance.gameInput.WateringCan.Watering;

        if (MobileMode)
        {
            use.started -= OnUsePress;
            use.canceled -= OnUseRelease;
        }
        else
        {
            use.performed -= Watering;
        }

        InputManager.Instance.gameInput.WateringCan.Cancel.performed -= Cancel;
    }

    private void Watering(InputAction.CallbackContext ctx)
    {
        if (focus && currentFocusObject != null)
        {
            if (currentFocusObject is BasePlant plant)
            {
                if (plant.wateringCan != null)
                {
                    plant.wateringCan.Cancel();
                }
                else
                {
                    GameObject wateringCanObj = ObjectPool.Instance.GetFromPool(wateringCan.name);
                    wateringCanObj.GetComponent<WateringCanItem>().Initialized(plant);
                    currentFocusObject.RestoreLight();
                    AudioManager.Instance.sfxPool.PlaySFX("watering");
                }
            }
        }
        CancelEvent();
    }

    public override void CancelEvent()
    {
        base.CancelEvent();
        focus = false;
        currentFocusObject = null;
    }
}
