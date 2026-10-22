using UnityEngine;

[DefaultExecutionOrder(-100)]
public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        gameInput = new Game();
        gameInput.GamePlay.Enable();
    }

    public Game gameInput;

    public void SwitchToPlaceableObj()
    {
        DisableAll();
        gameInput.PlaceableObj.Enable();
    }

    public void SwitchToShovel()
    {
        DisableAll();
        gameInput.Shovel.Enable();
    }

    public void SwitchToWheelBarrow()
    {
        DisableAll();
        gameInput.WheelBarrow.Enable();
    }

    public void SwitchToWateringCan()
    {
        DisableAll();
        gameInput.WateringCan.Enable();
    }

    public void DisableAll()
    {
        gameInput.PlaceableObj.Disable();
        gameInput.Shovel.Disable();
        gameInput.WheelBarrow.Disable();
        gameInput.WateringCan.Disable();
    }
}
