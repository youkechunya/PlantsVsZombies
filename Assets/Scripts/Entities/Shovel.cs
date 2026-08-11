using UnityEngine;
using UnityEngine.InputSystem;

public class Shovel : Prop
{
    /// <summary>
    /// —Ùπ‚‘§÷∆ÃÂ
    /// </summary>
    [SerializeField] private GameObject sun;

    private void Awake()
    {
        InputManager.Instance.gameInput.Shovel.Remove.performed += Remove;
        InputManager.Instance.gameInput.Shovel.Cancel.performed += Cancel;
    }

    private void OnEnable()
    {
        InputManager.Instance.SwitchToShovel();
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.Shovel.Remove.performed -= Remove;
        InputManager.Instance.gameInput.Shovel.Cancel.performed -= Cancel;
    }

    protected void Remove(InputAction.CallbackContext ctx)
    {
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

            Util.SpawnSun(ObjectName.Sun, transform.position, currentFocusPlant.GetComponent<BasePlant>().unitValue / 2);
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
