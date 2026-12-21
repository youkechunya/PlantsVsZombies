using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 图鉴界面（用来管理相关界面的显示）
/// </summary>
public class AlmanacBoard : MonoBehaviour
{
    // 主菜单
    [SerializeField] private GameObject mainMenu;
    // 植物界面
    [SerializeField] private GameObject plantView;
    // 僵尸界面
    [SerializeField] private GameObject zombieView;

    [SerializeField] private GameObject almanacCard;
    [SerializeField] private GameObject blank;

    [Header("植物图鉴")]
    [SerializeField] private List<AlmanacInformation> plantInfos = new();
    [SerializeField] private Transform plantCardContent;
    // 第一个展示的植物
    [SerializeField] private AlmanacInformation firstPlant;
    // 植物信息框（显示文本的区域）
    [SerializeField] private Transform plantContent;
    private VerticalLayoutGroup plantContentLayoutGroup;
    private RectTransform plantContentRectTransform;
    // 植物草坪
    [SerializeField] private Image plantGroundSprite;
    // 存放植物预制体的根
    [SerializeField] private GameObject plantGameObject;
    // 植物名
    [SerializeField] private TMP_Text plantName;
    // 植物描述
    [SerializeField] private TMP_Text plantDescription;
    private RectTransform plantDescriptionRectTransform;
    // 植物数据
    [SerializeField] private TMP_Text plantData;
    private RectTransform plantDataRectTransform;
    // 植物其他数据
    [SerializeField] private TMP_Text plantExtraData;
    private RectTransform plantExtraDataRectTransform;
    // 植物对应的宝开语）
    [SerializeField] private TMP_Text plantPopCapQuote;
    private RectTransform plantPopCapQuoteRectTransform;
    // 植物的伤害修正比
    [SerializeField] private TMP_Text plantDamageModifierData;
    private RectTransform plantDamageModifierDataRectTransform;
    /// <summary>
    /// 当前展示的植物
    /// </summary>
    private GameObject currentShowPlant;
    [Space(10)]

    [Header("僵尸图鉴")]
    [SerializeField] private List<AlmanacInformation> zombieInfos = new();
    [SerializeField] private Transform zombieCardContent;
    // 第一个展示的僵尸
    [SerializeField] private AlmanacInformation firstZombie;
    // 僵尸信息框（显示文本的区域）
    [SerializeField] private Transform zombieContent;
    private VerticalLayoutGroup zombieContentLayoutGroup;
    private RectTransform zombieContentRectTransform;
    // 僵尸草坪
    [SerializeField] private Image zombieGroundSprite;
    // 存放僵尸预制体的根
    [SerializeField] private GameObject zombieGameObject;
    // 僵尸名
    [SerializeField] private TMP_Text zombieName;
    // 僵尸描述
    [SerializeField] private TMP_Text zombieDescription;
    private RectTransform zombieDescriptionRectTransform;
    // 僵尸数据
    [SerializeField] private TMP_Text zombieData;
    private RectTransform zombieDataRectTransform;
    // 僵尸其他数据
    [SerializeField] private TMP_Text zombieExtraData;
    private RectTransform zombieExtraDataRectTransform;
    // 僵尸对应的宝开语）
    [SerializeField] private TMP_Text zombiePopCapQuote;
    private RectTransform zombiePopCapQuoteRectTransform;
    // 僵尸的伤害修正比
    [SerializeField] private TMP_Text zombieDamageModifierData;
    private RectTransform zombieDamageModifierDataRectTransform;
    /// <summary>
    /// 当前展示的僵尸
    /// </summary>
    private GameObject currentShowZombie;

    // 已进行过展示的植物（相当于图鉴对象池）
    private readonly Dictionary<string, GameObject> plantDatabase = new();
    // 已进行过展示的僵尸（相当于图鉴对象池）
    private readonly Dictionary<string, GameObject> zombieDatabase = new();

    private void Awake()
    {
        plantContentLayoutGroup = plantContent.GetComponent<VerticalLayoutGroup>();
        plantContentRectTransform = plantContent.GetComponent<RectTransform>();
        plantDescriptionRectTransform = plantDescription.GetComponent<RectTransform>();
        plantDataRectTransform = plantData.GetComponent<RectTransform>();
        plantExtraDataRectTransform = plantExtraData.GetComponent<RectTransform>();
        plantPopCapQuoteRectTransform = plantPopCapQuote.GetComponent<RectTransform>();
        plantDamageModifierDataRectTransform = plantDamageModifierData.GetComponent<RectTransform>();

        zombieContentLayoutGroup = zombieContent.GetComponent<VerticalLayoutGroup>();
        zombieContentRectTransform = zombieContent.GetComponent<RectTransform>();
        zombieDescriptionRectTransform = zombieDescription.GetComponent<RectTransform>();
        zombieDataRectTransform = zombieData.GetComponent<RectTransform>();
        zombieExtraDataRectTransform = zombieExtraData.GetComponent<RectTransform>();
        zombiePopCapQuoteRectTransform = zombiePopCapQuote.GetComponent<RectTransform>();
        zombieDamageModifierDataRectTransform = zombieDamageModifierData.GetComponent<RectTransform>();
    }

    public void ReturnMenu()
    {
        mainMenu.SetActive(true);
        plantView.SetActive(false);
        zombieView.SetActive(false);
    }

    public void UpdatePlantView()
    {
        for (int i = 0; i < plantCardContent.childCount; i++)
            Destroy(plantCardContent.GetChild(i).gameObject);
        ShowView(GlobalManager.Instance.unlockPlant, plantCardContent, plantInfos);
    }

    public void UpdateZombieView()
    {
        for (int i = 0; i < zombieCardContent.childCount; i++)
            Destroy(zombieCardContent.GetChild(i).gameObject);
        ShowView(GlobalManager.Instance.encounteredZombie, zombieCardContent, zombieInfos);
    }

    public void ShowPlantView()
    {
        mainMenu.SetActive(false);
        plantView.SetActive(true);
        ShowView(GlobalManager.Instance.unlockPlant, plantCardContent, plantInfos);
        SetCurrentShow(firstPlant);
    }

    public void ShowZombieView()
    {
        mainMenu.SetActive(false);
        zombieView.SetActive(true);
        ShowView(GlobalManager.Instance.encounteredZombie, zombieCardContent, zombieInfos);
        SetCurrentShow(firstZombie);
    }

    private void ShowView(bool[] list, Transform cardContent, List<AlmanacInformation> infos)
    {
        for (int i = cardContent.childCount; i < list.Length; i++)
        {
            if (list[i])
            {
                GameObject card = Instantiate(almanacCard, cardContent);
                card.GetComponentInChildren<AlmanacCard>().info = infos[i];
                card.transform.Find("Background").GetComponent<Image>().sprite = infos[i].backgroundSprite;
                card.transform.Find("Icon").GetComponent<Image>().sprite = infos[i].image;
                card.GetComponentInChildren<TMP_Text>().text = infos[i].cost.ToString();
            }
            else
            {
                Instantiate(blank, cardContent);
            }
        }
    }

    public void SetCurrentShow(AlmanacInformation info)
    {
        if (info == null)
            return;

        UpdateCurrentShow(info);
    }

    private void UpdateCurrentShow(AlmanacInformation info)
    {
        if (info == null)
            return;

        if (info.type == AlmanacCardType.Plant)
        {
            currentShowPlant = UpdateDisplay(info, plantGroundSprite, plantDatabase, currentShowPlant, plantGameObject,
                plantName, plantDescription, plantData, plantPopCapQuote, plantExtraData, plantDamageModifierData);
            RebuildLayout(plantDescriptionRectTransform, plantDataRectTransform, plantPopCapQuoteRectTransform, plantExtraDataRectTransform, plantDamageModifierDataRectTransform,
                plantContentLayoutGroup, plantContentRectTransform);
        }
        else
        {
            currentShowZombie = UpdateDisplay(info, zombieGroundSprite, zombieDatabase, currentShowZombie, zombieGameObject,
                zombieName, zombieDescription, zombieData, zombiePopCapQuote, zombieExtraData, zombieDamageModifierData);
            RebuildLayout(zombieDescriptionRectTransform, zombieDataRectTransform, zombiePopCapQuoteRectTransform, zombieExtraDataRectTransform, zombieDamageModifierDataRectTransform,
                zombieContentLayoutGroup, zombieContentRectTransform);
        }
    }

    private GameObject UpdateDisplay(AlmanacInformation info, Image groundSprite, Dictionary<string, GameObject> dataBase, GameObject currentShow, GameObject gameObject,
        TMP_Text name, TMP_Text description, TMP_Text data, TMP_Text popCapQuote, TMP_Text extraData, TMP_Text damageModifierData)
    {
        // 获取草坪
        groundSprite.sprite = info.groundSprite;
        // 如果之前已经点击展示过
        if (dataBase.TryGetValue(info.prefab.name, out GameObject obj))
        {
            if (currentShow != null)
            {
                // 先将展示的物体不可见
                currentShow.SetActive(false);
            }
            // 展示点击物体
            obj.SetActive(true);
            currentShow = obj;
        }
        else
        {
            if (currentShow != null)
            {
                // 先将展示的物体不可见
                currentShow.SetActive(false);
            }
            // 生成对应物体
            GameObject newObj = Instantiate(info.prefab, gameObject.transform);
            // 设置位置
            if (info.type == AlmanacCardType.Plant)
            {
                newObj.transform.localPosition = new Vector3(0, 0, 0);
            }
            else
            {
                switch (info.prefabName)
                {
                    case "普通僵尸":
                    case "旗帜僵尸":
                    case "路障僵尸":
                    case "撑杆跳僵尸":
                    case "铁桶僵尸":
                    case "铁门僵尸":
                        newObj.transform.localPosition = new Vector3(36, -48, 0);
                        break;
                    case "读报僵尸":
                    case "舞王僵尸":
                        newObj.transform.localPosition = new Vector3(16, -48, 0);
                        break;
                    case "橄榄球僵尸":
                    case "黑橄榄精英僵尸":
                        newObj.transform.localPosition = new Vector3(5, -48, 0);
                        break;
                    case "伴舞僵尸":
                        newObj.transform.localPosition = new Vector3(0, -48, 0);
                        break;
                    case "潜水僵尸":
                        newObj.transform.localPosition = new Vector3(0, 11, 0);
                        break;
                    case "雪橇车僵尸":
                        newObj.transform.localPosition = new Vector3(0, -8, 0);
                        break;
                    case "雪橇僵尸小队":
                        newObj.transform.localPosition = new Vector3(-5, 25, 0);
                        break;
                    case "海豚僵尸":
                        newObj.transform.localPosition = new Vector3(-2, 17, 0);
                        break;
                    case "小丑僵尸":
                        newObj.transform.localPosition = new Vector3(2, 0, 0);
                        break;
                    case "雪人僵尸":
                        newObj.transform.localPosition = new Vector3(-5, 22, 0);
                        break;
                    case "蹦极僵尸":
                        newObj.transform.localPosition = new Vector3(-3, 33, 0);
                        break;
                    case "投篮车僵尸":
                        newObj.transform.localPosition = new Vector3(21, 11, 0);
                        break;
                    case "伽刚特尔":
                    case "红眼伽刚特尔":
                    case "武装精英巨人":
                        newObj.transform.localPosition = new Vector3(-5, 18, 0);
                        break;
                    case "小鬼僵尸":
                        newObj.transform.localPosition = new Vector3(3, -15, 0);
                        break;
                    case "僵王博士":
                        newObj.transform.localPosition = new Vector3(127, 176, 0);
                        break;
                }
            }
            // 加入对象池
            dataBase.Add(newObj.name.Replace("(Clone)", "").Trim(), newObj);
            currentShow = newObj;
        }
        // 获取信息
        name.SetText(info.prefabName);
        description.SetText(info.objDescription);
        data.SetText(info.objectData);
        popCapQuote.SetText(info.objectPopCapQuote);
        extraData.SetText(info.objectExtraData);
        BaseCharacter character = Resources.Load<BaseCharacter>($"Prefabs/Plant/{info.prefab.name.Replace("(Clone)", "").Trim()}");
        if (character == null)
            character = Resources.Load<BaseCharacter>($"Prefabs/Zombie/{info.prefab.name.Replace("(Clone)", "").Trim()}");
        StringBuilder stringBuilder = new();
        if (character != null)
        {
            stringBuilder.Append("注意：由于当前版本植物与僵尸数量不多，因此僵尸与植物暂时均为无甲\n");
            stringBuilder.Append($"护甲等级：{Util.GetArmorTypeName(character.armorType)}\n");
            if (character.TryGetComponent(out IAttackableCharacter attackableCharacter))
            {
                stringBuilder.Append("伤害修正比：\n");
                stringBuilder.Append($"对无甲：{attackableCharacter.DamageModifier.none} %\n");
                stringBuilder.Append($"对石头：{attackableCharacter.DamageModifier.stone} %\n");
                stringBuilder.Append($"对混凝土：{attackableCharacter.DamageModifier.concrete} %\n");
                stringBuilder.Append($"对金属：{attackableCharacter.DamageModifier.metal} %\n");
            }
        }
        damageModifierData.SetText(stringBuilder.ToString());

        return currentShow;
    }

    private void RebuildLayout(RectTransform description, RectTransform data, RectTransform popCapQuote, RectTransform extraData, RectTransform damageModifierData,
        VerticalLayoutGroup group, RectTransform content)
    {
        // 刷新布局，不然字体的位置会错乱
        ForceRebuildLayout(description);
        ForceRebuildLayout(data);
        ForceRebuildLayout(popCapQuote);
        ForceRebuildLayout(extraData);
        ForceRebuildLayout(damageModifierData);

        // 设置滚动框的大小
        float descriptionHeight = description.rect.height;
        float dataHeight = data.rect.height;
        float baokaiLanguageHeight = popCapQuote.rect.height;
        float extraHeight = extraData.rect.height;
        float damageModifierHeight = damageModifierData.rect.height;
        float contentHeight = descriptionHeight + dataHeight + baokaiLanguageHeight + extraHeight + damageModifierHeight + group.spacing * 4;
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
    }

    // 强制刷新布局
    private void ForceRebuildLayout(RectTransform rectTransform)
    {
        // 强制重建布局
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        // 兼容某些版本的布局刷新延迟问题
        Canvas.ForceUpdateCanvases();
    }
}
