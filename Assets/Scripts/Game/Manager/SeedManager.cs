using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    private Vector3 currentChoosePos;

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

    [Header("全量卡池（锁卡槽用，卡组里没有的卡也能塞进卡槽）")]
    [SerializeField] private List<SeedData> seedCatalog = new();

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

    private readonly Dictionary<int, Seed> selectedCards = new();

    /// <summary>
    /// 可选植物列表
    /// </summary>
    private readonly Dictionary<int, SeedData> plantList = new();

    /// <summary>
    /// 卡槽
    /// </summary>
    public Dictionary<int, SeedChoose> seedChooses = new();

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

    private readonly List<SeedChoose> selectedableSeeds = new();

    /// <summary>
    /// 卡槽里还没被用掉的空槽
    /// </summary>
    private readonly List<GameObject> bankBlanks = new();

    /// <summary>
    /// 当前显示的那一组卡（factionCardObjects 或 originCardObjects）
    /// </summary>
    private List<GameObject> currentCardGroup;

    /// <summary>
    /// 卡片被取消时暂存的剩余冷却（cardID → 剩余秒数）
    /// </summary>
    private readonly Dictionary<int, float> cachedCooldowns = new();

    private Canvas canvas;

    public void Initialized(FactionConfig factionConfig)
    {
        canvas = GetComponent<Canvas>();

        plantList.Clear();

        bool isOriginFaction = factionConfig.playerFactionType == FactionType.DefaultPlant
            || factionConfig.playerFactionType == FactionType.DefaultZombie
            || factionConfig.playerFactionType == FactionType.Plant_Compaign
            || factionConfig.playerFactionType == FactionType.Zombie_Compaign;
        originSeedButton.SetActive(!isOriginFaction);
        factionSeedButton.SetActive(!isOriginFaction);

        foreach (var seed in factionConfig.seedDatas)
        {
            if (seed == null)
                continue;
            plantList.Add(seed.id, seed);
        }

        BuildBankBlanks();

        bool isDefaultPlant = factionConfig.playerFactionType == FactionType.DefaultPlant;

        int cardCount = isDefaultPlant
            ? GlobalManager.Instance.unlockPlant.Length
            : factionConfig.seedDatas.Count;

        for (int i = 0; i < cardCount; i++)
        {
            bool unlocked = !isDefaultPlant || GlobalManager.Instance.unlockPlant[i];
            SeedData data = i < factionConfig.seedDatas.Count ? factionConfig.seedDatas[i] : null;

            if (unlocked && data != null)
                CreateSeedCard(data, factionCardObjects);
            else
                factionCardObjects.Add(Instantiate(blank, seedChooserBoard.transform));
        }
        currentChoosePos = GetNextBlankAnchoredPos();

        factionInitialized = true;
        ShowFactionCardGroup();

        SetupCameraAndCanvas();

        RegisterEvent();
    }

    /// <summary>
    /// 下一张卡该放的位置（卡槽第 currentSize 格）
    /// </summary>
    private Vector2 GetNextBlankAnchoredPos()
    {
        if (bankBlanks.Count == 0)
            return Vector2.zero;
        return bankBlanks[0].GetComponent<RectTransform>().anchoredPosition;
    }

    private void SetupCameraAndCanvas()
    {
        Camera mainCamera = Camera.main;

        canvas = GetComponent<Canvas>();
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

    private SeedChoose CreateSeedCard(SeedData data, List<GameObject> container)
    {
        GameObject seedChooser = Instantiate(defaultSeedChooser, seedChooserBoard.transform);
        seedChooser.name = data.name;
        seedChooser.transform.Find("Background").GetComponent<Image>().sprite = data.background;
        seedChooser.transform.Find("Icon").GetComponent<Image>().sprite = data.icon;
        seedChooser.transform.Find("Cost").GetComponent<TMP_Text>().text = data.cost.ToString();

        SeedChoose seedChooserConfig = seedChooser.GetComponent<SeedChoose>();
        seedChooserConfig.titleText = data.objectName;
        seedChooserConfig.descriptionText = data.description;
        seedChooserConfig.cardID = data.id;
        seedChooserConfig.seedData = data;

        seedChooses[seedChooserConfig.cardID] = seedChooserConfig;
        container.Add(seedChooser);

        return seedChooserConfig;
    }

    /// <summary>
    /// 显示原版固定卡组
    /// </summary>
    public void ShowOriginCardGroup()
    {
        EnsureOriginCardsCreated();

        ShowGroup(originCardObjects, factionCardObjects);
    }

    /// <summary>
    /// 显示阵营卡组
    /// </summary>
    public void ShowFactionCardGroup()
    {
        if (!factionInitialized)
            return;

        ShowGroup(factionCardObjects, originCardObjects);
    }

    /// <summary>
    /// 切换显示的卡组，并同步可选卡列表
    /// </summary>
    private void ShowGroup(List<GameObject> show, List<GameObject> hide)
    {
        foreach (var obj in hide)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (var obj in show)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        currentCardGroup = show;
        RebuildSelectableSeeds();
    }

    /// <summary>
    /// 按当前显示的卡组重建可选卡列表
    /// </summary>
    private void RebuildSelectableSeeds()
    {
        selectedableSeeds.Clear();

        if (currentCardGroup == null)
            return;

        foreach (var obj in currentCardGroup)
        {
            if (obj != null && obj.TryGetComponent(out SeedChoose choose))
                selectedableSeeds.Add(choose);
        }
    }

    /// <summary>
    /// 把两组卡片的禁用状态全部清掉
    /// </summary>
    private void ResetAllCardDisabled()
    {
        ResetGroupCardDisabled(factionCardObjects);
        ResetGroupCardDisabled(originCardObjects);
    }

    private void ResetGroupCardDisabled(List<GameObject> group)
    {
        foreach (var obj in group)
        {
            if (obj == null)
                continue;

            if (!obj.TryGetComponent(out SeedChoose choose))
                continue;

            choose.Disable = false;
            choose.disableMask.SetActive(false);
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

            CreateSeedCard(factionConfig.seedDatas[i], originCardObjects);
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
            if (!seedChooses.TryGetValue(seed, out SeedChoose choose) || choose == null)
                continue;

            if (!choose.gameObject.activeInHierarchy)
                continue;

            ChooseSeed(choose);
        }
    }

    public void ChooseSeed(SeedChoose seed)
    {
        if (seed == null || seed.Disable)
            return;

        if (currentSize < bankSize)
            StartCoroutine(ChooseSeedAnimation(seed, true, true));
    }

    public void ChooseOriginSeed(SeedChoose seed, bool locked = false)
    {
        if (seed == null)
            return;

        if (currentSize < bankSize)
            StartCoroutine(ChooseSeedAnimation(seed, false, true, locked));
    }

    private IEnumerator ChooseSeedAnimation(SeedChoose seed, bool checkDisable, bool animated, bool originLocked = false)
    {
        if (seed == null) yield break;
        if (checkDisable && seed.Disable) yield break;

        seed.Disable = true;
        seed.disableMask.SetActive(seed.Disable);

        // 目标空槽（卡槽里的第一个空槽）
        GameObject targetBlank = bankBlanks.Count > 0 ? bankBlanks[0] : null;
        int position = currentSize++;

        // 生成卡片：先挂到 Canvas 根节点，避免布局干扰
        GameObject obj = Instantiate(defaultSeed, animated ? transform : seedBank.transform);
        ConfigureSeedCard(obj, seed.seedData);
        Seed objSeed = obj.GetComponent<Seed>();
        objSeed.originLocked = originLocked;
        if (cachedCooldowns.TryGetValue(seed.cardID, out float remain))
        {
            objSeed.RestoreCooldown(remain);
            cachedCooldowns.Remove(seed.cardID);
        }
        selectedSeedList.Add(objSeed);

        RectTransform objTransform = obj.GetComponent<RectTransform>();

        if (animated && targetBlank != null)
        {
            objTransform.anchorMin = new Vector2(0, 1);
            objTransform.anchorMax = new Vector2(0, 1);
            objTransform.pivot = new Vector2(0.5f, 0.5f);

            Vector2 startPos = GetPivotAnchoredPosInParent(
                seed.GetComponent<RectTransform>(),
                (RectTransform)transform);
            objTransform.anchoredPosition = startPos;
            objTransform.localScale = new Vector3(1.7f, 1.7f, 1.7f);

            Vector2 endPos = GetPivotAnchoredPosInParent(
                targetBlank.GetComponent<RectTransform>(),
                (RectTransform)transform);

            yield return objTransform.DOAnchorPos(endPos, 0.1f)
                .SetLink(gameObject)
                .WaitForCompletion();

            if (obj == null) yield break;

            obj.transform.SetParent(seedBank.transform);
            objTransform.anchorMin = new Vector2(0, 1);
            objTransform.anchorMax = new Vector2(0, 1);
            objTransform.anchoredPosition =
                targetBlank.GetComponent<RectTransform>().anchoredPosition;
            objTransform.localScale = Vector3.one;
        }
        else
        {
            obj.transform.SetParent(seedBank.transform);
            objTransform.anchorMin = new Vector2(0, 1);
            objTransform.anchorMax = new Vector2(0, 1);
            if (targetBlank != null)
                objTransform.anchoredPosition =
                    targetBlank.GetComponent<RectTransform>().anchoredPosition;
            objTransform.localScale = Vector3.one;
        }

        DestroyLastBlankSlot();

        if (obj == null) yield break;

        obj.transform.SetSiblingIndex(position);

        if (animated)
        {
            int randomSound = Random.Range(1, 3);
            AudioManager.Instance.sfxPool.PlaySFX("tap" + randomSound);
        }

        if (!selectedCards.ContainsKey(seed.cardID))
            selectedCards.Add(seed.cardID, objSeed);
    }

    private void ConfigureSeedCard(GameObject obj, SeedData seedData)
    {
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

        GameEvents.OnGameStart += objSeed.StartGame;
    }

    private void DestroyLastBlankSlot()
    {
        if (bankBlanks.Count == 0)
            return;

        GameObject last = bankBlanks[^1];
        bankBlanks.RemoveAt(bankBlanks.Count - 1);

        if (last != null)
            Destroy(last);
    }

    /// <summary>
    /// 清空卡槽并铺满空槽
    /// </summary>
    /// <param name="occupied">已经占住卡槽的格数（锁卡槽带来的卡），这些格不铺空槽</param>
    private void BuildBankBlanks(int occupied = 0)
    {
        foreach (Transform child in seedBank.transform)
        {
            // 锁卡槽带来的卡不能被清掉
            if (occupied > 0 && child.TryGetComponent(out Seed lockedSeed) && lockedSeed.originLocked)
                continue;

            Destroy(child.gameObject);
        }

        bankBlanks.Clear();

        for (int i = occupied; i < bankSize; i++)
        {
            GameObject blankObj = Instantiate(blank, seedBank.transform);

            bankBlanks.Add(blankObj);
        }

        currentSize = occupied;
        currentChoosePos = GetNextBlankAnchoredPos();
    }

    public void CancelSeed(Seed seed)
    {
        if (seed == null || !selectedSeedList.Contains(seed))
            return;

        // 锁卡槽带来的卡不允许取消
        if (seed.originLocked)
        {
            AudioManager.Instance.sfxPool.PlaySFX("buzzer");
            return;
        }

        StartCoroutine(CancelSeedAnimation(seed));
    }

    IEnumerator CancelSeedAnimation(Seed seed)
    {
        if (seed == null) yield break;

        string seedCardName = seed.SeedChooseName;
        if (string.IsNullOrWhiteSpace(seedCardName))
            seedCardName = seed.SkillName;
        if (string.IsNullOrWhiteSpace(seedCardName))
            yield break;

        Transform seedCard = seedChooserBoard.transform.Find(seedCardName);
        if (seedCard == null) yield break;

        SeedChoose seedChoose = seedCard.GetComponent<SeedChoose>();

        // 目标：选卡槽卡片左上角在 Canvas 坐标系下的 anchoredPosition
        Vector2 returnPos = GetPivotAnchoredPosInParent(
            seedChoose.GetComponent<RectTransform>(),
            (RectTransform)transform);

        // 把卡片从卡槽抽出，挂到 Canvas
        RectTransform seedRect = seed.GetComponent<RectTransform>();
        seed.transform.SetParent(transform, true);
        selectedSeedList.Remove(seed);

        // 当前卡片在 Canvas 下的 anchoredPosition 作为起点
        // SetParent(worldPositionStays:true) 后 anchoredPosition 已自动换算好
        seedRect.DOAnchorPos(returnPos, 0.1f).SetLink(gameObject);

        // 生成空槽
        GameObject blank = Instantiate(this.blank, seedBank.transform);
        bankBlanks.Add(blank);

        currentSize--;
        currentChoosePos = GetNextBlankAnchoredPos();

        RectTransform blankRect = blank.GetComponent<RectTransform>();
        blankRect.anchorMin = new Vector2(0, 1);
        blankRect.anchorMax = new Vector2(0, 1);
        blankRect.anchoredPosition = currentChoosePos; // 若改成 Vector2 版本则天然正确
        blankRect.localScale = Vector3.one;

        yield return new WaitForSeconds(0.1f);

        seedChoose.Disable = false;
        seedChoose.disableMask.SetActive(seedChoose.Disable);

        cachedCooldowns[seedChoose.cardID] = seed.currentCooldown;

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
        GlobalManager.Instance.lastSeedChoosed.Clear();
        foreach (var id in selectedCards.Keys)
        {
            GlobalManager.Instance.lastSeedChoosed.Add(id);
        }
    }

    public void ChooseOriginSeed(int[] originList)
    {
        if (originList == null)
            return;

        foreach (var id in originList)
        {
            SeedData data = FindSeedData(id);

            if (data == null)
            {
                Debug.LogWarning($"[锁卡] 找不到 id={id} 的种子（卡组和全量卡池里都没有）");
                continue;
            }

            if (!seedChooses.TryGetValue(data.id, out SeedChoose choose) || choose == null)
            {
                // 卡组里没有、选卡槽里也没建，这里临时补一张灰卡当作来源
                choose = CreateSeedCard(data, factionCardObjects);
                choose.Disable = true;

                if (choose.disableMask != null)
                    choose.disableMask.SetActive(true);

                Debug.Log($"[锁卡] 为 {data.name} 动态补建了一张选卡槽卡片");
            }

            ChooseOriginSeed(choose, true);      // 锁卡：玩家不能取消
        }
    }

    /// <summary>
    /// 先在本关卡组里找，找不到就去全量卡池里找
    /// </summary>
    private SeedData FindSeedData(int id)
    {
        if (plantList.TryGetValue(id, out SeedData data) && data != null)
            return data;

        foreach (var seed in seedCatalog)
        {
            if (seed != null && seed.id == id)
                return seed;
        }

        return null;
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

        foreach (SeedData data in seeds)
        {
            if (data == null)
                continue;

            if (seedChooses.TryGetValue(data.id, out SeedChoose choose) && choose != null)
            {
                choose.Disable = true;
                choose.disableMask.SetActive(true);
                ChooseOriginSeed(choose);
            }
        }
    }

    public void RestoreCardCooldowns(List<int> cardIds, List<float> cooldowns)
    {
        if (cardIds == null || cooldowns == null)
            return;

        foreach (Seed seed in selectedSeedList)
        {
            if (seed == null || seed.seedData == null)
                continue;

            int index = cardIds.IndexOf(seed.seedData.id);
            if (index < 0 || index >= cooldowns.Count)
                continue;

            seed.RestoreCooldown(cooldowns[index]);
        }
    }

    /// <summary>
    /// 按存档里的卡牌 id 恢复卡槽（礼盒这种不在卡组里的卡，从全量卡池里找并补建选卡槽）
    /// </summary>
    public void RestoreCardsByIds(List<int> ids, bool locked = false)
    {
        if (ids == null)
            return;

        foreach (int id in ids)
        {
            SeedData data = FindSeedData(id);
            if (data == null)
            {
                Debug.LogWarning($"[存档] 找不到 id={id} 的种子，跳过");
                continue;
            }

            if (!seedChooses.TryGetValue(id, out SeedChoose choose) || choose == null)
            {
                choose = CreateSeedCard(data, factionCardObjects);
                choose.Disable = true;
                if (choose.disableMask != null)
                    choose.disableMask.SetActive(true);
            }

            ChooseOriginSeed(choose, locked);
        }
    }

    public void RandomChooseSeed()
    {
        StopAllCoroutines();

        foreach (var seed in selectedSeedList.ToList())
        {
            if (seed == null) continue;
            if (seed.originLocked) continue;

            selectedSeedList.Remove(seed);
            selectedCards.Remove(seed.seedData.id);
            seed.transform.SetParent(transform);
            Destroy(seed.gameObject);
        }

        int occupied = selectedSeedList.Count;

        BuildBankBlanks(occupied);
        ResetAllCardDisabled();

        // 锁卡的来源卡片要保持禁用，防止随机抽到重复
        foreach (var seed in selectedSeedList)
        {
            if (seed == null || !seed.originLocked)
                continue;

            if (seedChooses.TryGetValue(seed.seedData.id, out SeedChoose lockedChoose) && lockedChoose != null)
            {
                lockedChoose.Disable = true;

                if (lockedChoose.disableMask != null)
                    lockedChoose.disableMask.SetActive(true);
            }
        }

        for (int i = occupied; i < bankSize; i++)
        {
            var available = selectedableSeeds.Where(s => s != null && !s.Disable).ToList();
            if (available.Count == 0) break;

            SeedChoose pick = available[Random.Range(0, available.Count)];

            pick.Disable = true;
            pick.disableMask.SetActive(true);

            GameObject targetBlank = bankBlanks.Count > 0 ? bankBlanks[0] : null;
            if (targetBlank == null) break;

            int position = currentSize++;
            Vector2 endAnchoredPos = targetBlank.GetComponent<RectTransform>().anchoredPosition;

            bankBlanks.RemoveAt(0);
            Destroy(targetBlank);

            // 直接生成卡片到卡槽，不做飞行动画
            GameObject obj = Instantiate(defaultSeed, seedBank.transform);
            ConfigureSeedCard(obj, pick.seedData);
            Seed objSeed = obj.GetComponent<Seed>();
            if (cachedCooldowns.TryGetValue(pick.cardID, out float remain))
            {
                objSeed.RestoreCooldown(remain);
                cachedCooldowns.Remove(pick.cardID);
            }
            selectedSeedList.Add(objSeed);

            RectTransform objTransform = obj.GetComponent<RectTransform>();
            objTransform.anchorMin = new Vector2(0, 1);
            objTransform.anchorMax = new Vector2(0, 1);
            objTransform.anchoredPosition = endAnchoredPos;
            objTransform.localScale = Vector3.one;
            obj.transform.SetSiblingIndex(position);

            if (!selectedCards.ContainsKey(pick.cardID))
                selectedCards.Add(pick.cardID, objSeed);
        }
    }

    /// <summary>
    /// 求 target 的 pivot 世界位置在 moverParent 坐标系下的 anchoredPosition
    /// 前提：mover 的锚点是左上角 (0,1)
    /// </summary>
    public static Vector2 GetPivotAnchoredPosInParent(RectTransform target, RectTransform moverParent)
    {
        // target 的 pivot 世界坐标
        Vector3 targetPivotWorld = target.position;

        // 转成 moverParent 的局部坐标（相对 pivot）
        Vector2 localPos = moverParent.InverseTransformPoint(targetPivotWorld);

        // 局部坐标 -> 相对左上角锚点的 anchoredPosition
        Rect pr = moverParent.rect;
        Vector2 anchorTopLeftLocal = new(
            -pr.width * moverParent.pivot.x,
             pr.height * (1f - moverParent.pivot.y));
        return localPos - anchorTopLeftLocal;
    }
}
