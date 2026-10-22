using DG.Tweening;
using System;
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

        InputManager.Instance.gameInput.GamePlay.GameCanvas.performed += OnGameCanvasChanged;
        InputManager.Instance.gameInput.GamePlay.ShowHealthBar.performed += OnShowHealthBar;
        GameEvents.OnGameStart += GameStart;
        GameEvents.OnGameStart += ZombieSpawner;
    }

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

    public Grid grid;

    private bool isStart;
    public bool IsStart
    {
        get => isStart;
        set => isStart = value;
    }

    public bool inStartAnimating;

    /// <summary>
    /// 选卡时音乐
    /// </summary>
    [SerializeField] private AudioClip selectMusic;
    /// <summary>
    /// 游戏结束界面
    /// </summary>
    [SerializeField] private GameObject gameOverBoard;

    /// <summary>
    /// 初始植物列表
    /// </summary>
    [SerializeField] private GameObject[] originPlantList;

    /// <summary>
    /// 僵尸生成器
    /// </summary>
    public ZombieSpawner zombieSpawner;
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
            // 获取场上所有僵尸
            GameObject[] allZombies = GameObject.FindGameObjectsWithTag("Zombie");
            // 为每个僵尸注册事件
            foreach (var zombie in allZombies)
            {
                SubscribeForLastWaveZombie(zombie);
            }
        }
    }

    [SerializeField] private Light2D ambientLighting;

    /// <summary>
    /// 开始按钮
    /// </summary>
    [SerializeField] private StartButton startButton;
    /// <summary>
    /// 时缓按钮
    /// </summary>
    [SerializeField] private Button timeDecelerationButton;

    private OptionMenu optionMenu;
    private Coroutine selectedSeedCoroutine;

    public bool gameover;

    public bool selectedSeed;
    public bool selectedProp;

    /// <summary>
    /// 副官
    /// </summary>
    public AdjutantType adjutant;
    private Color adjutantColor;
    /// <summary>
    /// 玩家阵营
    /// </summary>
    public PlayerFaction playerFaction;
    [SerializeField] private GameObject minimap;
    private bool unlockRadar;
    public bool UnlockRadar
    {
        get => unlockRadar;
        set
        {
            unlockRadar = value;
            minimap.SetActive(unlockRadar);
        }
    }

    [SerializeField] private Transform map;
    public Dictionary<int, GameObject> rows = new();

    public GameObject seedRoot;
    [SerializeField] private GameObject defaultDisposableSeed;
    [SerializeField] private GameObject defaultParachSeed;
    [SerializeField] private SeedData rainSeed;

    [SerializeField] private Canvas gameCanvas;
    [SerializeField] private Canvas levelCanvas;

    [SerializeField] private GameObject normalUI;
    [SerializeField] private GameObject nextMapButton;

    private int currentWave;
    /// <summary>
    /// 用于触发增援植物
    /// </summary>
    public int CurrentWave
    {
        get => currentWave;
        set
        {
            currentWave = value;

            if (levelConfig.reinforcementPlants.Count == 0 || reforcementCount >= levelConfig.reinforcementPlants.Count)
                return;

            if (currentWave == levelConfig.reinforcementPlants[reforcementCount].wave)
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
    }
    private int reforcementCount = 0;

    public bool eliteReverseTeamEffect;

    private readonly HashSet<Type> onlyOneUnit = new();
    public void AddOnlyOneUnit(Type unit)
    {
        if (unit == null)
            return;
        onlyOneUnit.Add(unit);
    }
    public void RemoveOnlyOneUnit(Type unit)
    {
        if (unit == null)
            return;
        if (ExistOnlyOneUnit(unit))
            onlyOneUnit.Remove(unit);
    }
    public bool ExistOnlyOneUnit(Type unit)
    {
        if (unit == null)
            return false;
        return onlyOneUnit.Contains(unit);
    }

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

    public List<PlantSpawnerData> difficultPlantSpawnerDatas;

    [SerializeField] private GameObject poolShadow;

    [SerializeField] private LevelInfo levelInfo;

    private void OnEnable()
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

        // 重置标志变量
        gameover = false;
        spawnTrophy = false;
        lastWaveSpawn = false;
        selectedSeed = false;
        isStart = false;

        // 获取选项卡
        optionMenu = GlobalManager.Instance.ui.GetOptionMenu();

        // 注册事件
        GameEvents.OnSunManagerInitial += NatureSunSpawn;

        // 将全局变量中的游戏中设为 false
        GlobalManager.Instance.InTheGame = false;

        LevelPackage levelPackage = GlobalManager.Instance.currentLevelPackage;

        // 从全局管理中获取当前关卡配置
        levelConfig = levelPackage.levelConfig;
        AdjutantType adjutantType = levelPackage.Adjutant;
        adjutant = adjutantType;
        AudioManager.Instance.adjutant.adjutantIndex = adjutantType;
        adjutantColor = levelPackage.adjutantColor;

        bool hasTask = levelConfig.taskBrief != null;
        levelInfo.gameObject.SetActive(hasTask);
        if (hasTask)
            levelInfo.InitializedContent(levelConfig.taskBrief);

        SeedManager.Instance.config = levelConfig;
        SeedManager.Instance.Initialized(levelPackage.factionConfig);

        playerFaction = levelPackage.factionConfig.playerFaction;

        LevelRecorder recorder = gameObject.AddComponent<LevelRecorder>();
        recorder.Initialized(levelConfig);
        recorder.grid = grid;
        recorder.CurrentMap = 0;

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
            newMap.AddComponent<SpriteRenderer>().sprite = map.mapSprite;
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

        bool hasMultipleMap = levelConfig.mapConfig.maps.Count > 1;
        nextMapButton.SetActive(hasMultipleMap);
        HouseHealth = levelConfig.houseHealth;
        bool extraHouseHealth = houseHealth > 1;
        houseHealthText.gameObject.SetActive(extraHouseHealth);

        GridManager.Instance.Config = levelConfig;
        ambientLighting.color = levelConfig.lightColor;
        zombieSpawner.LevelConfig = levelConfig;
        SunManager.Instance.Config = levelConfig;
        startButton.levelConfig = levelConfig;
        FindAnyObjectByType<CameraMovement>().Initialized(levelConfig.gridConfig);

        reforcementCount = 0;

        levelName.text = levelConfig.levelName;
        levelName.color = Color.white;
        levelNameTween?.Kill();
        levelNameTween = levelName.DOColor(new Color(1, 1, 1, 0), 0.5f).SetDelay(1f).SetLink(gameObject);

        // 生成僵尸预览
        int zombieTypeCount = levelConfig.zombieList.Count;
        float y = UnityEngine.Random.Range(-2.46f, 1.64f);
        int sortLayer = zombieTypeCount;
        List<BaseZombie> zombies = new();
        for (int i = 0; i < zombieTypeCount; i++)
        {
            if (levelConfig.zombieList[i].type == ZombieType.Bobsled)
                continue;
            float x = UnityEngine.Random.Range(6.4f, 7.7f);
            GameObject waitingZombie = ObjectPool.Instance.GetFromPool(levelConfig.zombieList[i].name);
            if (waitingZombie.TryGetComponent(out BaseZombie zombie))
                zombie.WaitingStart = true;
            waitingZombie.transform.position = new Vector3(x, y);
            if (waitingZombie.TryGetComponent(out SortingGroup sg))
                zombies.Add(zombie);
            sortLayer--;
            y = UnityEngine.Random.Range(-2.46f, 1.64f);
        }
        zombies = zombies.OrderByDescending(z => z.mainPoint.position.y).ToList();
        for (int i = 0; i < zombies.Count; i++)
        {
            zombies[i].GetComponent<SortingGroup>().sortingOrder = i;
        }

        // 生成墓碑
        TombstoneManager.Instance.SpawnTombstone();

        AudioManager.Instance.adjutant.PlaySound(AdjutantSound.EstablishingBattleFieldControl);

        // 播放选卡音乐
        AudioManager.Instance.bgmPlayer.PlayMusic(selectMusic);
        if (selectedSeedCoroutine != null)
            StopCoroutine(selectedSeedCoroutine);

        TextController.Instance.ShowText($"当前难度：{DifficultManager.DifficultName}", DifficultManager.Color);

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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        AudioManager.Instance.sfxPool.PlaySFX("ucheer");
        spawnTrophy = true;
        GameObject trophy = ObjectPool.Instance.GetFromPool("Trophy");
        trophy.transform.position = new Vector3(0, 0);
        // 随机偏移
        float xOffset = UnityEngine.Random.Range(-0.75f, 0.75f);
        Vector3 targetPosition = trophy.transform.position + new Vector3(xOffset, 0);
        Util.ParabolicMotion(trophy.transform, trophy.transform.position, targetPosition);
        trophy.GetComponent<Trophy>().OnLevelCompletedEvent += LevelCompleted;
    }

    private void OnDestroy()
    {
        if (timeDecelerationButton != null && timeDecelerationButton.gameObject != null)
        {
            timeDecelerationButton.onClick.RemoveAllListeners();
        }
        GameEvents.OnSunManagerInitial -= NatureSunSpawn;
        InputManager.Instance.gameInput.GamePlay.GameCanvas.performed -= OnGameCanvasChanged;
        InputManager.Instance.gameInput.GamePlay.ShowHealthBar.performed -= OnShowHealthBar;
        GameEvents.OnGameStart -= GameStart;
        GameEvents.OnGameStart -= ZombieSpawner;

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
        normalUI.SetActive(false);

        // 注意！！！这里一定要重置时间！！！
        Time.timeScale = PauseManager.Instance.GameSpeed;

        yield return new WaitForSeconds(0.75f);

        // 移动相机
        CameraEvents.OnSelectSeed?.Invoke();
        yield return new WaitForSeconds(2f);

        seedBank.DOAnchorPosY(-70, 0.4f).SetLink(gameObject);
        seedChooser.DOAnchorPosY(-70, 0.3f).SetLink(gameObject);
    }

    IEnumerator UnSelectedSeed()
    {
        // 不可视铲子槽
        normalUI.SetActive(false);
        yield return null;
        if (levelConfig.originSeedID != null && levelConfig.originSeedID.Length > 0)
        {
            seedChooser.transform.position = new(transform.position.x, -9999);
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

    public void ZombieSpawner()
    {
        zombieSpawner.SummonZombie();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie") && !gameover)
        {
            if (collision == null)
                return;
            if (!collision.TryGetComponent(out BaseCharacter character))
                return;
            if (character.IsDead)
                return;
            if (character.bewitched)
                return;

            HouseHealth--;
            if (HouseHealth <= 0)
            {
                gameover = true;
                if (playerFaction == PlayerFaction.Plant)
                {
                    LostGame();
                }
                else
                {
                    WinGame();
                }
            }
            else
            {
                BaseZombie zombie = (BaseZombie)character;

                if (LevelRecorder.Instance != null)
                    LevelRecorder.Instance.RemoveZombie(zombie.Row, zombie);
                if (zombie.onlyOne)
                    RemoveOnlyOneUnit(zombie.GetType());
                if (playerFaction == PlayerFaction.Zombie)
                {
                    Util.SpawnSunOrBrain(ObjectName.Brain, collision.transform.position, zombie.cost);
                    Util.SpawnSunOrBrain(ObjectName.Sun, collision.transform.position, enterHousePayForPlant);
                    LawnMover lawnMover = Util.SpawnCleaner(zombie.Row, levelConfig);
                    lawnMover.Active();
                    LevelRecorder.Instance.plantSpawner.ResetAllCooldown();
                    LevelRecorder.Instance.plantSpawner.EnterHouseDefence();
                    LevelRecorder.Instance.SetRowTopThreat(zombie.Row);
                }
                GameEvents.OnReturnToPool(collision.name, collision.gameObject);
            }
        }
    }

    private void LostGame()
    {
        gameOverBoard.SetActive(true);
        GameEvents.OnGameOver?.Invoke();
    }

    public void ReStart()
    {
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
            if (playerFaction == PlayerFaction.Plant)
                CompletedGameDirect(obj);
            else
                LostGame();
        }
        obj.GetComponent<BaseZombie>().LastZombieDieEvent -= WhenZombieDieInLastWave;
    }

    public void CompletedGameDirect(GameObject obj)
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.cheer);
        spawnTrophy = true;
        GameObject trophy = ObjectPool.Instance.GetFromPool("Trophy");
        trophy.transform.position = obj.transform.position;
        // 随机偏移
        float xOffset = UnityEngine.Random.Range(-0.75f, 0.75f);
        Vector3 targetPosition = trophy.transform.position + new Vector3(xOffset, 0);
        if (targetPosition.x > 4.5f)
            targetPosition.x = 4.5f;
        if (targetPosition.y < -2.7f)
            targetPosition.y = -2.7f;
        Util.ParabolicMotion(trophy.transform, trophy.transform.position, targetPosition);
        trophy.GetComponent<Trophy>().OnLevelCompletedEvent += LevelCompleted;
    }

    public void ReturnToMenu()
    {
        if (IsStart)
        {
            if (gameover)
                return;
            GlobalManager.Instance.uiManager.Pause();
            GameEvents.OnGamePause?.Invoke();
        }
        else
        {
            StopCoroutine(selectedSeedCoroutine);
            optionMenu.ReturnToMenu();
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

    public void SpawnCrate() => StartCoroutine(SpawnCrateIEnumerator());

    private IEnumerator SpawnCrateIEnumerator()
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

                randomMap = UnityEngine.Random.Range(0, levelConfig.gridConfig.grids.Count);
                float randomX = UnityEngine.Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.x,
                    levelConfig.gridConfig.grids[randomMap].bottomRightCorner.x);
                float randomY = UnityEngine.Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.y,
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
                crate.transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);
                GridManager.Instance.AddCrate(cellPosition);
            }

            yield return new WaitForSeconds(levelConfig.spawnCrateDuration);
        }
    }

    private void NatureSunSpawn()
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

        if (!levelConfig.zombieFaction)
        {
            normalUI.SetActive(true);
            Transform wheelBarrowBank = normalUI.transform.Find("WheelBarrowBank");
            Transform wateringCanBank = normalUI.transform.Find("WateringCanBank");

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

        // 判断是否生成箱子
        if (levelConfig.spawnCrate)
            SpawnCrate();
        if (levelConfig.disposableSeeds.Count > 0)
        {
            // 生成一次性卡片
            StartCoroutine(SpawnDisposableSeed());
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
                newCrate.transform.position = GridManager.grid.GetCellCenterWorld(checkPoint);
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
                BasePlant basePlant = plantData.plant.GetComponent<BasePlant>();
                if (!GridManager.Instance.PlantPlaceable(basePlant, checkPoint, false))
                {
                    InitialDisposableSeed(plantData.seed, plantData.originVeterancy + 1, false);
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
        GameObject seed = Instantiate(defaultDisposableSeed, seedRoot.transform);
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

    public IEnumerator SpawnDisposableSeed()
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
            zombieConfig.LastZombieDieEvent += WhenZombieDieInLastWave;
        }
    }

    private void OnGameCanvasChanged(InputAction.CallbackContext ctx)
    {
        gameCanvas.sortingLayerName = gameCanvas.sortingLayerName == "Character" ? "UI" : "Character";
    }

    private void OnShowHealthBar(InputAction.CallbackContext ctx)
    {
        GlobalManager.Instance.showHealthBar = !GlobalManager.Instance.showHealthBar;
    }
}
