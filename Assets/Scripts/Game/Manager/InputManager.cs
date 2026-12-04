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

    public InputState CurrentInputState {  get; private set; }

    public void SwitchToPlaceableObj()
    {
        DisableAll();
        gameInput.PlaceableObj.Enable();
        CurrentInputState = InputState.Place;
    }

    public void SwitchToShovel()
    {
        DisableAll();
        gameInput.Shovel.Enable();
        CurrentInputState = InputState.Shovel;
    }

    public void SwitchToWheelBarrow()
    {
        DisableAll();
        gameInput.WheelBarrow.Enable();
        CurrentInputState = InputState.WheelBarrow;
    }

    public void SwitchToWateringCan()
    {
        DisableAll();
        gameInput.WateringCan.Enable();
        CurrentInputState = InputState.WateringCan;
    }

    public void DisableAll()
    {
        gameInput.PlaceableObj.Disable();
        gameInput.Shovel.Disable();
        gameInput.WheelBarrow.Disable();
        gameInput.WateringCan.Disable();
        CurrentInputState = InputState.Default;
    }
}
