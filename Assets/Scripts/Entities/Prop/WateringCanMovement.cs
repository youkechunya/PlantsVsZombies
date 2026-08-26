public class WateringCanMovement : PropMovement
{
    private void Awake()
    {
        InputManager.Instance.gameInput.GamePlay.WateringCan.performed += ctx => OnSelectingProp(ctx, PropType.WateringCan);
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.WateringCan.performed -= ctx => OnSelectingProp(ctx, PropType.WateringCan);
    }
}
