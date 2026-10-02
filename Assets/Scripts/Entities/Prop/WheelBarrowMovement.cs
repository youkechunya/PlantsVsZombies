public class WheelBarrowMovement : PropMovement
{
    private void Awake()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType != PropType.WheelBarrow)
            return;
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed += ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }

    private void OnDestroy()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType != PropType.WheelBarrow)
            return;
        InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed -= ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }
}
