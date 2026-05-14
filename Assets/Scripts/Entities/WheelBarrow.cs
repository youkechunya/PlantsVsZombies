using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class WheelBarrow : Prop
{
    private BeforePlace beforePlace;
    /// <summary>
    /// 当前拾取的植物
    /// </summary>
    [SerializeField] private BasePlant currentPlant;
    private Vector3 originScale;
    GameObject tip;

    private Vector3 mousePos;
    [SerializeField] private Vector3Int cellPosition;
    Vector3 targetPosition;

    /// <summary>
    /// 是否拾取了植物
    /// </summary>
    [SerializeField] private bool isPick;

    private int totalRow;
    private Vector2 xRange;
    private Vector2 yRange;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get => levelConfig;
        set
        {
            levelConfig = value;
            switch (levelConfig.mapType)
            {
                case MapType.FrontyardDay:
                case MapType.FrontyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 1);
                    totalRow = 5;
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 2);
                    totalRow = 6;
                    break;
                case MapType.Roof:
                    break;
            }
        }
    }

    [SerializeField] private Transform objectPool;

    private string beforeTag;

    protected void OnEnable()
    {
        gameInput.GamePlay.PickPlant.performed += Pick;
        gameInput.GamePlay.PlacePlant.performed += Place;
    }

    protected override void Update()
    {
        base.Update();
        if (!propMovement.select)
        {
            if (tip != null)
                tip.SetActive(false);
            return;
        }

        UpdateCellPosition();
        bool flowControl = CheckPlacement();
        if (!flowControl)
            return;
    }

    private bool CheckPlacement()
    {
        if (currentPlant == null)
            return false;

        if (!currentPlant.gameObject.activeInHierarchy)
        {
            PlantDeadOnWheelBarrow();
            return false;
        }

        bool showableTip;
        if (beforePlace.stackable)
        {
            showableTip = GridManager.Instance.CheckStackableGridPlaceable(cellPosition, currentPlant.GetType());
        }
        else
        {
            showableTip = GridManager.Instance.CheckGridPlaceable(cellPosition);
        }
        if (showableTip)
        {
            GetTip();
        }
        else if (tip != null)
        {
            tip.SetActive(false);
        }

        return true;
    }

    private void UpdateCellPosition()
    {
        // 获取鼠标的世界坐标
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        // 获取当前位置的格子坐标
        cellPosition = GridManager.grid.WorldToCell(mousePos);
        cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
        cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);
    }

    private void GetTip()
    {
        if (tip == null)
            return;

        targetPosition = GridManager.grid.GetCellCenterWorld(cellPosition);
        targetPosition.y += beforePlace.offset;
        tip.SetActive(true);
        tip.transform.position = targetPosition;
    }


    private void OnDisable()
    {
        cellPosition = new Vector3Int(99, 99);
        gameInput.GamePlay.PickPlant.performed -= Pick;
        gameInput.GamePlay.PlacePlant.performed -= Place;
    }

    void Pick(InputAction.CallbackContext ctx)
    {
        if (!focus || isPick || currentFocusPlant == null ||
            currentFocusPlant.beforePlaceScript == null ||
            !currentFocusPlant.gameObject.activeInHierarchy)
        {
            propMovement.Cancel();
            return;
        }

        if (currentFocusPlant.beforePlaceScript.gravebuster
            || currentFocusPlant.beforePlaceScript.lilyPad
            || currentFocusPlant.beforePlaceScript.aquatic)
        {
            propMovement.Cancel();
            return;
        }

        if (!currentFocusPlant.movable)
        {
            propMovement.Cancel();
            return;
        }

        AudioManager.Instance.sfxPool.PlaySFX("plant2");

        currentPlant = currentFocusPlant;
        beforePlace = currentPlant.GetComponent<BeforePlace>();
        if (beforePlace.stackable)
            GridManager.Instance.RemoveStackableGrid(currentPlant.cellPosition, currentPlant.GetType());
        else
            GridManager.Instance.UpdatePlantGrid(currentPlant.cellPosition, 1, null);

        if (beforePlace.isBase)
            GridManager.Instance.RemoveBasePlantGrid(cellPosition);

        currentPlant.Pause = true;
        beforeTag = currentPlant.tag;
        currentPlant.tag = "AbsoluteImmunity";

        // 设置为无敌状态
        originScale = currentPlant.transform.localScale;
        currentPlant.transform.localScale = originScale / 2;
        if (currentPlant.TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Tip";
        currentPlant.transform.position = propMovement.bankPosition.position + new Vector3(0.1f, 0.24f);

        currentPlant.transform.SetParent(objectPool);

        currentPlant.OnPlantDeadOnWheelBarrow += PlantDeadOnWheelBarrow;

        if (currentPlant.lilyPad != null)
        {
            currentPlant.lilyPad.RemoveFromLilyPad();
        }
        isPick = true;
        propMovement.Cancel();

        tip = ObjectPool.Instance.GetFromPool(currentPlant.name.Replace("(Clone)", "").Trim() + "Tip");
        if (tip == null)
        {
            Debug.LogError($"无法从对象池获取Tip: {currentPlant.name}Tip");
            // 清理已执行的操作
            currentPlant.Pause = false;
            currentPlant.tag = beforeTag;
            currentPlant = null;
            isPick = false;
            propMovement.Cancel();
            return;
        }
        tip.SetActive(false);
    }

    void Place(InputAction.CallbackContext ctx)
    {
        if (currentPlant == null || tip == null || !isPick || !GridManager.Instance.CheckLegalGrid(cellPosition))
            return;

        PlaceEvent();
    }

    private void PlaceEvent()
    {
        if (beforePlace.stackable && GridManager.Instance.CheckStackableGridPlaceable(cellPosition, currentPlant.GetType()))
        {
            Place();
            return;
        }
        else if (GridManager.Instance.CheckIsPool(cellPosition) && !beforePlace.cannotPlaceOnLilyPad && GridManager.Instance.CheckGridPlaceable(cellPosition))
        {
            Place();
            return;
        }
        // 如果当前格子没有植物
        else if (GridManager.Instance.CheckGridPlaceable(cellPosition))
        {
            Place();
            return;
        }
        AudioManager.Instance.adjutant.PlaySound("unableplace");
        AudioManager.Instance.sfxPool.PlaySFX("buzzer");
    }

    private void Place()
    {
        // 更新当前格子信息
        if (beforePlace.stackable)
        {
            GridManager.Instance.AddStackableGrid(cellPosition, currentPlant.GetType(), currentPlant);
        }
        else
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, 0, currentPlant);
        }
        // 将当前格子赋给 BasePlant 脚本
        currentPlant.cellPosition = cellPosition;
        if (GridManager.Instance.CheckIsPool(cellPosition))
        {
            targetPosition.y += beforePlace.backyardOffset;
            GameObject water = ParticlePool.Instance.GetFromPool("Water");
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            water.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant_water");

            // 如果当前格存在漂浮物
            if (GridManager.Instance.CheckFloatExist(cellPosition))
            {
                // 设置为父物体
                currentPlant.transform.SetParent(GridManager.Instance.GetFloatObj(cellPosition).transform);
            }
            else
            {
                GameObject floatObj = new();
                floatObj.transform.position = cellPosition;
                floatObj.AddComponent<FloatOnPool>();
                currentPlant.transform.SetParent(floatObj.transform);
                GridManager.Instance.UpdateFloatGrid(cellPosition, floatObj);
            }
            if (!beforePlace.lilyPad)
            {
                LilyPad pad = GridManager.Instance.GetLilyPad(cellPosition);
                if (pad != null)
                {
                    pad.plant = currentPlant;
                    currentPlant.lilyPad = pad;
                }
            }
        }
        else
        {
            // 获取种植土特效
            GameObject dirt = ParticlePool.Instance.GetFromPool("Dirt");
            // 获取种植土特效的位置
            Vector3 ground = targetPosition;
            ground.y -= 0.3f;
            dirt.transform.position = ground;
            // 播放种植声音
            AudioManager.Instance.sfxPool.PlaySFX("plant1");
        }

        // 视觉确认
        currentPlant.transform.localScale = originScale;
        if (currentPlant.TryGetComponent(out SortingGroup sortingGroup))
            sortingGroup.sortingLayerName = "Character";
        // 确认放置位置
        Vector3 placePos = GridManager.grid.GetCellCenterWorld(cellPosition) + new Vector3(0, beforePlace.offset);
        if (GridManager.Instance.CheckIsPool(cellPosition))
            placePos += new Vector3(0, beforePlace.backyardOffset);
        // 再次确认当前位置
        if (placePos == targetPosition)
            // 更新当前位置
            currentPlant.transform.position = targetPosition;
        else
            currentPlant.transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);

        currentPlant.row = totalRow - cellPosition.y - 4;

        currentPlant.OnPlantDeadOnWheelBarrow -= PlantDeadOnWheelBarrow;

        currentPlant.UpdateSortingLayer();

        // 恢复
        currentPlant.Pause = false;
        StartCoroutine(ReTaggedPlant(currentPlant));

        if (currentPlant.beforePlaceScript.isBase)
        {
            GridManager.Instance.UpdateBasePlantGrid(cellPosition, currentPlant.GetType(), currentPlant.gameObject);
        }

        // 将提示体丢回对象池
        if (tip != null)
            GameEvents.OnReturnToPool(tip.name, tip);
        // 进入冷却
        if (!levelConfig.wheelBarrowNoCooling)
            StartCoroutine(propMovement.Cooldown());
        tip = null;
        currentPlant = null;
        isPick = false;
        propMovement.Cancel();
    }

    private IEnumerator ReTaggedPlant(BasePlant plant)
    {
        yield return null;
        plant.tag = beforeTag;
    }

    private void PlantDeadOnWheelBarrow()
    {
        if (currentPlant != null)
        {
            currentPlant.IsInvincible = false;
            currentPlant.transform.localScale = originScale;

            if (currentPlant.TryGetComponent<BasePlant>(out var plant))
                plant.OnPlantDeadOnWheelBarrow -= PlantDeadOnWheelBarrow;

            if (currentPlant.gameObject.activeInHierarchy)
            {
                GameEvents.OnReturnToPool(currentPlant.name, currentPlant.gameObject);
            }
            currentPlant = null;
        }

        if (tip != null)
        {
            GameEvents.OnReturnToPool(tip.name, tip);
            tip = null;
        }

        isPick = false;
    }

    public override void CancelEvent()
    {
        if (!isPick)
        {
            base.CancelEvent();
            focus = false;
            currentFocusPlant = null;
        }
        else
        {
            if (tip == null)
                return;

            if (tip.activeInHierarchy)
                tip.SetActive(false);
        }
    }
}
