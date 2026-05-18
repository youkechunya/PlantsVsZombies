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
            BeforePlace plantType = currentFocusPlant.GetComponent<BeforePlace>();
            if (plantType.isBase)
                GridManager.Instance.RemoveBasePlantGrid(cellPosition, currentFocusPlant.GetType());
            if (plantType.lilyPad)
                GridManager.Instance.UpdatePoolGrid(cellPosition, 0);
            if (plantType.stackable)
                GridManager.Instance.RemoveStackableGrid(cellPosition, currentFocusPlant.GetType());
            if (currentFocusPlant.lilyPad != null)
                currentFocusPlant.lilyPad.RemoveFromLilyPad();
            if (currentFocusPlant.beforePlaceScript.baseRequired)
            {
                LevelManager.Instance.RemoveOnlyOneUnit(currentFocusPlant.GetType());
            }
            GameEvents.OnReturnToPool(currentFocusPlant.name, currentFocusPlant.gameObject);

            // 获取阳光
            GameObject sun = ObjectPool.Instance.GetFromPool(this.sun.name);
            sun.transform.position = transform.position;
            // 随机偏移
            float xOffset = Random.Range(-0.75f, 0.75f);
            sun.GetComponent<Sun>().SunValue = currentFocusPlant.GetComponent<BasePlant>().cost / 2;
            sun.GetComponent<Sun>().StartSpawn(transform.position, new Vector2(transform.position.x + xOffset, transform.position.y));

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
