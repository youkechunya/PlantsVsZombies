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
        InputManager.Instance.SwitchToShovel();
    }

    private void Start()
    {
        InputManager.Instance.gameInput.Shovel.Remove.performed += Remove;
        InputManager.Instance.gameInput.Shovel.Cancel.performed += Cancel;
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.Shovel.Remove.performed -= Remove;
        InputManager.Instance.gameInput.Shovel.Cancel.performed -= Cancel;
    }

    protected void Remove(InputAction.CallbackContext ctx)
    {
        if (focus && currentFocusObject != null)
        {
            if (currentFocusObject is BasePlant plant)
            {
                AudioManager.Instance.sfxPool.PlaySFX("plant2");
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitSold);
                Vector3Int cellPosition = plant.CellPosition;
                if (plant.baseGroundPlant != null)
                {
                    plant.baseGroundPlant.RemoveFromBaseGroundPlant();
                }
                GridManager.Instance.UpdateGridAfterRemovePlant(plant, cellPosition);
                GameEvents.OnReturnToPool(plant.name, plant.gameObject);

                Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
                if (ladder != null)
                {
                    ladder.RemoveLadder();
                }

                Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, plant.cost / 2);
            }
        }
        CancelEvent();
    }

    public override void CancelEvent()
    {
        base.CancelEvent();
        focus = false;
        currentFocusObject = null;
    }
}
