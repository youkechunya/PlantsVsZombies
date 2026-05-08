using UnityEngine;
using UnityEngine.InputSystem;

public class Shovel : Prop
{
    private void OnEnable()
    {
        gameInput.GamePlay.UsingShovel.performed += Remove;
        clickCount = 0;
    }

    private void OnDisable()
    {
        gameInput.GamePlay.UsingShovel.performed -= Remove;
    }

    protected void Remove(InputAction.CallbackContext ctx)
    {
        if (clickCount == 0)
        {
            clickCount = 1;
            return;
        }

        if (!focus || currentFocusPlant == null)
        {
            propMovement.Cancel();
        }
        else
        {
            LevelManager.Instance.selectedProp = false;
            AudioManager.Instance.sfxPool.PlaySFX("plant2");
            Vector3Int cellPosition = currentFocusPlant.cellPosition;
            GridManager.Instance.UpdatePlantGrid(cellPosition, 1, null);
            if (currentFocusPlant.GetComponent<BeforePlace>().lilyPad)
                GridManager.Instance.UpdatePoolGrid(cellPosition, 0);
            if (currentFocusPlant.lilyPad != null)
                currentFocusPlant.lilyPad.RemoveFromLilyPad();
            GameEvents.OnReturnToPool(currentFocusPlant.name, currentFocusPlant.gameObject);

            propMovement.Cancel();

            focus = false;
            currentFocusPlant = null;
        }
    }

    public override void CancelEvent()
    {
        base.CancelEvent();
        focus = false;
        currentFocusPlant = null;
    }
}
