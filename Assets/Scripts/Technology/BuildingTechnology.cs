using UnityEngine;
using UnityEngine.EventSystems;

public class BuildingTechnology : Technology
{
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (completed)
            {
                // 生成预放置体
                GameObject constructionTip = ObjectPool.Instance.GetFromPool(prefab.name + "Tip");
                if (constructionTip == null)
                {
                    Debug.LogError($"生成建筑失败: {prefab.name}");
                    return;
                }

                if (!constructionTip.TryGetComponent<ConstructionTip>(out var constructionTipScript))
                {
                    Debug.LogError($"生成的{constructionTip}缺少 ConstructionTip 脚本！猪笔: {constructionTip.name}");
                    GameEvents.OnReturnToPool(constructionTip.name, constructionTip);
                    return;
                }
                constructionTipScript.InitializedConfig(this);
                constructionTipScript.Initialized();
            }
            else
            {
                if (textObject.activeInHierarchy)
                    textObject.SetActive(false);
                onHold = false;
                technologyManager.OnTechnologyClick(this);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (!technologyManager.Running)
                return;

            if (completed || onHold)
            {
                onHold = false;
                cooldown.fillAmount = 0;
                technologyManager.OnCancel(this);
                completed = false;
                textObject.SetActive(false);
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Cancel);
            }
            else
            {
                onHold = true;
                technologyManager.OnHold(this);
                ShowTextTip();
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.OnHold);
            }
        }
    }

    public override void Completed()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.ConstructionComplete);
        completed = true;
        ShowTextTip();
    }

    public override void Finish()
    {
        technologyManager.OnFinishOnceUnit();
        completed = false;
        textObject.SetActive(false);
        FindAnyObjectByType<TechnologyTree>().AddTechnology(technologyType);
    }
}
