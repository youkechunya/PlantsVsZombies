using System.Collections.Generic;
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

            if (plant is BaseGroundPlant ground)
            {
                // 铲到底盘（睡莲/花盆）：整格的东西一起带走，避免上面的植物悬空
                RemoveCellPlants(ground, true);
            }
            else if (plant != null)
            {
                BaseGroundPlant groundPlant = plant.baseGroundPlant;

                // 精英睡莲：铲上面的植物时，睡莲和整格一起消失
                if (groundPlant is LilyPad && groundPlant.Elite)
                    RemoveCellPlants(groundPlant, false);
                else
                    ShovelPlant(plant, true);
            }
        }

        CancelEvent();
    }

    /// <summary>
    /// 铲掉格子里所有植物（主植物、叠种、底盘），避免垫底的植物消失后上面的植物悬空
    /// </summary>
    private void RemoveCellPlants(BaseGroundPlant ground, bool refund)
    {
        Vector3Int cellPosition = ground.CellPosition;

        List<BasePlant> plants = GridManager.Instance.GetAllPlantAtGround(cellPosition);

        if (plants != null)
        {
            foreach (var plant in plants)
            {
                if (plant == null || plant == ground)
                    continue;

                plant.baseGroundPlant = null;
                ShovelPlant(plant, false);
            }
        }

        ShovelPlant(ground, refund);
    }

    /// <summary>
    /// 铲掉单株植物
    /// </summary>
    private void ShovelPlant(BasePlant plant, bool refund)
    {
        if (plant == null || !plant.gameObject.activeInHierarchy)
            return;

        Vector3Int cellPosition = plant.CellPosition;

        // 断开和底盘的互相引用，否则睡莲的 Plant 会一直指着这株已经回池的植物
        if (plant.baseGroundPlant != null)
        {
            plant.baseGroundPlant.Plant = null;
            plant.baseGroundPlant = null;
        }

        AudioManager.Instance.sfxPool.PlaySFX("plant2");
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.UnitSold);

        plant.RemoveFromField();
        GridManager.Instance.UpdateGridAfterRemovePlant(plant, cellPosition);
        GameEvents.OnReturnToPool(plant.name, plant.gameObject);

        Ladder ladder = GridManager.Instance.GetLadder(cellPosition);
        if (ladder != null)
            ladder.RemoveLadder();

        if (!refund)
            return;

        float maxHealth = plant.maxHealth.GetValue();
        float remainHealth = plant.Health;
        float percent = maxHealth > 0f ? remainHealth / maxHealth : 0f;
        Util.SpawnSunOrBrain(ObjectName.Sun, transform.position, (int)(plant.cost / 2.0f * percent));
    }

    public override void CancelEvent()
    {
        base.CancelEvent();
        focus = false;
        currentFocusObject = null;
    }
}
