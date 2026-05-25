using UnityEngine;

public class Prop : MonoBehaviour
{
    protected Game gameInput;

    /// <summary>
    /// 是否获取植物焦点
    /// </summary>
    [SerializeField] protected bool focus;
    /// <summary>
    /// 获取到焦点的物体
    /// </summary>
    [SerializeField] protected BasePlant currentFocusPlant;

    [SerializeField] protected PropMovement propMovement;

    [SerializeField] protected LayerMask plantLayer;

    /// <summary>
    /// 点击计数器，因为选中时会点击一次
    /// </summary>
    public int clickCount = 0;

    private void Awake()
    {
        gameInput = new Game();
        gameInput.Enable();
    }

    protected virtual void Update()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position, plantLayer);
        if (hit != null)
        {
            focus = true;

            if (!hit.TryGetComponent<BasePlant>(out var plant))
                return;

            if (currentFocusPlant != null && currentFocusPlant != plant)
            {
                currentFocusPlant.UpdateLight(1f);
            }

            currentFocusPlant = plant;

            if (plant is BaseGroundPlant groundPlant)
            {
                if (groundPlant.Plant != null)
                    currentFocusPlant = groundPlant.Plant;
                else
                {
                    if (plant is LilyPad)
                    {
                        BaseGroundPlant pot = GridManager.Instance.GetBaseGroundPlant(currentFocusPlant.cellPosition, typeof(Pot));
                        if (pot != null)
                            currentFocusPlant = pot;
                    }
                }
            }

            currentFocusPlant.UpdateLight(4f);
        }
        else
        {
            focus = false;

            if (currentFocusPlant != null)
            {
                currentFocusPlant.UpdateLight(1f);
            }
        }
    }

    public virtual void CancelEvent()
    {
        if (currentFocusPlant != null)
            currentFocusPlant.UpdateLight(1f);
        LevelManager.Instance.selectedProp = false;
    }
}
