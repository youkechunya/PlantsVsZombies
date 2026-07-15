using UnityEngine;
using UnityEngine.InputSystem;

public class Shovel : Prop
{
    /// <summary>
    /// —Ùπ‚‘§÷∆ÃÂ
    /// </summary>
    [SerializeField] private GameObject sun;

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
            if (currentFocusPlant.baseGroundPlant != null)
            {
                currentFocusPlant.baseGroundPlant.RemoveFromBaseGroundPlant();
            }
            GridManager.Instance.UpdateGridAfterRemove(currentFocusPlant, cellPosition);
            GameEvents.OnReturnToPool(currentFocusPlant.name, currentFocusPlant.gameObject);

            Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
            if (ladder != null)
            {
                ladder.RemoveLadder();
            }

            Util.SpawnSun(ObjectManager.Instance.sun, transform.position, currentFocusPlant.GetComponent<BasePlant>().unitValue / 2);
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
