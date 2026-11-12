using UnityEngine;
using UnityEngine.InputSystem;

public class Shovel : Prop
{
    /// <summary>
    /// 阳光预制体
    /// </summary>
    [SerializeField] private GameObject sun;

    private void OnEnable()
    {
        InputManager.Instance.SwitchToShovel();
    }

    private void Start()
    {
        InputAction use = InputManager.Instance.gameInput.Shovel.Remove;

        if (MobileMode)
        {
            use.started += OnUsePress;
            use.canceled += OnUseRelease;
        }
        else
        {
            use.performed += Remove;
        }

        InputManager.Instance.gameInput.Shovel.Cancel.performed += Cancel;
    }

    private void OnUsePress(InputAction.CallbackContext _)
    {
        propMovement.OnPressPreview();
    }

    private void OnUseRelease(InputAction.CallbackContext _)
    {
        if (propMovement != null && !propMovement.OnReleaseUse())
            return;

        Remove(default);
    }

    private void OnDestroy()
    {
        InputAction use = InputManager.Instance.gameInput.Shovel.Remove;

        if (MobileMode)
        {
            use.started -= OnUsePress;
            use.canceled -= OnUseRelease;
        }
        else
        {
            use.performed -= Remove;
        }

        InputManager.Instance.gameInput.Shovel.Cancel.performed -= Cancel;
    }

    protected void Remove(InputAction.CallbackContext ctx)
    {
        // 刷新聚焦
        RefreshFocus();

        if (focus && currentFocusObject != null)
        {
            BasePlant plant = currentFocusObject as BasePlant;

            if (plant is BaseGroundPlant groundPlant && groundPlant.Plant != null)
                plant = groundPlant.Plant;

            if (plant != null)
            {
                AudioManager.Instance.sfxPool.PlaySFX("plant2");
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitSold);
                Vector3Int cellPosition = plant.CellPosition;

                if (plant.baseGroundPlant != null)
                    plant.baseGroundPlant.RemoveFromBaseGroundPlant();

                plant.RemoveFromField();
                GridManager.Instance.UpdateGridAfterRemovePlant(plant, cellPosition);
                GameEvents.OnReturnToPool(plant.name, plant.gameObject);

                Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
                if (ladder != null)
                    ladder.RemoveLadder();

                float maxHealth = plant.maxHealth.GetValue();
                float remainHealth = plant.Health;
                float percent = remainHealth / maxHealth;
                Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, (int)(plant.cost / 2.0f * percent));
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
