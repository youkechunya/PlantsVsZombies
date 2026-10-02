public class WateringCanMovement : PropMovement
{
    private void Awake()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType != PropType.WateringCan)
            return;
        InputManager.Instance.gameInput.GamePlay.WateringCan.performed += ctx => OnSelectingProp(ctx, PropType.WateringCan);
    }

    private void OnDestroy()
    {
        if (GlobalManager.Instance.currentLevelPackage.propType != PropType.WateringCan)
            return;
        InputManager.Instance.gameInput.GamePlay.WateringCan.performed -= ctx => OnSelectingProp(ctx, PropType.WateringCan);
    }
}
