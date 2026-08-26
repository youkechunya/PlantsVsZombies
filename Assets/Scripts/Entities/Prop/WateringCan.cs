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
        if (focus && currentFocusPlant != null && !currentFocusPlant.watering)
        {
            GameObject wateringCanObj = ObjectPool.Instance.GetFromPool(wateringCan.name);
            wateringCanObj.GetComponent<WateringCanItem>().Initialized(currentFocusPlant);
            currentFocusPlant.UpdateLight(1);
            AudioManager.Instance.sfxPool.PlaySFX("watering");

            focus = false;
            currentFocusPlant = null;
        }
        propMovement.Cancel();
    }

    public override void CancelEvent()
    {
        base.CancelEvent();
        focus = false;
        currentFocusPlant = null;
    }
}
