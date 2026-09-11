using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Technology : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public ITechnologyManage technologyManager;

    /// <summary>
    /// 价格 
    /// </summary>
    public int cost;

    /// <summary>
    /// 预制体
    /// </summary>
    public GameObject prefab;

    [SerializeField] private Image cooldown;
    [SerializeField] private GameObject border;
    [SerializeField] private GameObject disable;
    [SerializeField] private GameObject textObject;
    [SerializeField] private TMP_Text tipText;
    private bool buildingCompleted;

    public TechnologyType technologyType;

    private bool onHold;

    private void OnEnable()
    {
        cooldown.fillAmount = 0;
        disable.SetActive(false);
        border.SetActive(false);
        textObject.SetActive(false);
        buildingCompleted = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (buildingCompleted)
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

            if (buildingCompleted || onHold)
            {
                onHold = false;
                cooldown.fillAmount = 0;
                technologyManager.OnCancel();
                buildingCompleted = false;
                textObject.SetActive(false);
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.Cancel);
            }
            else
            {
                onHold = true;
                technologyManager.OnHold();
                ShowTextTip();
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.OnHold);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        border.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        border.SetActive(false);
    }

    public void UpdateSlider(float value)
    {
        cooldown.fillAmount = value;
    }

    public void Lock()
    {
        disable.SetActive(true);
    }

    public void UnLock()
    {
        disable.SetActive(false);
    }

    public void Completed()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.ConstructionComplete);
        buildingCompleted = true;
        ShowTextTip();
    }

    public void FinishPlace()
    {
        technologyManager.OnFinishOnceUnit();
        buildingCompleted = false;
        textObject.SetActive(false);
        FindAnyObjectByType<TechnologyTree>().AddTechnology(technologyType);
    }

    private void ShowTextTip()
    {
        textObject.SetActive(true);
        tipText.text = onHold ? "等待" : "就绪";
    }
}
