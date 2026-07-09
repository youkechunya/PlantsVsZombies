using UnityEngine;

public class DoomShroom : CharredPlant
{
    [SerializeField] private Color doomColor;

    [SerializeField] private GameObject crater;
    [SerializeField] private GameObject radiationObj;

    [SerializeField] private Sprite[] craterSprites;
    [SerializeField] private Sprite[] craterFadingSprites;

    protected BaseShroom shroom;

    protected override void Awake()
    {
        base.Awake();
        shroom = GetComponent<BaseShroom>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        effectRows = new System.Collections.Generic.HashSet<int> { 0, 1, 2, 3, 4, 5 };
    }

    public void PlaySound()
    {
        AudioManager.Instance.sfxPool.PlaySFX("reverse_explosion");
    }

    protected override void Boom()
    {
        base.Boom();
        CameraEvents.Instance.ColorScreen(doomColor);

        // 生成坑洞
        GameObject crater = ObjectPool.Instance.GetFromPool(this.crater.name);
        Vector3 targetPosition = transform.position;
        targetPosition.y -= 0.15f;
        crater.transform.position = targetPosition;
        Crater craterConfig = crater.GetComponent<Crater>();
        craterConfig.cellPosition = cellPosition;
        craterConfig.OriginSprite = craterSprites[(int)GridManager.Instance.GetCellType(cellPosition)];
        craterConfig.fadingSprite = craterFadingSprites[(int)GridManager.Instance.GetCellType(cellPosition)];

        if (Elite)
        {
            GameObject radiation = ObjectPool.Instance.GetFromPool(radiationObj.name);
            radiation.transform.position = transform.position;
        }

        GridManager.Instance.UpdatePlantGrid(cellPosition, true, this);
    }

    /// <summary>
    /// 资历提升的特殊变化
    /// </summary>
    protected override void SpecialEffect()
    {
        if (Elite)
        {
            explodeRange = 99f;
            return;
        }
        if (upgradeCount == 0)
        {
            explodeRange = baseExplodeRange;
        }
        else if (upgradeCount == 1)
        {
            explodeRange = 99f;
        }
    }

    public override void InstantDead()
    {
        if (shroom.IsSleeping)
        {
            GridManager.Instance.UpdatePlantGrid(cellPosition, false, null);
            if (baseGroundPlant != null)
            {
                baseGroundPlant.RemoveFromBaseGroundPlant();
                GridManager.Instance.RemoveBaseGroundPlantGrid(cellPosition,baseGroundPlant.GetType());
                GameEvents.OnReturnToPool(baseGroundPlant.name, baseGroundPlant.gameObject);
            }
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        else
            base.InstantDead();
    }
}
