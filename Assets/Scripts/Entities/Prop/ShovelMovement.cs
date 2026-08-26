public class ShovelMovement : PropMovement
{
    private void Awake()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed += ctx => OnSelectingProp(ctx, PropType.Shovel);
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed -= ctx => OnSelectingProp(ctx, PropType.Shovel);
    }
}
