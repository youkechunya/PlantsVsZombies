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
        InputManager.Instance.gameInput.WateringCan.Watering.performed += Watering;
        InputManager.Instance.gameInput.WateringCan.Cancel.performed += Cancel;
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.WateringCan.Watering.performed -= Watering;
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
                    currentFocusObject.UpdateLight(1);
                    AudioManager.Instance.sfxPool.PlaySFX("watering");
                }
            }
            else if (currentFocusObject is BaseConstruction construction)
            {
                if (construction.repairingItem != null)
                {
                    construction.repairingItem.Cancel();
                }
                else
                {
                    GameObject wateringCanObj = ObjectPool.Instance.GetFromPool(wateringCan.name);
                    wateringCanObj.GetComponent<WateringCanItem>().Initialized(construction);
                    currentFocusObject.UpdateLight(1);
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
