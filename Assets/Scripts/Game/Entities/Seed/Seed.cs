using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Seed : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerExitHandler
{
    [HideInInspector] public SeedData seedData;
    [Header("对应单位")]
    public GameObject unit;
    protected BaseCharacter characterConfig;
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
    public float currentCooldown = 0;
    [SerializeField] protected TMP_Text cooldownRemain;
    private int lastCooldownPercent = -1;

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

    public int originRank = 1;

    protected LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;
        }
    }

    [SerializeField] protected GameObject description;
    public string titleText;

    public BaseTip currentPlantTip;

    private bool unlock = true;
    public void UpdateLock(bool unlock)
    {
        this.unlock = unlock;
    }

    /// <summary>
    /// 强制放进卡槽的卡，玩家不能取消
    /// </summary>
    public bool originLocked;

    protected virtual void OnEnable()
    {
        description = GameObject.Find("SeedDescription");
    }

    protected virtual void Start()
    {
        characterConfig = unit.GetComponent<BaseCharacter>();
        cooldown *= LevelManager.Instance.levelConfig.cooldownMagnification;
    }

    protected virtual void Update()
    {
        disable.SetActive(LevelManager.Instance.inStartAnimating);
        if (!GlobalManager.Instance.InTheGame)
            return;

        // 植物不可点击的遮罩
        disable.SetActive(SunManager.Instance.Sun < cost || currentCooldown > 0 || isSelected || isCoolingDown || !unlock);

        if (!LevelManager.Instance.IsStart)
            return;

        if (PauseManager.Instance.isPause)
            return;

        if (IsAtLimit())
        {
            currentCooldown = cooldown;
            UpdateCooldownVisual();
            return;
        }
        if (currentCooldown > 0)
        {
            currentCooldown -= Time.deltaTime;
            UpdateCooldownVisual();
            return;
        }
        cooldownRemain.gameObject.SetActive(false);
        currentCooldown = 0;
        coolDownImage.fillAmount = 0;
        isCoolingDown = false;
    }

    private bool IsAtLimit()
    {
        if (characterConfig is BasePlant plant)
            return GameState.IsPlantAtLimit(plant.plantType);
        if (characterConfig is BaseZombie zombie)
            return GameState.IsZombieAtLimit(zombie.zombieType);
        if (characterConfig is BaseConstruction construction)
            return GameState.IsConstructionAtLimit(construction.constructionType);
        return false;
    }

    private void UpdateCooldownVisual()
    {
        coolDownImage.fillAmount = currentCooldown / cooldown;
        int percent = (int)((1 - currentCooldown / cooldown) * 100);
        if (percent != lastCooldownPercent)
        {
            lastCooldownPercent = percent;
            cooldownRemain.text = percent + "%";
        }
        cooldownRemain.gameObject.SetActive(true);
    }

    public virtual void Selected()
    {
        // 再次点击取消
        if (isSelected && currentPlantTip != null)
        {
            if (originLocked)
            {
                AudioManager.Instance.sfxPool.PlaySFX("buzzer");
                return;
            }

            currentPlantTip.Cancel();
            return;
        }

        if (!LevelManager.Instance.IsStart)
        {
            if (LevelManager.Instance.inStartAnimating)
                return;

            GameEvents.OnGameStart -= StartGame;
            SeedManager.Instance.CancelSeed(this);
            return;
        }

        if (!mouseFocus || isSpawning || isCoolingDown || LevelManager.Instance.selectedSeed || LevelManager.Instance.selectedProp)
            return;

        if (currentCooldown > 0 || SunManager.Instance.Sun < cost || !unlock)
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
            // 生成植物
            GameObject spawnedPlant = ObjectPool.Instance.GetFromPool($"{seedChooseName}Tip");
            if (spawnedPlant == null)
            {
                Debug.LogError($"生成植物失败: {seedChooseName}");
                return;
            }

            if (!spawnedPlant.TryGetComponent<BaseTip>(out var tip))
            {
                Debug.LogError($"生成的{spawnedPlant}缺少 BaseTip 脚本！猪笔: {seedChooseName}");
                GameEvents.OnReturnToPool(seedChooseName, spawnedPlant);
                return;
            }

            if (tip is PlantTip plantTip)
                plantTip.InitializedConfig(this, originRank, cost);
            if (tip is ZombieTip zombieTip)
                zombieTip.InitializedConfig(this, cost);
            if (tip is ConstructionTip constructionTip)
                constructionTip.InitializedConfig(this, cost);
            tip.Initialized();

            LevelManager.Instance.selectedSeed = true;

            isSelected = true;
            currentPlantTip = tip;

            AudioManager.Instance.sfxPool.PlaySFX("seedlift");
            isSpawning = true;
        }
    }

    /// <summary>
    /// 不选中
    /// </summary>
    public virtual void FinishSelected()
    {
        BaseTip tip = currentPlantTip;
        currentPlantTip = null;

        if (tip != null && !tip.Placed)
            tip.Cancel();

        isSelected = false;
        isSpawning = false;
        LevelManager.Instance.selectedSeed = false;
    }

    public virtual void StartCooldown()
    {
        if (!LevelManager.Instance.IsStart)
            return;

        if (isCoolingDown)
            return;

        isCoolingDown = true;
        currentCooldown = cooldown;
        if (cooldownRemain != null)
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

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        mouseFocus = true;

        if (isSelected || currentPlantTip != null)
            return;

        Selected();
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        mouseFocus = false;
        description.transform.position = new Vector3(9999, 9999);
    }

    public void StartGame()
    {
        if (!seedData.originCooling)
            return;

        // 无尽只有第一轮给初始冷却，后面每轮重选不重置冷却
        if (LevelConfig != null && LevelConfig.type == LevelType.Endless
            && ZombieSpawner.Instance.CurrentRound > 1)
            return;

        isSpawning = false;
        StartCooldown();
    }

    public void RestoreCooldown(float value)
    {
        currentCooldown = Mathf.Max(0f, value);
        isCoolingDown = currentCooldown > 0f;

        if (currentCooldown > 0f)
        {
            UpdateCooldownVisual();
        }
        else
        {
            coolDownImage.fillAmount = 0f;
            cooldownRemain.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        GameEvents.OnGameStart -= StartGame;
    }
}
