using UnityEngine;

public class ConstructionTip : BaseTip
{
    private Technology technology;
    private BaseConstruction baseConstruction;

    protected override void Awake()
    {
        character = Resources.Load<GameObject>($"Prefabs/Construction/{name.Replace("Tip(Clone)", "").Trim()}");
        base.Awake();
    }

    public void InitializedConfig(Technology technology)
    {
        this.technology = technology;
    }

    public override void Initialized()
    {
        base.Initialized();
        baseConstruction = (BaseConstruction)DamageableObject;
        GameObject tip = ObjectPool.Instance.GetFromPool(name.Replace("(Clone)", "").Trim());
        tip.GetComponent<SpriteRenderer>().sortingOrder = 0;
        tip.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 168f / 255f);
        tip.GetComponent<BaseTip>().enabled = false;
        tips.Add(tip);
    }

    protected override bool PlaceCondition()
    {
        return GridManager.Instance.ConstructionPlaceable(baseConstruction, cellPosition);
    }

    protected override bool TipShowableCondition()
    {
        return PlaceCondition();
    }

    protected override void PlaceByPlayer()
    {
        if (place)
            return;

        if (technology != null)
        {
            technology.FinishPlace();
        }
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.NewConstructionOptions);
        ExecutePlaceTip();
    }

    protected override void ExecutePlaceTip()
    {
        // 更新种植参数
        place = true;
        GameObject constructionObj = ObjectPool.Instance.GetFromPool(character.name);
        LevelManager.Instance.selectedSeed = false;

        BaseConstruction baseConstruction = constructionObj.GetComponent<BaseConstruction>();

        baseConstruction.Row = LevelManager.Instance.totalRow - cellPosition.y - 1;
        baseConstruction.UpdateSortingLayer();
        baseConstruction.technologyType = technology.technologyType;
        baseConstruction.cost = technology.cost;

        constructionObj.transform.position = targetPosition;
        baseConstruction.InitializedEvent();

        // 将当前信息赋给 cellPosition 脚本
        baseConstruction.cellPosition = cellPosition;
        GridManager.Instance.UpdateGridAfterPlaceConstruction(baseConstruction, cellPosition);

        AudioManager.Instance.sfxPool.PlaySFX("uplace");

        base.ExecutePlaceTip();
    }
}
