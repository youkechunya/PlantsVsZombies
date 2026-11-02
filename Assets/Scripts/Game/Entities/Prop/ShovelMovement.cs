public class ShovelMovement : PropMovement
{
    private void Start()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed += ctx => OnSelectingProp(ctx, PropType.Shovel);
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.Shovel.performed -= ctx => OnSelectingProp(ctx, PropType.Shovel);
    }
}
