using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class SeedChoose : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;

    public GameObject disableMask;
    private bool disable;
    public bool Disable
    {
        get => disable;
        set => disable = value;
    }

    [SerializeField] private GameObject description;

    [SerializeField] private string titleText;
    [SerializeField] private string descriptionText;
    public int cardID;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        description = GameObject.Find("SeedChooseDescription");
    }

    /// <summary>
    /// 种子信息
    /// </summary>
    public SeedData seedData;

    public void OnPointerClick(PointerEventData eventData)
    {
        SeedManager.Instance.ChooseSeed(this);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        RectTransform textRectTransform = description.GetComponent<RectTransform>();
        TMP_Text text = description.GetComponentInChildren<TMP_Text>();
        text.text = $"{titleText}\n{descriptionText}";

        LayoutRebuilder.ForceRebuildLayoutImmediate(textRectTransform);
        text.ForceMeshUpdate();

        textRectTransform.anchoredPosition = rectTransform.anchoredPosition + new Vector2(0f, -45f);
        textRectTransform.sizeDelta = new Vector2(text.preferredWidth + 10, 24);
        description.SetActive(true);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        description.transform.position = new Vector3(9999, 9999);
    }
}
