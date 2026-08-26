public class WheelBarrowMovement : PropMovement
{
    private void Awake()
    {
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed += ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed -= ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }
}
