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

    [SerializeField] protected Image cooldown;
    [SerializeField] protected GameObject border;
    [SerializeField] protected GameObject disable;
    [SerializeField] protected GameObject textObject;
    [SerializeField] protected TMP_Text tipText;
    protected bool completed;

    public TechnologyType technologyType;

    protected bool onHold;

    protected virtual void OnEnable()
    {
        cooldown.fillAmount = 0;
        disable.SetActive(false);
        border.SetActive(false);
        textObject.SetActive(false);
        completed = false;
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {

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

    public virtual void Completed()
    {

    }

    public virtual void Finish()
    {

    }

    protected void ShowTextTip()
    {
        textObject.SetActive(true);
        tipText.text = onHold ? "等待" : "就绪";
    }
}
