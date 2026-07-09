using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Seed : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("对应植物")]
    public GameObject plant;
    protected BasePlant plantConfig;
    [Header("价格")]
    public int cost;

    public GameObject disable;
    protected bool isSelected;
    public bool isSpawning;
    protected bool isCoolingDown;
    public Image coolDownImage;
    public float cooldown;
    /// <summary>
    /// 当前冷却剩余时间
    /// </summary>
    [SerializeField] protected float currentCooldown = 0;
    [SerializeField] protected TMP_Text cooldownRemain;

    [SerializeField] protected string seedChooseName;
    public string SeedChooseName
    {
        get { return seedChooseName; }
        set { seedChooseName = value; }
    }

    [SerializeField] protected string skillName;
    public string SkillName
    {
        get { return skillName; }
        set { skillName = value; }
    }


    protected bool mouseFocus;

    protected Game gameInput;

    public int originRank = 1;

    protected LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;

            switch (levelConfig.mapType)
            {
                case MapType.FrontyardDay:
                case MapType.FrontyardNight:
                case MapType.RoofDay:
                case MapType.RoofNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 1);
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 2);
                    break;
            }
        }
    }

    protected Vector2 xRange;
    protected Vector2 yRange;

    [SerializeField] protected GameObject description;
    public string titleText;

    public BeforePlace currentPlantTip;

    protected virtual void OnEnable()
    {
        description = GameObject.Find("SeedDescription");
    }

    protected virtual void Start()
    {
        if (gameInput == null)
        {
            gameInput = new Game();
            gameInput.Enable();
        }
        gameInput.GamePlay.SelectingSeed.performed += Selected;
        plantConfig = plant.GetComponent<BasePlant>();
        cooldown *= LevelManager.Instance.levelConfig.cooldownMagnification;
    }

    protected virtual void Update()
    {
        if (!LevelManager.Instance.IsStart)
            return;

        // 植物不可点击的遮罩
        disable.SetActive(SunManager.Instance.Sun < cost || currentCooldown > 0 || isSelected || isCoolingDown);

        if (plantConfig != null && plantConfig.plantType.HasFlag(PlantType.BaseRequired) && LevelManager.Instance.ExistOnlyOneUnit(plantConfig.GetType()))
        {
            currentCooldown = cooldown;
            coolDownImage.fillAmount = currentCooldown / cooldown;
            cooldownRemain.text = $"{(int)((1 - currentCooldown / cooldown) * 100)}%";
            cooldownRemain.gameObject.SetActive(true);
            return;
        }

        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
            // 更新冷却图片
            coolDownImage.fillAmount = currentCooldown / cooldown;
            cooldownRemain.text = $"{(int)((1 - currentCooldown / cooldown) * 100)}%";
            return;
        }

        cooldownRemain.gameObject.SetActive(false);
        currentCooldown = 0;
        coolDownImage.fillAmount = 0;
        isCoolingDown = false;
    }

    public virtual void Selected(InputAction.CallbackContext ctx)
    {
        if (!mouseFocus || isSpawning || isCoolingDown || LevelManager.Instance.selectedSeed || LevelManager.Instance.selectedProp)
            return;

        if (!LevelManager.Instance.IsStart)
        {
            SeedManager.Instance.CancelSeed(this);
            return;
        }

        if (currentCooldown > 0 || SunManager.Instance.Sun < cost)
        {
            AudioManager.Instance.sfxPool.PlaySFX("buzzer");
            return;
        }

        // 技能卡
        if (skillName != "" && skillName.Trim() != "")
        {
            LevelManager.Instance.selectedSeed = true;
            // 生成植物
            GameObject spawnedSkill = ObjectPool.Instance.GetFromPool(skillName);
            if (spawnedSkill == null)
            {
                Debug.LogError($"生成技能失败: {skillName}");
                return;
            }

            if (!spawnedSkill.TryGetComponent(out BaseSkill baseSkill))
            {
                Debug.LogError($"技能没加脚本！{skillName}");
                return;
            }

            isSelected = true;
            baseSkill.Initialized(this, cost);
            isSpawning = true;
        }
        else if (seedChooseName != "" && seedChooseName.Trim() != "")
        {
            LevelManager.Instance.selectedSeed = true;
            // 生成植物
            GameObject spawnedPlant = ObjectPool.Instance.GetFromPool($"{seedChooseName}Tip");
            if (spawnedPlant == null)
            {
                Debug.LogError($"生成植物失败: {seedChooseName}");
                return;
            }

            if (!spawnedPlant.TryGetComponent<BeforePlace>(out var beforePlace))
            {
                Debug.LogError($"生成的{spawnedPlant}缺少 BeforePlace 脚本！猪笔: {seedChooseName}");
                GameEvents.OnReturnToPool(seedChooseName, spawnedPlant);
                return;
            }
            beforePlace.Initialized();

            isSelected = true;
            beforePlace.seed = this;
            beforePlace.cost = cost;
            beforePlace.originRank = originRank;
            beforePlace.xRange = xRange;
            beforePlace.yRange = yRange;
            currentPlantTip = beforePlace;

            AudioManager.Instance.sfxPool.PlaySFX("seedlift");
            isSpawning = true;
        }
    }

    /// <summary>
    /// 不选中
    /// </summary>
    public virtual void FinishSelected()
    {
        isSelected = false;
        isSpawning = false;
        currentPlantTip = null;
        LevelManager.Instance.selectedSeed = false;
    }

    public virtual void StartCooldown()
    {
        if (isCoolingDown)
            return;

        isCoolingDown = true;
        currentCooldown = cooldown;
        cooldownRemain.gameObject.SetActive(true);
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        mouseFocus = true;
        RectTransform textRectTransform = description.GetComponent<RectTransform>();
        TMP_Text text = description.GetComponentInChildren<TMP_Text>();
        text.text = $"{titleText}";

        LayoutRebuilder.ForceRebuildLayoutImmediate(textRectTransform);
        text.ForceMeshUpdate();

        textRectTransform.anchoredPosition = GetComponent<RectTransform>().anchoredPosition + new Vector2(0f, -42f);
        textRectTransform.sizeDelta = new Vector2(text.preferredWidth + 10, 12);
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        mouseFocus = false;
        description.transform.position = new Vector3(9999, 9999);
    }
}
