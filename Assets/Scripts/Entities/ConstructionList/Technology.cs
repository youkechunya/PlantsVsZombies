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
    [SerializeField] private GameObject completed;

    private bool enable = true;
    private bool cooling;

    private void OnEnable()
    {
        cooling = false;
        cooldown.fillAmount = 0;
        disable.SetActive(false);
        border.SetActive(false);
        completed.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!enable || cooling)
            return;
        technologyManager.OnTechnologyClick(this);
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
        enable = false;
        disable.SetActive(!enable);
    }

    public void UnLock()
    {
        enable = true;
        disable.SetActive(!enable);
    }

    public void Completed()
    {
        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.ConstructionComplete);
        completed.SetActive(true);
    }
}
