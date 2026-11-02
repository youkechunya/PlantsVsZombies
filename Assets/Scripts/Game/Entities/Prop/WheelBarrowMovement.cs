public class WheelBarrowMovement : PropMovement
{
    private void Start()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType == PropType.WheelBarrow ||
            GlobalManager.Instance.currentLevelPackage.propType == PropType.Shovel)
            InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed += ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }

    private void OnDestroy()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType == PropType.WheelBarrow ||
            GlobalManager.Instance.currentLevelPackage.propType == PropType.Shovel)
            InputManager.Instance.gameInput.GamePlay.WheelBarrow.performed -= ctx => OnSelectingProp(ctx, PropType.WheelBarrow);
    }
}
