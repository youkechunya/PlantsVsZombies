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

    protected override void Initialized()
    {
        effectRows = new System.Collections.Generic.HashSet<int> { row, row + 1, row + 2, row - 1, row - 2 };
        base.Initialized();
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
        craterConfig.cellPosition = CellPosition;
        craterConfig.OriginSprite = craterSprites[(int)GridManager.Instance.GetCellType(CellPosition)];
        craterConfig.fadingSprite = craterFadingSprites[(int)GridManager.Instance.GetCellType(CellPosition)];

        if (Elite)
        {
            GameObject radiation = ObjectPool.Instance.GetFromPool(radiationObj.name);
            radiation.transform.position = transform.position;
        }

        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        GridManager.Instance.AddCrater(CellPosition);
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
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

    public override void InstantDead(GameObject attacker)
    {
        if (shroom.IsSleeping)
        {
            if (baseGroundPlant != null)
            {
                baseGroundPlant.RemoveFromBaseGroundPlant();
            }
            GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        else
            base.InstantDead(attacker);
    }
}
