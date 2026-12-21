#region using
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#endregion

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        InputManager.Instance.gameInput.GamePlay.ShowHealthBar.performed += OnShowHealthBar;
        GameEvents.OnGameStart += GameStart;
        GameEvents.OnGameStart += ZombieSpawnerSummon;

        seedChooserHiddenPos = seedChooser.anchoredPosition;
    }

    #region UI
    /// <summary>
    /// 传送带
    /// </summary>
    public RectTransform conveyorBelt;
    /// <summary>
    /// 种子卡槽
    /// </summary>
    public RectTransform seedBank;
    /// <summary>
    /// 种子选取槽
    /// </summary>
    public RectTransform seedChooser;
    private Vector2 seedChooserHiddenPos;
    /// <summary>
    /// 游戏结束界面
    /// </summary>
    [SerializeField] private GameObject gameOverBoard;
    /// <summary>
    /// 开始按钮
    /// </summary>
    [SerializeField] private StartButton startButton;
    /// <summary>
    /// 时缓按钮
    /// </summary>
    [SerializeField] private Button timeDecelerationButton;
    /// <summary>
    /// 血量显示按钮
    /// </summary>
    [SerializeField] private Button showHealthBarButton;

    [SerializeField] private Canvas levelCanvas;

    [SerializeField] private GameObject plantUI;
    [SerializeField] private GameObject zombieUI;
    [SerializeField] private GameObject nextMapButton;

    [SerializeField] private GameObject poolShadow;

    [SerializeField] private LevelInfo levelInfo;
    #endregion

    /// <summary>
    /// 网格，用于运行时给 GridManager 赋值 grid
    /// </summary>
    [SerializeField] private Grid grid;
    [SerializeField] private Grid assistGrid;

    private bool isStart;
    public bool IsStart
    {
        get => isStart;
        set
        {
            isStart = value;

            if (value)
                selectingCard = false;
        }
    }

    public bool inStartAnimating;

    /// <summary>
    /// 初始植物列表
    /// </summary>
    [SerializeField] private GameObject[] originPlantList;

    /// <summary>
    /// 僵尸生成器
    /// </summary>
    public ZombieSpawner zombieSpawner;
    /// <summary>
    /// 植物指挥官
    /// </summary>
    [HideInInspector] public PlantCommander plantCommander;
    /// <summary>
    /// 僵尸指挥官
    /// </summary>
    [HideInInspector] public ZombieCommander zombieCommander;
    /// <summary>
    /// 胜利奖杯
    /// </summary>
    [SerializeField] private GameObject trophy;
    /// <summary>
    /// 是否生成奖杯
    /// </summary>
    public bool spawnTrophy;
    /// <summary>
    /// 关卡配置
    /// </summary>
    public LevelConfig levelConfig;

    private bool lastWaveSpawn;
    public bool LastWaveSpawn
    {
        get => lastWaveSpawn;
        set
        {
            lastWaveSpawn = value;

            if (zombieSpawner == null)
                return;

            foreach (var pair in zombieSpawner.zombieList)
            {
                if (pair.Value != null)
                    SubscribeForLastWaveZombie(pair.Value);
            }
        }
    }

    public TMP_Text plantRemainText;

    private bool plantCommanderDie;
    public bool PlantCommanderDie
    {
        get => plantCommanderDie;
        set
        {
            plantCommanderDie = value;

            if (plantCommander == null)
                return;

            foreach (var pair in plantCommander.plantList)
            {
                if (pair.Value != null)
                    SubscribeForFinalPlant(pair.Value);
            }
        }
    }

    public Light2D ambientLighting;

    private Coroutine selectedSeedCoroutine;

    public bool selectedSeed;
    public bool selectedProp;

    /// <summary>
    /// 副官
    /// </summary>
    public AdjutantType adjutant;
    public Color adjutantColor;

    [SerializeField] private Transform map;
    public Dictionary<int, GameObject> rows = new();

    public GameObject seedRoot;
    [SerializeField] private GameObject defaultDisposableSeed;
    [SerializeField] private GameObject defaultParachSeed;
    [SerializeField] private SeedData rainSeed;

    private int reforcementCount = 0;

    public bool eliteReverseTeamEffect;

    /// <summary>
    /// 正在选卡
    /// </summary>
    private bool selectingCard;

    private IEnumerator ShowText(string[] texts, Color color)
    {
        foreach (var text in texts)
        {
            TextController.Instance.ShowText(text, color);
            yield return new WaitForSeconds(1f);
        }
    }

    [SerializeField] private TMP_Text levelName;
    private Tween levelNameTween;

    private int houseHealth;
    public int HouseHealth
    {
        get => houseHealth;
        set
        {
            houseHealth = value;
            houseHealthText.text = houseHealth.ToString();
        }
    }
    [SerializeField] private TMP_Text houseHealthText;
    private const int enterHousePayForPlant = 1000;

    [SerializeField] private Material backgroundMaterial;

    #region 初始化
    private void OnEnable()
    {
        // 注册事件
        GameEvents.OnSunManagerInitial += NatureSunGenerate;
        GameEvents.OnReturnToMenu += SaveSurvival;

        SetupCameraAndCanvas();

        // 重置一些变量
        ResetVariable();

        LoadLevelPackage();

        SettingExtraInfo();

        BuildBackground();

        DisplayLevelName();

        // 生成墓碑
        TombstoneManager.Instance.SpawnOriginTombstone(levelConfig);

        if (GlobalManager.Instance.pendingSwitch)
        {
            StartCoroutine(FastStart());
        }
        else
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.EstablishingBattleFieldControl);

            if (levelConfig.taskBrief != null)
            {
                string location = levelConfig.taskBrief.location?.Trim();
                string date = levelConfig.taskBrief.date?.Trim();

                if (!string.IsNullOrEmpty(location) || !string.IsNullOrEmpty(date))
                {
                    TextController.Instance.ShowText($"- {location}，{date}", adjutantColor);
                }
            }

            TextController.Instance.ShowText($"当前难度：{DifficultManager.Instance.GetDisplayDifficultConfig().difficultName}", adjutantColor);
            StartSeedSelection();
        }

        if (levelConfig.levelMechanisms != null && levelConfig.levelMechanisms.Count > 0)
        {
            foreach (var levelMechanism in levelConfig.levelMechanisms)
            {
                Instantiate(levelMechanism);
            }
        }

        if (levelConfig.reinforcementPlants.Count > 0)
            zombieSpawner.OnWaveChanged += RainforcePlant;
    }

    private void RainforcePlant()
    {
        if (reforcementCount >= levelConfig.reinforcementPlants.Count)
            return;

        if (ZombieSpawner.Instance.Wave == levelConfig.reinforcementPlants[reforcementCount].wave)
        {
            ReforcementPlant(levelConfig.reinforcementPlants[reforcementCount].plants);
            if (levelConfig.reinforcementPlants[reforcementCount].adjutantText.Length > 0)
            {
                AudioManager.Instance.adjutant.PlaySound(AdjutantSound.ReinforcementsHaveArrived);
                StartCoroutine(ShowText(levelConfig.reinforcementPlants[reforcementCount].adjutantText, adjutantColor));
            }
            reforcementCount++;
        }
    }

    private void SettingExtraInfo()
    {
        bool hasTask = levelConfig.taskBrief != null
            && levelConfig.taskBrief.tasks != null
            && levelConfig.taskBrief.tasks.Count != 0;
        levelInfo.gameObject.SetActive(hasTask);
        if (hasTask)
            levelInfo.InitializedContent(levelConfig.taskBrief);
        bool hasMultipleMap = levelConfig.mapConfig.maps.Count > 1;
        nextMapButton.SetActive(hasMultipleMap);
        if (levelConfig.gameFaction == GameFaction.Plant)
            HouseHealth = 1;
        else
        {
            switch (DifficultManager.currentDifficult)
            {
                case 1:
                case 2:
                    HouseHealth = levelConfig.houseHealth;
                    break;
                case 3:
                    HouseHealth = (int)(levelConfig.houseHealth * 1.2f);
                    break;
                case 4:
                    HouseHealth = (int)(levelConfig.houseHealth * 1.5f);
                    break;
                case 5:
                    HouseHealth = levelConfig.houseHealth * 2;
                    break;
            }
        }
        bool extraHouseHealth = houseHealth > 1;
        houseHealthText.gameObject.SetActive(extraHouseHealth);
    }

    private void AllocateLevelConfig()
    {
        GridManager.grid = grid;
        GridManager.assistGrid = assistGrid;
        SeedManager.Instance.config = levelConfig;
        GridManager.Instance.Config = levelConfig;
        ambientLighting.color = levelConfig.lightColor;
        zombieSpawner.LevelConfig = levelConfig;
        SunManager.Instance.Config = levelConfig;
        startButton.levelConfig = levelConfig;
        TextController.Instance.LevelConfig = levelConfig;
        LevelRecorder recorder = gameObject.AddComponent<LevelRecorder>();
        recorder.Initialized(levelConfig);
    }

    private void ResetVariable()
    {
        GameState.IsGameOver = false;
        spawnTrophy = false;
        lastWaveSpawn = false;
        selectedSeed = false;
        isStart = false;

        // 将全局变量中的游戏中设为 false
        GlobalManager.Instance.InTheGame = false;

        // 清理唯一性单位
        GameState.ClearUnitCounts();

        reforcementCount = 0;
    }

    private void DisplayLevelName()
    {
        levelName.text = levelConfig.levelName;
        levelName.color = Color.white;
        levelNameTween?.Kill();
        levelNameTween = levelName.DOColor(new Color(1, 1, 1, 0), 0.5f).SetDelay(1f).SetLink(gameObject);
    }

    private void LoadLevelPackage()
    {
        LevelPackage levelPackage = GlobalManager.Instance.currentLevelPackage;
        // 从全局管理中获取当前关卡配置
        if (GlobalManager.Instance.pendingSwitch && GlobalManager.Instance.pendingLevelConfig != null)
            levelConfig = GlobalManager.Instance.pendingLevelConfig;
        else
            levelConfig = levelPackage.levelConfig;
        GameState.PlayerFaction = levelPackage.factionConfig.playerFaction;
        // 分配关卡配置
        AllocateLevelConfig();
        AdjutantType adjutantType = levelPackage.Adjutant;
        adjutant = adjutantType;
        AudioManager.Instance.adjutant.adjutantIndex = adjutantType;
        adjutantColor = levelPackage.adjutantColor;
        SeedManager.Instance.Initialized(levelPackage.factionConfig);
        var props = FindObjectsOfType<PropMovement>();
        foreach (var prop in props)
            prop.Initialized();
    }

    private void BuildBackground()
    {
        int mapCount = levelConfig.mapConfig.maps.Count;
        for (int i = 0; i < mapCount; i++)
        {
            MapConfig.Map map = levelConfig.mapConfig.maps[i];
            GameObject newMap = new()
            {
                name = "background" + i,
                layer = LayerMask.NameToLayer("Global")
            };
            newMap.transform.SetParent(this.map);
            SpriteRenderer renderer = newMap.AddComponent<SpriteRenderer>();
            renderer.sprite = map.mapSprite;
            renderer.sharedMaterial = backgroundMaterial;
            newMap.transform.SetPositionAndRotation(map.mapPosition, Quaternion.identity);
            newMap.transform.localScale = Vector3.one * map.mapScale;
            if (map.hasPool)
            {
                GameObject pool = new()
                {
                    name = "pool",
                    layer = LayerMask.NameToLayer("Pool")
                };
                pool.transform.SetParent(newMap.transform);
                pool.transform.SetLocalPositionAndRotation(map.poolPosition, Quaternion.identity);
                pool.transform.localScale = map.poolScale;
                pool.AddComponent<BoxCollider2D>().isTrigger = true;
                SpriteMask poolMask = pool.AddComponent<SpriteMask>();
                poolMask.sprite = Resources.Load<Sprite>("Sprites/Square");
                poolMask.isCustomRangeActive = true;
                poolMask.frontSortingOrder = 3;
                Instantiate(poolShadow, newMap.transform);
            }
        }
        if (levelConfig.raining)
        {
            GlobalManager.Instance.Rain();
        }
    }

    private void SpawnPreviewZombie()
    {
        int previewRank = levelConfig.type == LevelType.Endless
            ? DifficultManager.CalculateEndlessZombieOriginRank(zombieSpawner.CurrentRound, levelConfig.originZombieRank)
            : levelConfig.originZombieRank;
        // 先获取所有可生成的僵尸
        List<ZombieData> previewList = levelConfig.zombieList;
        // 如果当前是生存模式
        if (levelConfig.type == LevelType.Endless)
        {
            previewList = previewList
                .Where(z => ZombieRules.GetMinAppearRound(z.type) <= zombieSpawner.CurrentRound)
                .ToList();
        }
        if (zombieSpawner != null && zombieSpawner.AllowedZombieTypes.Any())
        {
            // 获取当前轮次可生成的僵尸类型
            HashSet<ZombieType> allowed = new(zombieSpawner.AllowedZombieTypes);
            // 过滤到只剩可生成的僵尸
            previewList = previewList.Where(z => allowed.Contains(z.type)).ToList();
        }

        int zombieTypeCount = previewList.Count;
        float y = UnityEngine.Random.Range(-2.46f, 1.64f);
        List<BaseZombie> zombies = new();
        for (int i = 0; i < zombieTypeCount; i++)
        {
            if (previewList[i].type == ZombieType.Bobsled)
                continue;
            float x = UnityEngine.Random.Range(6.4f, 7.7f);
            GameObject waitingZombie = ObjectPool.Instance.GetFromPool(previewList[i].name);
            waitingZombie.transform.position = new Vector3(x, y);
            if (waitingZombie.TryGetComponent(out BaseZombie zombie))
            {
                zombie.WaitingStart = true;
                zombie.OriginRank = previewRank;
                zombies.Add(zombie);
            }
            y = UnityEngine.Random.Range(-2.46f, 1.64f);
        }

        zombies = zombies.OrderByDescending(z => z.mainPoint.position.y).ToList();
        for (int i = 0; i < zombies.Count; i++)
        {
            zombies[i].GetComponent<SortingGroup>().sortingOrder = i;
        }
    }

    private void SetupCameraAndCanvas()
    {
        Camera mainCamera = Camera.main;
        levelCanvas.worldCamera = mainCamera;
        levelCanvas.planeDistance = -mainCamera.transform.position.z;
        levelCanvas.sortingLayerName = "UI";
        if (timeDecelerationButton != null)
        {
            timeDecelerationButton.onClick.RemoveAllListeners();
            timeDecelerationButton.onClick.AddListener(PauseManager.Instance.ToggleTimeDeceleration);
        }
        PauseManager.Instance.timeDecelerationText = timeDecelerationButton.GetComponent<TMP_Text>();

        if (showHealthBarButton != null)
        {
            showHealthBarButton.onClick.RemoveAllListeners();
            showHealthBarButton.onClick.AddListener(ShowHealthBar);
        }
    }
    private IEnumerator FastStart()
    {
        yield return null;

        levelNameTween?.Kill();
        levelName.color = new Color(1, 1, 1, 0);

        EndlessData survivalData = GlobalManager.Instance.pendingSurvivalData;
        if (survivalData != null)
        {
            bool locked = !levelConfig.selectable
                && levelConfig.originSeedID != null && levelConfig.originSeedID.Length > 0;
            SeedManager.Instance.RestoreCardsByIds(survivalData.selectedCard, locked);
        }
        else
        {
            SeedManager.Instance.RestoreCards(GlobalManager.Instance.carriedSeeds);
        }

        seedBank.anchoredPosition = new Vector2(seedBank.anchoredPosition.x, -70);
        seedChooser.anchoredPosition = seedChooserHiddenPos;

        if (GameState.PlayerFaction == GameFaction.Zombie)
            zombieUI.SetActive(true);
        else
            plantUI.SetActive(true);

        seedBank.anchoredPosition = new Vector2(seedBank.anchoredPosition.x, -70);

        if (survivalData != null)
        {
            zombieSpawner.RestoreWave(survivalData.currentWave, survivalData.currentRound,
                survivalData.nextWaveRemain, survivalData.remainForcedEnterSelectedDuration);
            zombieSpawner.RestoreAllowedZombieTypes(survivalData.allowedZombieTypes);
        }

        startButton.BeginBattle();
        SunManager.Instance.Sun = GlobalManager.Instance.carriedSun;

        if (survivalData != null)
        {
            EndlessSaveSystem.Restore(survivalData, levelConfig);
            SeedManager.Instance.RestoreCardCooldowns(survivalData.selectedCard, survivalData.selectedCardCooldown);
            zombieSpawner.RefreshWaveProgress();
            zombieSpawner.RestoreFlagDisplay();
            GlobalManager.Instance.pendingSurvivalData = null;
        }

        GlobalManager.Instance.pendingSwitch = false;

        yield return new WaitForSeconds(0.1f);

        if (ScreenFader.Instance != null)
            ScreenFader.Instance.FadeFromBlack();
    }

    public void StartSeedSelection()
    {
        if (selectingCard)
            return;

        if (levelConfig.type == LevelType.Endless)
        {
            ObjectPool.Instance.TrimPools(12);
            Resources.UnloadUnusedAssets();
            System.GC.Collect();
        }

        selectingCard = true;
        CancelHeldSeed();

        zombieSpawner.LowerAllFlags();
        if (levelConfig.type == LevelType.Endless)
        {
            zombieSpawner.CurrentRound++;
            LastWaveSpawn = false;
            zombieSpawner.RollAllowedZombieTypes(zombieSpawner.CurrentRound);
            GameEvents.OnReselectCard?.Invoke();
        }
        SpawnPreviewZombie();

        // 播放选卡音乐
        if (levelConfig.selectMusic != BGMType.None)
            AudioManager.Instance.bgmPlayer.PlayMusic(levelConfig.selectMusic, true, true);
        IsStart = false;
        SeedManager.Instance.FrontCanvas();
        if (selectedSeedCoroutine != null)
            StopCoroutine(selectedSeedCoroutine);
        if (levelConfig.selectable)
        {
            // 开启选卡协程
            selectedSeedCoroutine = StartCoroutine(SelectedSeed());
        }
        else
        {
            selectedSeedCoroutine = StartCoroutine(UnSelectedSeed());
        }
    }
    #endregion

    private void Update()
    {
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            CompletedGameDirect(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (timeDecelerationButton != null && timeDecelerationButton.gameObject != null)
        {
            timeDecelerationButton.onClick.RemoveAllListeners();
        }
        if (showHealthBarButton != null && showHealthBarButton.gameObject != null)
        {
            showHealthBarButton.onClick.RemoveAllListeners();
        }
        GameEvents.OnSunManagerInitial -= NatureSunGenerate;
        InputManager.Instance.gameInput.GamePlay.ShowHealthBar.performed -= OnShowHealthBar;
        GameEvents.OnGameStart -= GameStart;
        GameEvents.OnGameStart -= ZombieSpawnerSummon;
        GameEvents.OnReturnToMenu -= SaveSurvival;

        CleanupZombieEvents();
        StopAllCoroutines();

        if (selectedSeedCoroutine != null)
            StopCoroutine(selectedSeedCoroutine);
    }

    /// <summary>
    /// 清理僵尸身上的事件（当打到最后一波时）
    /// </summary>
    private void CleanupZombieEvents()
    {
        if (lastWaveSpawn)
        {
            GameObject[] allZombies = GameObject.FindGameObjectsWithTag("Zombie");
            foreach (var zombie in allZombies)
            {
                if (zombie != null)
                {
                    if (zombie.TryGetComponent<BaseZombie>(out var baseZombie))
                    {
                        baseZombie.LastZombieDieEvent -= WhenZombieDieInLastWave;
                    }
                }
            }
        }
    }

    IEnumerator SelectedSeed()
    {
        // 不可视铲子槽
        plantUI.SetActive(false);
        zombieUI.SetActive(false);

        // 注意！！！这里一定要重置时间！！！
        Time.timeScale = PauseManager.Instance.GameSpeed;

        yield return new WaitForSeconds(0.75f);

        // 移动相机
        CameraEvents.OnSelectSeed?.Invoke();
        yield return new WaitForSeconds(2f);

        seedBank.DOAnchorPosY(-70, 0.4f).SetLink(gameObject);
        seedChooser.anchoredPosition = seedChooserHiddenPos;
        seedChooser.DOAnchorPosY(470, 0.3f).SetLink(gameObject);

        // 可选卡的关卡同样要处理锁卡槽（originSeedID）
        if (levelConfig.originSeedID != null && levelConfig.originSeedID.Length > 0)
            SeedManager.Instance.ChooseOriginSeed(levelConfig.originSeedID);
    }

    IEnumerator UnSelectedSeed()
    {
        // 不可视铲子槽
        plantUI.SetActive(false);
        zombieUI.SetActive(false);
        yield return null;
        if (levelConfig.originSeedID != null && levelConfig.originSeedID.Length > 0)
        {
            seedChooser.anchoredPosition = seedChooserHiddenPos;
            SeedManager.Instance.ChooseOriginSeed(levelConfig.originSeedID);
        }
        // 注意！！！这里一定要重置时间！！！
        Time.timeScale = PauseManager.Instance.GameSpeed;

        yield return new WaitForSeconds(0.75f);
        // 移动相机
        CameraEvents.OnSelectSeed?.Invoke();
        yield return new WaitForSeconds(2f);

        StartCoroutine(startButton.StartGameIEnumerator());
        if (levelConfig.selectable || (!levelConfig.selectable && levelConfig.originSeedID != null && levelConfig.originSeedID.Length != 0))
            seedBank.DOAnchorPosY(-70, 0.4f).SetLink(gameObject);
    }

    public void ZombieSpawnerSummon()
    {
        zombieSpawner.SummonZombie();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie") && !GameState.IsGameOver)
        {
            if (collision == null)
                return;
            if (!collision.TryGetComponent(out BaseCharacter character))
                return;
            if (character.IsDead)
                return;
            if (character.bewitched)
                return;

            if (!(GameState.PlayerFaction == GameFaction.Zombie && plantCommanderDie))
            {
                HouseHealth--;
                if (HouseHealth <= 0)
                {
                    if (GameState.PlayerFaction == GameFaction.Zombie)
                    {
                        PlantCommanderDie = true;
                        TextController.Instance.ShowText("植物方指挥官已死亡！", Color.red + Color.blue);
                    }
                    else
                    {
                        GameState.IsGameOver = true;
                        LostGame();
                    }
                }
            }
            BaseZombie zombie = (BaseZombie)character;

            if (LevelRecorder.Instance != null)
                LevelRecorder.Instance.RemoveZombie(zombie.Row, zombie);
            if (ZombieRules.limitExistZombie.ContainsKey(zombie.zombieType))
                GameState.RemoveLimitExistZombie(zombie.zombieType);
            if (GameState.PlayerFaction == GameFaction.Zombie && !plantCommanderDie)
            {
                Util.SpawnSunOrBrain(ObjectName.Brain, collision.transform.position, zombie.cost);
                Util.SpawnSunOrBrain(ObjectName.Sun, collision.transform.position, enterHousePayForPlant);
                LawnMover lawnMover = Util.SpawnCleaner(zombie.Row, levelConfig);
                lawnMover.Active();
                LevelRecorder.Instance.plantCommander.ResetAllCooldown();
                LevelRecorder.Instance.plantCommander.EnterHouseDefence();
                LevelRecorder.Instance.SetRowTopThreat(zombie.Row);
            }
            GameEvents.OnReturnToPool(collision.name, collision.gameObject);
        }
    }

    private void LostGame()
    {
        if (levelConfig.type == LevelType.Endless)
        {
            RecordSurvivalHighestFlags();

            int archiveID = GlobalManager.Instance.currentArchiveID;
            if (archiveID > 0)
                EndlessSaveSystem.Delete(levelConfig.levelID, archiveID);
        }
        gameOverBoard.SetActive(true);
        GameEvents.OnGameOver?.Invoke();
    }

    public void ReStart()
    {
        AudioListener.pause = false;
        GameEvents.OnGameUnPause();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// 当僵尸在最后一波后死亡
    /// </summary>
    /// <param name="obj"></param>
    public void WhenZombieDieInLastWave(GameObject obj)
    {
        // 如果场上没有僵尸且未生成奖杯
        if (zombieSpawner.zombieList.Count == 0 && !spawnTrophy)
        {
            if (GameState.PlayerFaction == GameFaction.Plant)
                CompletedGameDirect(obj);
            else
                LostGame();
        }
        obj.GetComponent<BaseZombie>().LastZombieDieEvent -= WhenZombieDieInLastWave;
    }

    public void WhenZombieDieInLastWaveInSurvival(GameObject obj)
    {
        // 如果场上没有僵尸
        if (zombieSpawner.zombieList.Count == 0 && zombieSpawner.Wave == zombieSpawner.TotalWave)
        {
            StartSeedSelection();
        }
        obj.GetComponent<BaseZombie>().LastZombieDieEvent -= WhenZombieDieInLastWaveInSurvival;
    }

    public void WhenPlantDieWithoutCommander(GameObject obj)
    {
        // 如果场上没有植物且未生成奖杯
        if (plantCommander.plantList.Count == 0 && !spawnTrophy)
        {
            if (GameState.PlayerFaction == GameFaction.Zombie)
                CompletedGameDirect(obj);
        }
        obj.GetComponent<BasePlant>().LastPlantDieEvent -= WhenPlantDieWithoutCommander;
    }

    public void CompletedGameDirect(GameObject obj)
    {
        if (levelConfig.endStopRain)
        {
            GlobalManager.Instance.StopRain();
        }
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.cheer);
        spawnTrophy = true;
        GameObject trophy = ObjectPool.Instance.GetFromPool("Trophy");
        trophy.transform.position = obj.transform.position;
        // 随机偏移
        float xOffset = UnityEngine.Random.Range(-0.75f, 0.75f);
        Vector3 targetPosition = trophy.transform.position + new Vector3(xOffset, 0);
        Vector3 cam = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        if (targetPosition.x > cam.x + 4.5f)
            targetPosition.x = cam.x + 4.5f;
        if (targetPosition.y < cam.y - 2.7f)
            targetPosition.y = cam.y - 2.7f;
        Util.ParabolicMotion(trophy.transform, trophy.transform.position, targetPosition);
        trophy.GetComponent<Trophy>().OnLevelCompletedEvent += LevelCompleted;
    }

    public void ReturnToMenu()
    {
        if (IsStart)
        {
            if (GameState.IsGameOver)
                return;
            GlobalManager.Instance.uiManager.Pause();
            GameEvents.OnGamePause?.Invoke();
        }
        else
        {
            StopCoroutine(selectedSeedCoroutine);
            GlobalManager.Instance.ui.GetOptionMenu().ReturnToMenuOrSave();
        }
    }

    private void LevelCompleted()
    {
        // 如果是冒险模式
        if (levelConfig.type == LevelType.Advantage)
        {
            // 设置通关信息
            GlobalManager.Instance.advantureCompleted[levelConfig.levelID - 1] = true;
            // 如果下一关未解锁
            if (levelConfig.levelID == GlobalManager.Instance.unlockAdvantageLevel)
            {
                GlobalManager.Instance.unlockAdvantageLevel++;
            }
            // 第三关结束获得手推车
            if (levelConfig.levelID == 3)
                GlobalManager.Instance.unLockWheelBarrow = true;
        }
        // 如果是迷你游戏
        else if (levelConfig.type == LevelType.MiniGame)
        {
            // 设置通关信息
            GlobalManager.Instance.miniGameCompleted[levelConfig.levelID - 1] = true;
        }
        // 如果是挑战模式
        else if (levelConfig.type == LevelType.Challenge)
        {
            // 设置通关信息
            GlobalManager.Instance.challengeCompleted[levelConfig.levelID - 1] = true;
        }
        // 如果是战役模式
        else if (levelConfig.type == LevelType.Campaign)
        {
            // 设置通关信息
            GlobalManager.Instance.campaignCompleted[levelConfig.levelID - 1] = true;
        }

        if (levelConfig.unLockPlantsID.Length > 0)
        {
            // 设置植物解锁信息
            for (int i = 0; i < levelConfig.unLockPlantsID.Length; i++)
            {
                GlobalManager.Instance.unlockPlant[levelConfig.unLockPlantsID[i]] = true;
                GlobalManager.Instance.almanac.UpdatePlantView();
            }
        }
        if (levelConfig.encounteredZombiesId.Length > 0)
        {
            // 设置僵尸解锁信息
            for (int i = 0; i < levelConfig.encounteredZombiesId.Length; i++)
            {
                GlobalManager.Instance.encounteredZombie[levelConfig.encounteredZombiesId[i]] = true;
                GlobalManager.Instance.almanac.UpdateZombieView();
            }
        }
        SaveSystem.Instance.SaveProgressImmediately();
    }

    public void GenerateCrate() => StartCoroutine(GenerateCrateIEnumerator());

    private IEnumerator GenerateCrateIEnumerator()
    {
        // 添加最大重试次数限制
        int MAX_RETRY_COUNT = 100;

        while (true)
        {
            // 如果没有合法位置，等待后跳过本次生成
            if (!GridManager.Instance.ExistLegalGridToPlaceCrate())
            {
                yield return new WaitForSeconds(levelConfig.spawnCrateDuration);
                continue;
            }

            int randomMap = 0;
            int row;
            int retryCount = 0;
            Vector3Int cellPosition = new(0, 0);

            // 添加重试次数限制
            do
            {
                // 如果重试次数过多，直接跳出循环
                if (retryCount >= MAX_RETRY_COUNT)
                {
                    Debug.LogWarning("无法找到合法位置生成箱子，跳过本次生成");
                    break;
                }

                randomMap = Random.Range(0, levelConfig.gridConfig.grids.Count);
                float randomX = Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.x,
                    levelConfig.gridConfig.grids[randomMap].bottomRightCorner.x);
                float randomY = Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.y,
                    levelConfig.gridConfig.grids[randomMap].bottomRightCorner.y);
                cellPosition = GridManager.grid.WorldToCell(new(randomX, randomY));
                retryCount++;
            } while (!GridManager.Instance.CheckCratePlaceable(cellPosition));

            // 如果找到了合法位置才生成
            if (retryCount < MAX_RETRY_COUNT)
            {
                if (levelConfig.mapConfig.maps[randomMap].onRoof)
                {
                    if (cellPosition.x > 4)
                        GridManager.Instance.RoofRightGrid(randomMap);
                    else
                        GridManager.Instance.RoofLeftGrid(randomMap);
                }
                row = cellPosition.y;
                GameObject crate = ObjectPool.Instance.GetFromPool("Crate");
                crate.GetComponent<Crate>().CellPosition = cellPosition;
                crate.GetComponent<Crate>().row = row;
                crate.transform.position = GridManager.GetCellCenterWorld(cellPosition);
                GridManager.Instance.AddCrate(cellPosition);
            }

            yield return new WaitForSeconds(levelConfig.spawnCrateDuration);
        }
    }

    private void NatureSunGenerate()
    {
        // 只有白天才自然生成阳光
        SunManager.Instance.NaturalSun = levelConfig.mapConfig.spawnSun;
    }

    public void GameStart()
    {
        inStartAnimating = false;
        // 初始箱子
        OriginCrate(levelConfig.originCrates);
        // 种植初始植物
        ReforcementPlant(levelConfig.originPlants);

        if (GameState.PlayerFaction == GameFaction.Zombie)
            zombieUI.SetActive(true);
        else
        {
            plantUI.SetActive(true);

            Transform wheelBarrowBank = plantUI.transform.Find("WheelBarrowBank");
            Transform wateringCanBank = plantUI.transform.Find("WateringCanBank");

            switch (GlobalManager.Instance.currentLevelPackage.propType)
            {
                case PropType.WheelBarrow:
                default:
                    if (wateringCanBank != null)
                        wateringCanBank.gameObject.SetActive(false);
                    if (wheelBarrowBank != null)
                    {
                        // 判断是否有手推车
                        if (GlobalManager.Instance.unLockWheelBarrow && levelConfig.wheelBarrowUseable)
                        {
                            wheelBarrowBank.gameObject.SetActive(true);
                            WheelBarrow wheelBarrow = FindAnyObjectByType<WheelBarrow>();
                            if (wheelBarrow != null)
                                wheelBarrow.LevelConfig = levelConfig;
                        }
                        else
                            wheelBarrowBank.gameObject.SetActive(false);
                    }
                    break;
                case PropType.WateringCan:
                    if (wheelBarrowBank != null)
                        wheelBarrowBank.gameObject.SetActive(false);
                    if (wateringCanBank != null)
                        wateringCanBank.gameObject.SetActive(true);
                    break;
            }
        }

        // 判断是否生成箱子（强制生成或允许生成）
        if (levelConfig.forceGeneraterCrate || (levelConfig.spawnCrate && GlobalManager.Instance.naturalGenerateCrate))
            GenerateCrate();
        if (levelConfig.disposableSeeds.Count > 0)
        {
            // 生成一次性卡片
            StartCoroutine(GenerateDisposableSeed());
        }
        if (levelConfig.conveyorBeltPlants.Count > 0)
        {
            // 生成传送带卡片
            StartCoroutine(EnableConveyorBelt());
        }
    }

    private void OriginCrate(List<LevelConfig.OriginCrate> crates)
    {
        if (crates.Count > 0)
        {
            foreach (var crate in crates)
            {
                Vector3Int checkPoint = crate.position;
                int row = checkPoint.y;
                int mapIndex = Util.GetRowInMapIndex(row, levelConfig.gridConfig);
                if (levelConfig.mapConfig.maps[mapIndex].onRoof)
                {
                    if (checkPoint.x > 4)
                        GridManager.Instance.RoofRightGrid(mapIndex);
                    else
                        GridManager.Instance.RoofLeftGrid(mapIndex);
                }
                GameObject newCrate = ObjectPool.Instance.GetFromPool(crate.crate.name);
                Crate crateScript = newCrate.GetComponent<Crate>();
                crateScript.CellPosition = checkPoint;
                crateScript.row = row;
                newCrate.transform.position = GridManager.GetCellCenterWorld(checkPoint);
                GridManager.Instance.AddCrate(checkPoint);
            }
        }
    }

    public void ReforcementPlant(List<LevelConfig.OriginPlant> plants)
    {
        StartCoroutine(ReforcementPlantIEnumerator(plants));
    }

    IEnumerator ReforcementPlantIEnumerator(List<LevelConfig.OriginPlant> plants)
    {
        if (plants.Count > 0)
        {
            foreach (var plantData in plants)
            {
                Vector3Int checkPoint = plantData.position;
                // 不要切 CurrentMap —— 切了相机会跟着跳。
                // DirectPlacement 内部用的 GridManager.GetCellCenterWorld 会按格子自行判断地图。
                BasePlant basePlant = plantData.plant.GetComponent<BasePlant>();
                if (!GridManager.Instance.PlantPlaceable(basePlant, checkPoint, false))
                {
                    InitialDisposableSeed(plantData.seed, plantData.originVeterancy, false);
                    continue;
                }
                GameObject plant = ObjectPool.Instance.GetFromPool(plantData.plant.name);
                Util.DirectPlacement(plant, levelConfig, checkPoint, plantData.originVeterancy);
            }
        }
        yield return null;
    }

    public GameObject InitialDisposableSeed(SeedData seedData, int rank, bool isRainSeed)
    {
        GameObject seed = Instantiate(defaultDisposableSeed, levelCanvas.transform);
        seed.transform.Find("Background").GetComponent<Image>().sprite = seedData.background;
        seed.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        seed.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
        DisposableSeed disposableSeed = seed.GetComponent<DisposableSeed>();
        disposableSeed.rainSeed = isRainSeed;
        disposableSeed.unit = seedData.prefab;
        disposableSeed.originRank = rank;
        disposableSeed.SeedChooseName = seedData.prefab.name.Replace("(Clone)", "");
        disposableSeed.LevelConfig = levelConfig;
        return seed;
    }

    public IEnumerator GenerateDisposableSeed()
    {
        if (levelConfig.disposableSeeds.Count == 0)
            yield break;
        while (true)
        {
            float random = UnityEngine.Random.Range(0.0f, 100.0f);
            int randomRank;
            if (random < 60f)
                randomRank = 1;
            else if (random < 90f)
                randomRank = 2;
            else
                randomRank = 3;
            InitialDisposableSeed(GetWeightedSeedData(), randomRank, true);
            yield return new WaitForSeconds(levelConfig.disposableSeedSpawnDuration);
        }
    }

    public GameObject InitialParachSeed(SeedData seedData, int rank)
    {
        GameObject seed = Instantiate(defaultParachSeed, seedRoot.transform);
        seed.transform.Find("Background").GetComponent<Image>().sprite = seedData.background;
        seed.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        seed.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
        ParachSeed disposableSeed = seed.GetComponent<ParachSeed>();
        disposableSeed.unit = seedData.prefab;
        disposableSeed.originRank = rank;
        disposableSeed.SeedChooseName = seedData.prefab.name.Replace("(Clone)", "");
        disposableSeed.LevelConfig = levelConfig;
        return seed;
    }

    private SeedData GetWeightedSeedData()
    {
        List<DisposableSeedWithWeight> seeds = levelConfig.disposableSeeds;
        // 获取当前可选取植物的权重
        List<int> weights = seeds.Select(z => z.weight).ToList();
        // 获取权重合
        int sumWeight = weights.Sum();
        // 随机抽取一个数然后根据这个数落在哪个权重区来选取植物
        int random = UnityEngine.Random.Range(0, sumWeight);
        // 当前权重区
        int current = 0;
        for (int i = 0; i < seeds.Count; i++)
        {
            current += weights[i];
            if (random < current)
            {
                return seeds[i].seed;
            }
        }
        // 保底（一般不会执行到这）
        return seeds.Last().seed;
    }

    private IEnumerator EnableConveyorBelt()
    {
        conveyorBelt.DOAnchorPosY(-70, 0.4f).SetLink(gameObject);
        yield return new WaitForSeconds(0.5f);
        conveyorBelt.GetComponent<ConveyorBelt>().enabled = true;
        conveyorBelt.GetComponent<ConveyorBelt>().LevelConfig = levelConfig;
    }

    /// <summary>
    /// 为最后一波僵尸注册事件
    /// </summary>
    /// <param name="zombie"></param>
    public void SubscribeForLastWaveZombie(GameObject zombie)
    {
        if (!LastWaveSpawn)
            return;

        if (zombie == null || !zombie.activeInHierarchy)
            return;

        if (zombie.TryGetComponent(out BaseZombie zombieConfig))
        {
            if (levelConfig.type == LevelType.Endless)
                zombieConfig.LastZombieDieEvent += WhenZombieDieInLastWaveInSurvival;
            else
                zombieConfig.LastZombieDieEvent += WhenZombieDieInLastWave;
        }
    }

    /// <summary>
    /// 为无主的植物注册事件
    /// </summary>
    /// <param name="zombie"></param>
    public void SubscribeForFinalPlant(GameObject plant)
    {
        if (!plantCommanderDie)
            return;

        if (plant == null || !plant.activeInHierarchy)
            return;

        if (plant.TryGetComponent(out BasePlant plantConfig))
        {
            plantConfig.LastPlantDieEvent += WhenPlantDieWithoutCommander;
        }
    }

    private void ShowHealthBar()
    {
        GlobalManager.Instance.showHealthBar = !GlobalManager.Instance.showHealthBar;
    }

    private void OnShowHealthBar(InputAction.CallbackContext ctx)
    {
        ShowHealthBar();
    }

    private void SaveSurvival()
    {
        if (levelConfig == null || levelConfig.type != LevelType.Endless)
            return;
        if (!IsStart)
            return;
        if (GameState.IsGameOver)
            return;

        int archiveID = GlobalManager.Instance.currentArchiveID;
        if (archiveID <= 0)
            return;

        RecordSurvivalHighestFlags();

        EndlessData data = EndlessSaveSystem.Capture();

        // 自动存档时保留原存档名
        EndlessData old = EndlessSaveSystem.Load(levelConfig.levelID, archiveID);
        data.archiveName = old != null ? old.archiveName : string.Empty;

        EndlessSaveSystem.Save(levelConfig.levelID, archiveID, data);
    }

    /// <summary>
    /// 取消当前捏在手里的种子
    /// </summary>
    private void CancelHeldSeed()
    {
        // 卡槽里的卡：植物/僵尸/建筑卡有提示体，技能卡没有，直接收掉
        foreach (Seed seed in SeedManager.Instance.selectedSeedList)
        {
            if (seed == null)
                continue;

            if (seed.currentPlantTip != null)
                seed.currentPlantTip.Cancel();

            if (seed.isSpawning)
                seed.FinishSelected();
        }

        // 已经生成了技能本体的
        foreach (BaseSkill skill in FindObjectsOfType<BaseSkill>())
        {
            if (skill != null && skill.gameObject.activeInHierarchy)
                skill.Cancel(default);
        }

        // 铲子/手推车/水壶
        foreach (Prop prop in FindObjectsOfType<Prop>(true))
        {
            if (prop != null)
                prop.CancelEvent();
        }

        selectedSeed = false;
        selectedProp = false;
        InputManager.Instance.DisableAll();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveSurvival();
    }

    private void OnApplicationQuit()
    {
        SaveSurvival();
    }

    /// <summary>
    /// 把当前通关旗数写入该无尽关卡的最高纪录
    /// </summary>
    private void RecordSurvivalHighestFlags()
    {
        if (levelConfig == null || levelConfig.type != LevelType.Endless || zombieSpawner == null)
            return;

        int index = levelConfig.levelID - 1;
        if (index < 0 || index >= GlobalManager.Instance.survivalHighestFlags.Length)
            return;

        int completed = zombieSpawner.CurrentFlagWave - 1;
        if (completed <= GlobalManager.Instance.survivalHighestFlags[index])
            return;

        GlobalManager.Instance.survivalHighestFlags[index] = completed;
        SaveSystem.Instance.SaveProgressImmediately();
    }
}
