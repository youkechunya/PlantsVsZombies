using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SeedManager : MonoBehaviour
{
    public static SeedManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public LevelConfig config;

    /// <summary>
    /// 当前卡槽的最后一格位置
    /// </summary>
    private Vector3 currentChoosePos = new(426.45f, -69.15f);

    /// <summary>
    /// 卡片间隔
    /// </summary>
    private readonly float seedOffset = (1531 - 426) / (14 - 1);

    /// <summary>
    /// 选卡槽第一格
    /// </summary>
    private readonly Vector3 firstSeedChooseCard = new(331.55f, -292.825f);

    /// <summary>
    /// 卡槽偏移量
    /// </summary>
    private readonly Vector3 seedChooseOffset = new(419.95f - 331.55f, -(-415.225f - -292.825f));

    [Header("卡槽")]
    public GameObject seedBank;

    [Header("选卡槽")]
    public GameObject seedChooserBoard;

    [Header("空槽")]
    public GameObject blank;

    /// <summary>
    /// 卡片预制体
    /// </summary>
    public GameObject defaultSeed;

    /// <summary>
    /// 选卡预制体
    /// </summary>
    public GameObject defaultSeedChooser;

    /// <summary>
    /// 已选列表
    /// </summary>
    public List<Seed> selectedSeedList;

    /// <summary>
    /// 可选种子数量
    /// </summary>
    private readonly int bankSize = 14;

    /// <summary>
    /// 当前选中的植物数量
    /// </summary>
    private int currentSize = 0;

    [SerializeField] private EventTrigger checkAlmanac;
    [SerializeField] private EventTrigger getLastCard;

    private readonly List<int> selectedCards = new();

    /// <summary>
    /// 可选植物列表
    /// </summary>
    private List<SeedData> plantList;

    /// <summary>
    /// 卡槽
    /// </summary>
    public Dictionary<int, SeedChoose> seedChooses = new();

    /// <summary>
    /// 空槽列表
    /// </summary>
    [SerializeField] private List<GameObject> blankList;

    [Header("原版固定卡组")]
    [SerializeField] private FactionConfig originPlantSeedDatas;
    [SerializeField] private FactionConfig originZombieSeedDatas;

    /// <summary>
    /// 阵营卡组生成的选卡槽对象
    /// </summary>
    private readonly List<GameObject> factionCardObjects = new();

    /// <summary>
    /// 原版卡组生成的选卡槽对象
    /// </summary>
    private readonly List<GameObject> originCardObjects = new();

    /// <summary>
    /// 是否已经初始化过阵营卡组
    /// </summary>
    private bool factionInitialized = false;

    [SerializeField] private GameObject originSeedButton;
    [SerializeField] private GameObject factionSeedButton;

    private Canvas canvas;

    public void Initialized(FactionConfig factionConfig)
    {
        canvas = GetComponent<Canvas>();

        bool isOriginFaction = factionConfig.playerFactionType == FactionType.DefaultPlant
            || factionConfig.playerFactionType == FactionType.DefaultZombie
            || factionConfig.playerFactionType == FactionType.Plant_Compaign
            || factionConfig.playerFactionType == FactionType.Zombie_Compaign;
        originSeedButton.SetActive(!isOriginFaction);
        factionSeedButton.SetActive(!isOriginFaction);

        plantList = factionConfig.seedDatas;

        if (factionConfig.playerFactionType == FactionType.DefaultPlant)
        {
            for (int i = 0; i < GlobalManager.Instance.unlockPlant.Length; i++)
            {
                // 如果当前卡片已解锁
                if (GlobalManager.Instance.unlockPlant[i])
                {
                    SpawnSeedCard(factionConfig, i, true);
                    continue;
                }

                GameObject blankObj = Instantiate(blank, seedChooserBoard.transform);
                factionCardObjects.Add(blankObj);
            }
        }
        else
        {
            for (int i = 0; i < factionConfig.seedDatas.Count; i++)
            {
                if (factionConfig.seedDatas[i] != null)
                    SpawnSeedCard(factionConfig, i, true);
                else
                {
                    GameObject blankObj = Instantiate(blank, seedChooserBoard.transform);
                    factionCardObjects.Add(blankObj);
                }
            }
        }

        factionInitialized = true;
        ShowFactionCardGroup();

        SetupCameraAndCanvas();

        RegisterEvent();
    }

    private void SetupCameraAndCanvas()
    {
        Camera mainCamera = Camera.main;
        Canvas canvas = GetComponent<Canvas>();
        canvas.worldCamera = mainCamera;
        canvas.planeDistance = -mainCamera.transform.position.z;
    }

    private void RegisterEvent()
    {
        // 为图鉴按钮注册事件
        EventTrigger.Entry entry = new()
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((date) =>
        {
            CheckAlmanac();
        });
        checkAlmanac.triggers.Add(entry);

        // 为获取上次卡片按钮注册事件
        entry = new()
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((date) =>
        {
            GetLastCard();
        });
        getLastCard.triggers.Add(entry);
    }

    private void SpawnSeedCard(FactionConfig factionConfig, int i, bool isFactionCard)
    {
        GameObject seedChooser = Instantiate(defaultSeedChooser, seedChooserBoard.transform);
        seedChooser.name = factionConfig.seedDatas[i].name;
        seedChooser.transform.Find("Background").GetComponent<Image>().sprite = factionConfig.seedDatas[i].background;
        seedChooser.transform.Find("Icon").GetComponent<Image>().sprite = factionConfig.seedDatas[i].icon;
        seedChooser.transform.Find("Cost").GetComponent<TMP_Text>().text = factionConfig.seedDatas[i].cost.ToString();

        SeedChoose seedChooserConfig = seedChooser.GetComponent<SeedChoose>();
        seedChooserConfig.titleText = factionConfig.seedDatas[i].objectName;
        seedChooserConfig.descriptionText = factionConfig.seedDatas[i].description;
        seedChooserConfig.cardID = factionConfig.seedDatas[i].id;
        seedChooserConfig.seedData = factionConfig.seedDatas[i];

        seedChooses[seedChooserConfig.cardID] = seedChooserConfig;

        if (isFactionCard)
            factionCardObjects.Add(seedChooser);
    }

    private void SpawnOriginSeedCard(SeedData seedData)
    {
        GameObject seedChooser = Instantiate(defaultSeedChooser, seedChooserBoard.transform);
        seedChooser.name = seedData.name;
        seedChooser.transform.Find("Background").GetComponent<Image>().sprite = seedData.background;
        seedChooser.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        seedChooser.transform.Find("Cost").GetComponent<TMP_Text>().text = seedData.cost.ToString();

        SeedChoose seedChooserConfig = seedChooser.GetComponent<SeedChoose>();
        seedChooserConfig.titleText = seedData.objectName;
        seedChooserConfig.descriptionText = seedData.description;
        seedChooserConfig.cardID = seedData.id;
        seedChooserConfig.seedData = seedData;

        seedChooses[seedChooserConfig.cardID] = seedChooserConfig;
        originCardObjects.Add(seedChooser);
    }

    /// <summary>
    /// 显示原版固定卡组
    /// </summary>
    public void ShowOriginCardGroup()
    {
        EnsureOriginCardsCreated();

        foreach (var obj in factionCardObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (var obj in originCardObjects)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

    /// <summary>
    /// 显示阵营卡组
    /// </summary>
    public void ShowFactionCardGroup()
    {
        if (!factionInitialized)
            return;

        foreach (var obj in originCardObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (var obj in factionCardObjects)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

    /// <summary>
    /// 确保原版卡组对象已经生成
    /// </summary>
    private void EnsureOriginCardsCreated()
    {
        if (originCardObjects.Count > 0)
            return;

        if (GameState.PlayerFaction == GameFaction.Plant)
            CreateSeedDatas(originPlantSeedDatas);
        else
            CreateSeedDatas(originZombieSeedDatas);

        foreach (var obj in originCardObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    private void CreateSeedDatas(FactionConfig factionConfig)
    {
        for (int i = 0; i < factionConfig.seedDatas.Count; i++)
        {
            if (factionConfig.seedDatas[i] == null)
                continue;

            SpawnOriginSeedCard(factionConfig.seedDatas[i]);
        }
    }

    private void CheckAlmanac()
    {
        GlobalManager.Instance.ui.OpenAlmanac();
    }

    private void GetLastCard()
    {
        foreach (var seed in GlobalManager.Instance.lastSeedChoosed)
        {
            if (seedChooses.ContainsKey(seed))
                ChooseSeed(seedChooses[seed]);
        }
    }

    public void ChooseSeed(SeedChoose seed)
    {
        if (seed == null)
            return;

        if (currentSize < bankSize)
        {
            if (!seed.Disable)
                StartCoroutine(ChooseSeedAnimation(seed));
        }
    }

    public void ChooseOriginSeed(SeedChoose seed)
    {
        if (seed == null)
            return;

        if (currentSize < bankSize)
        {
            StartCoroutine(ChooseSeedAnimation(seed));
        }
    }

    IEnumerator ChooseSeedAnimation(SeedChoose seed)
    {
        if (seed == null)
            yield break;

        // 使种子不可再次被选中
        seed.Disable = true;
        seed.disableMask.SetActive(seed.Disable);

        // 获取种子在卡槽中的位置
        int position = currentSize++;

        // 生成对应卡片
        GameObject obj = Instantiate(defaultSeed, transform);
        obj.transform.Find("Background").GetComponent<Image>().sprite = seed.seedData.background;
        obj.transform.Find("Background").GetComponent<Image>().color = seed.seedData.color;
        obj.transform.Find("Icon").GetComponent<Image>().sprite = seed.seedData.icon;
        obj.transform.Find("Cost").GetComponent<TMP_Text>().text = seed.seedData.cost.ToString();

        Seed objSeed = obj.GetComponent<Seed>();
        objSeed.seedData = seed.seedData;
        objSeed.unit = seed.seedData.prefab;
        objSeed.cost = seed.seedData.cost;
        objSeed.disable = obj.transform.Find("Disable").gameObject;
        objSeed.disable.SetActive(false);
        objSeed.coolDownImage = obj.transform.Find("Cooldown").GetComponent<Image>();
        objSeed.cooldown = seed.seedData.cooldown;

        GameEvents.OnGameStart += objSeed.StartGame;

        if (!objSeed.unit.TryGetComponent(out BaseSkill _))
            objSeed.SeedChooseName = seed.seedData.prefab.name.Replace("(Clone)", "");
        else
            objSeed.SkillName = seed.seedData.prefab.name.Replace("(Clone)", "");

        objSeed.originRank = config.originPlantRank;
        objSeed.LevelConfig = config;
        objSeed.titleText = seed.seedData.objectName;

        selectedSeedList.Add(objSeed);

        // 获取卡片的 RectTransform
        RectTransform objTransform = obj.GetComponent<RectTransform>();

        // 设置卡片定点
        objTransform.anchorMin = new Vector3(0, 1);
        objTransform.anchorMax = new Vector3(0, 1);

        // 获取卡片位置
        objTransform.position = seed.transform.GetComponent<RectTransform>().position;
        objTransform.localScale = new Vector3(1.7f, 1.7f, 1.7f);
        objTransform.DOAnchorPos(currentChoosePos, 0.1f).SetLink(gameObject);

        // 将下一张卡片的位置后移
        currentChoosePos.x += seedOffset;

        yield return new WaitForSeconds(0.1f);

        // 将卡片放入卡槽
        obj.transform.SetParent(seedBank.transform);
        objTransform.localScale = new Vector3(1, 1, 1);

        // 销毁最后面的一个空槽（相当于销毁当前格）
        Destroy(seedBank.transform.GetChild(bankSize - 1).gameObject);

        // 设置卡片的位置
        obj.transform.SetSiblingIndex(position);

        // 播放声音
        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX("tap" + randomSound);

        selectedCards.Add(seed.cardID);
    }

    private void ChooseOriginSeed(SeedData seedData)
    {
        int position = currentSize++;

        GameObject obj = Instantiate(defaultSeed, seedBank.transform);
        obj.transform.Find("Background").GetComponent<Image>().sprite = seedData.background;
        obj.transform.Find("Background").GetComponent<Image>().color = seedData.color;
        obj.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        obj.transform.Find("Cost").GetComponent<TMP_Text>().text = seedData.cost.ToString();

        Seed objSeed = obj.GetComponent<Seed>();
        objSeed.seedData = seedData;
        objSeed.unit = seedData.prefab;
        objSeed.cost = seedData.cost;
        objSeed.disable = obj.transform.Find("Disable").gameObject;
        objSeed.disable.SetActive(false);
        objSeed.coolDownImage = obj.transform.Find("Cooldown").GetComponent<Image>();
        objSeed.cooldown = seedData.cooldown;

        if (!objSeed.unit.TryGetComponent(out BaseSkill _))
            objSeed.SeedChooseName = seedData.prefab.name.Replace("(Clone)", "");
        else
            objSeed.SkillName = seedData.prefab.name.Replace("(Clone)", "");

        objSeed.originRank = config.originPlantRank;
        objSeed.LevelConfig = config;
        objSeed.titleText = seedData.objectName;

        // 获取卡片的 RectTransform
        RectTransform objTransform = obj.GetComponent<RectTransform>();

        // 设置卡片定点
        objTransform.anchorMin = new Vector3(0, 1);
        objTransform.anchorMax = new Vector3(0, 1);

        // 将下一张卡片的位置后移
        currentChoosePos.x += seedOffset;

        Destroy(seedBank.transform.GetChild(bankSize - 1).gameObject);

        obj.transform.SetSiblingIndex(position);
    }

    public void CancelSeed(Seed seed)
    {
        if (seed == null || !selectedSeedList.Contains(seed))
            return;

        StartCoroutine(CancelSeedAnimation(seed));
    }

    IEnumerator CancelSeedAnimation(Seed seed)
    {
        if (seed == null)
            yield break;

        string seedCardName = seed.SeedChooseName;
        if (seedCardName == "" || seedCardName.Trim() == "")
            seedCardName = seed.SkillName;

        if (seedCardName == "" || seedCardName.Trim() == "")
            yield break;

        Transform seedCard = seedChooserBoard.transform.Find(seedCardName);
        if (seedCard == null)
            yield break;

        // 获取种子在选卡槽的卡片
        SeedChoose seedChoose = seedCard.GetComponent<SeedChoose>();

        // 获取对应选卡槽卡片在选卡槽的相对位置
        Vector3 returnPos = seedChoose.GetComponent<RectTransform>().anchoredPosition;

        // 转换卡片的相对坐标
        returnPos = AnchoredSwitcher(returnPos);

        // 将卡片从卡槽中抽出
        seed.transform.SetParent(transform);
        selectedSeedList.Remove(seed);
        seed.GetComponent<RectTransform>().DOAnchorPos(returnPos, 0.1f).SetLink(gameObject);

        // 生成一个空槽
        GameObject blank = Instantiate(this.blank, seedBank.transform);
        blank.transform.localScale = new Vector3(1, 1, 1);

        currentSize--;
        currentChoosePos.x -= seedOffset;

        yield return new WaitForSeconds(0.1f);

        // 使选卡槽的对应卡片可被选中
        seedChoose.Disable = false;
        seedChoose.disableMask.SetActive(seedChoose.Disable);

        if (seed.gameObject.activeInHierarchy)
            Destroy(seed.gameObject);

        selectedCards.Remove(seedChoose.cardID);
    }

    /// <summary>
    /// 将卡片在选卡槽的相对坐标转为世界坐标
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    private Vector2 AnchoredSwitcher(Vector2 pos)
    {
        // 第一张卡在卡槽中的相对位置
        Vector2Int firstAnchoredPos = new(45, -80);
        int x = ((int)pos.x - firstAnchoredPos.x) / 52;
        int y = ((int)pos.y - firstAnchoredPos.y) / 72;

        return firstSeedChooseCard + new Vector3(seedChooseOffset.x * x, seedChooseOffset.y * y);
    }

    public void StoreSelectedCardList()
    {
        GlobalManager.Instance.lastSeedChoosed = selectedCards;
    }

    public void ChooseOriginSeed(int[] originList)
    {
        foreach (var id in originList)
        {
            ChooseOriginSeed(plantList[id]);
        }
    }

    public void FrontCanvas()
    {
        canvas.sortingLayerName = "UI";
    }

    public void BehindCanvas()
    {
        canvas.sortingLayerName = "Default";
    }

    public void RestoreCards(List<SeedData> seeds)
    {
        if (seeds == null)
            return;

        for (int i = 0; i < seeds.Count; i++)
        {
            SeedData data = seeds[i];
            if (data == null)
                continue;

            foreach (var pair in seedChooses)
            {
                SeedChoose choose = pair.Value;
                if (choose == null || choose.seedData != data)
                    continue;

                choose.Disable = true;
                choose.disableMask.SetActive(true);
                ChooseOriginSeed(choose);
                break;
            }
        }
    }
}
