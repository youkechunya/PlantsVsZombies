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
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
            if (currentFocusPlant.plantType.HasFlag(PlantType.IsBase))
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, currentFocusPlant.GetType());
            if (currentFocusPlant.plantType.HasFlag(PlantType.LilyPad))
                GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(LilyPad));
            if (currentFocusPlant.plantType.HasFlag(PlantType.Pot))
                GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition, typeof(Pot));
            if (currentFocusPlant.plantType.HasFlag(PlantType.Stackable))
                GridManager.Instance.RemoveStackableGrid(cellPosition, currentFocusPlant.GetType());
            if (currentFocusPlant.baseGroundPlant != null)
                currentFocusPlant.baseGroundPlant.RemoveFromBaseGroundPlant();
            if (currentFocusPlant.plantType.HasFlag(PlantType.BaseRequired))
            {
                LevelManager.Instance.RemoveOnlyOneUnit(currentFocusPlant.GetType());
            }
            if (currentFocusPlant is CobCannon)
                GridManager.Instance.UpdatePlantGrid(cellPosition + new Vector3Int(1, 0), false, null);
            GameEvents.OnReturnToPool(currentFocusPlant.name, currentFocusPlant.gameObject);

            Collider2D[] ladders = Physics2D.OverlapCircleAll(currentFocusPlant.transform.position, 0.1f, Util.LADDER_LAYER);
            foreach (Collider2D col in ladders)
            {
                if (col == null || col.gameObject == null)
                    continue;

                if (!col.TryGetComponent<Ladder>(out var ladder))
                    continue;

                if (ladder.active && ladder.affectedGround != null)
                {
                    ladder.RemoveLadder();
                }
                else
                {
                    if (!ladder.active)
                    {
                        Destroy(col.gameObject);
                    }
                }
            }

            Util.SpawnSun(ObjectManager.Instance.sun, transform.position, currentFocusPlant.GetComponent<BasePlant>().cost / 2);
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
