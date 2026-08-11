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

    public void SwitchToSeed()
    {
        gameInput.Shovel.Disable();
        gameInput.WheelBarrow.Disable();
        gameInput.Seed.Enable();
    }

    public void SwitchToShovel()
    {
        gameInput.WheelBarrow.Disable();
        gameInput.Seed.Disable();
        gameInput.Shovel.Enable();
    }

    public void SwitchToWheelBarrow()
    {
        gameInput.Seed.Disable();
        gameInput.Shovel.Disable();
        gameInput.WheelBarrow.Enable();
    }

    public void DisableAll()
    {
        gameInput.Seed.Disable();
        gameInput.Shovel.Disable();
        gameInput.WheelBarrow.Disable();
    }
}
