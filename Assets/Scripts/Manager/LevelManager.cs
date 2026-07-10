using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        zombieSpawner.level = this;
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
    /// <summary>
    /// 铲子槽
    /// </summary>
    public GameObject shovelBank;
    /// <summary>
    /// 手推车槽
    /// </summary>
    public GameObject wheelBarrowBank;

    public Grid grid;

    private bool isStart;
    public bool IsStart
    {
        get => isStart;
        set => isStart = value;
    }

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
    [SerializeField] private GameObject timeDecelerationButton;

    private OptionMenu optionMenu;
    private Coroutine selectedSeedCoroutine;

    public bool gameover;

    [SerializeField] private Sprite[] mapSprites;
    [SerializeField] private SpriteRenderer map;
    [SerializeField] private GameObject pool;
    [SerializeField] private Sprite[] poolSprites;
    [SerializeField] private SpriteRenderer poolMap;
    /// <summary>
    /// 环境索引（0为白天，1为黑夜）
    /// </summary>
    public int environmentIndex;

    public bool selectedSeed;
    public bool selectedProp;

    /// <summary>
    /// 副官索引（1.盟军   2.苏军）
    /// </summary>
    public int adjutantIndex;
    private Color adjutantColor;
    /// <summary>
    /// 玩家阵营
    /// </summary>
    public string playerFaction;

    private Vector2 xRange;
    private Vector2 yRange;
    public int totalRow;
    public float rowOffset;

    public GameObject seedRoot;
    [SerializeField] private GameObject defaultDisposableSeed;
    [SerializeField] private GameObject defaultParachSeed;
    [SerializeField] private SeedData rainSeed;

    /// <summary>
    /// 每一行的冰道
    /// </summary>
    public GameObject[] iceLineRenderers;
    public LineRenderer GetIceLine(int row)
    {
        GameObject obj = iceLineRenderers[row];
        if (obj == null)
            return null;
        else
            return obj.GetComponent<LineRenderer>();
    }

    [SerializeField] private Canvas gameCanvas;
    [SerializeField] private Canvas levelCanvas;

    private int currentWave;
    public int CurrentWave
    {
        get => currentWave;
        set
        {
            currentWave = value;

            if (levelConfig.reinforcementPlants.Count == 0 || reforcementCount >= levelConfig.reinforcementPlants.Count)
                return;

            if (currentWave == 1)
                AudioManager.Instance.adjutant.PlaySound("infantrydetected");

            if (currentWave == levelConfig.reinforcementPlants[reforcementCount].wave)
            {
                ReforcementPlant(levelConfig.reinforcementPlants[reforcementCount].plants);
                if (levelConfig.reinforcementPlants[reforcementCount].adjutantText.Length > 0)
                {
                    AudioManager.Instance.adjutant.PlaySound("reinforcement");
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

    private void OnEnable()
    {
        levelCanvas.worldCamera = Camera.main;
        levelCanvas.sortingLayerName = "UI";
        EventTrigger trigger = timeDecelerationButton.GetComponent<EventTrigger>();
        EventTrigger.Entry entry = new()
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((data) =>
        {
            PauseManager.Instance.ToggleTimeDeceleration();
        });
        trigger.triggers.Add(entry);
        PauseManager.Instance.timeDecelerationText = timeDecelerationButton.GetComponent<TMP_Text>();

        // 重置标志变量
        gameover = false;
        spawnTrophy = false;
        lastWaveSpawn = false;
        selectedSeed = false;
        isStart = false;

        // 随机副官
        adjutantIndex = UnityEngine.Random.Range(1, 3);
        AudioManager.Instance.adjutant.adjutantIndex = adjutantIndex;
        if (adjutantIndex == 1)
            adjutantColor = Color.blue;
        else if (adjutantIndex == 2)
            adjutantColor = Color.red;
        playerFaction = "Plant";

        // 获取选项卡
        optionMenu = GlobalManager.Instance.ui.GetOptionMenu();

        // 注册事件
        GameEvents.OnSunManagerInitial += NatureSunSpawn;

        // 将全局变量中的游戏中设为 false
        GlobalManager.Instance.InTheGame = false;

        // 从全局管理中获取当前关卡配置
        levelConfig = GlobalManager.Instance.currentLevel;
        map.sprite = mapSprites[(int)levelConfig.mapType];

        switch (levelConfig.mapType)
        {
            case MapType.FrontyardDay:
            case MapType.FrontyardNight:
                grid.transform.localPosition = new Vector2(0.35f, 0.24f);
                grid.transform.rotation = Quaternion.identity;
                grid.cellLayout = GridLayout.CellLayout.Rectangle;
                grid.cellSize = new Vector2(0.8f, 1);
                grid.cellGap = new Vector2(0, 0);
                xRange = new Vector2(-6, 2);
                yRange = new Vector2(-3, 1);
                iceLineRenderers = new GameObject[5];
                totalRow = 5;
                rowOffset = 1f;
                break;
            case MapType.BackyardDay:
            case MapType.BackyardNight:
                grid.transform.localPosition = new Vector2(0.35f, -0.5f);
                grid.transform.rotation = Quaternion.identity;
                grid.cellLayout = GridLayout.CellLayout.Rectangle;
                grid.cellSize = new Vector2(0.8f, 1);
                grid.cellGap = new Vector2(0, -0.15f);
                xRange = new Vector2(-6, 2);
                yRange = new Vector2(-3, 2);
                iceLineRenderers = new GameObject[6];
                totalRow = 6;
                poolMap.sprite = poolSprites[(int)levelConfig.mapType - 2];
                rowOffset = 0.85f;
                break;
            case MapType.RoofDay:
            case MapType.RoofNight:
                grid.transform.localPosition = new Vector2(0.42f, 0.37f);
                grid.transform.rotation = Quaternion.identity;
                grid.cellLayout = GridLayout.CellLayout.Rectangle;
                grid.cellSize = new Vector2(0.8f, 0.84f);
                grid.cellGap = new Vector2(0, 0);
                xRange = new Vector2(-6, 2);
                yRange = new Vector2(-3, 1);
                iceLineRenderers = new GameObject[5];
                totalRow = 5;
                rowOffset = 0.85f;
                break;
        }

        GridManager.Instance.Config = levelConfig;
        ambientLighting.color = levelConfig.lightColor;
        zombieSpawner.LevelConfig = levelConfig;
        SunManager.Instance.Config = levelConfig;
        SeedManager.Instance.config = levelConfig;
        startButton.levelConfig = levelConfig;
        FindAnyObjectByType<WheelBarrow>().LevelConfig = levelConfig;
        reforcementCount = 0;

        pool.SetActive(levelConfig.mapType == MapType.BackyardDay || levelConfig.mapType == MapType.BackyardNight);

        // 生成僵尸预览
        int zombieTypeCount = levelConfig.zombieList.Count;
        float y = UnityEngine.Random.Range(-2.46f, 1.64f);
        int sortLayer = zombieTypeCount;
        for (int i = 0; i < zombieTypeCount; i++)
        {
            float x = UnityEngine.Random.Range(6.4f, 7.7f);
            GameObject waitingZombie = ObjectPool.Instance.GetFromPool(levelConfig.zombieList[i].name);
            waitingZombie.GetComponent<BaseZombie>().WaitingStart = true;
            waitingZombie.transform.position = new Vector3(x, y);
            waitingZombie.GetComponent<SortingGroup>().sortingOrder = sortLayer;
            sortLayer--;
            y = UnityEngine.Random.Range(-2.46f, 1.64f);
        }

        // 生成墓碑
        TombstoneManager.Instance.SpawnTombstone();

        AudioManager.Instance.adjutant.PlaySound("start");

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

        InputManager.gameInput.UI.GameCanvas.performed += OnGameCanvasChanged;
        InputManager.gameInput.UI.ShowHealthBar.performed += OnShowHealthBar;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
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

        if (Input.GetKeyDown(KeyCode.L))
        {
            int MAX_RETRY_COUNT = 100;
            // 如果没有合法位置，等待后跳过本次生成
            if (!GridManager.Instance.ExistLegalGridToPlaceCrate())
            {
                return;
            }

            Vector3 position = new(0, 0);
            int row = 0;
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

                float randomX = UnityEngine.Random.Range(-3f, 4.5f);
                float randomY = UnityEngine.Random.Range(-3f, 2f);
                position = new Vector3(randomX, randomY);
                cellPosition = GridManager.grid.WorldToCell(position);
                cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
                cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);
                Debug.Log(cellPosition);
                retryCount++;
            } while (!GridManager.Instance.CheckGridCanPlaceCrate(cellPosition));

            // 如果找到了合法位置才生成
            if (retryCount < MAX_RETRY_COUNT)
            {
                if (levelConfig.mapType == MapType.RoofDay || levelConfig.mapType == MapType.RoofNight)
                {
                    if (cellPosition.x + 6 > 4)
                        GridManager.RoofRightGrid();
                    else
                        GridManager.RoofLeftGrid();
                }
                row = totalRow - cellPosition.y - 4;
                GameObject crate = ObjectPool.Instance.GetFromPool("Crate");
                crate.GetComponent<Crate>().CellPosition = cellPosition;
                crate.GetComponent<Crate>().row = row;
                crate.transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);
                GridManager.Instance.UpdateCrateGrid(cellPosition, 0);
            }
        }
    }

    private void OnDestroy()
    {
        GameEvents.OnSunManagerInitial -= NatureSunSpawn;
        InputManager.gameInput.UI.GameCanvas.performed -= OnGameCanvasChanged;
        InputManager.gameInput.UI.ShowHealthBar.performed -= OnShowHealthBar;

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
        shovelBank.SetActive(false);
        wheelBarrowBank.SetActive(false);

        // 注意！！！这里一定要重置时间！！！
        Time.timeScale = PauseManager.Instance.GameSpeed;

        yield return new WaitForSeconds(0.75f);

        // 移动相机
        CameraEvents.OnSelectSeed?.Invoke();
        yield return new WaitForSeconds(2f);

        seedBank.DOAnchorPosY(-70, 0.4f);
        seedChooser.DOAnchorPosY(-70, 0.3f);
    }

    IEnumerator UnSelectedSeed()
    {
        // 不可视铲子槽
        shovelBank.SetActive(false);
        wheelBarrowBank.SetActive(false);
        yield return null;
        if (levelConfig.originSeedID != null && levelConfig.originSeedID.Length > 0)
        {
            seedChooser.transform.position = new(transform.position.x, 9999);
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
            seedBank.DOAnchorPosY(-70, 0.4f);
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
            if (character.Bewitched)
                return;
            gameover = true;
            gameOverBoard.SetActive(true);
            GameEvents.OnGameOver?.Invoke();
        }
    }

    public void ReStart()
    {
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
            CompletedGameDirect(obj);
        }
        obj.GetComponent<BaseZombie>().LastZombieDieEvent -= WhenZombieDieInLastWave;
    }

    public void CompletedGameDirect(GameObject obj)
    {
        AudioManager.Instance.sfxPool.PlaySFX("ucheer");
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
            GameEvents.OnGamePause?.Invoke();
        }
        else
        {
            StopCoroutine(selectedSeedCoroutine);
            CameraEvents.OnResetCameraPosition?.Invoke();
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

            Vector3 position;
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

                float randomX = UnityEngine.Random.Range(-3f, 4.5f);
                float randomY = UnityEngine.Random.Range(-2.85f, -2f);
                position = new Vector3(randomX, randomY);
                cellPosition = GridManager.grid.WorldToCell(position);
                cellPosition.x = Mathf.Clamp(cellPosition.x, (int)xRange.x, (int)xRange.y);
                cellPosition.y = Mathf.Clamp(cellPosition.y, (int)yRange.x, (int)yRange.y);
                retryCount++;
            } while (!GridManager.Instance.CheckGridCanPlaceCrate(cellPosition));

            // 如果找到了合法位置才生成
            if (retryCount < MAX_RETRY_COUNT)
            {
                if (levelConfig.mapType == MapType.RoofDay || levelConfig.mapType == MapType.RoofNight)
                {
                    if (cellPosition.x + 6 > 4)
                        GridManager.RoofRightGrid();
                    else
                        GridManager.RoofLeftGrid();
                }
                row = totalRow - cellPosition.y - 4;
                GameObject crate = ObjectPool.Instance.GetFromPool("Crate");
                crate.GetComponent<Crate>().CellPosition = cellPosition;
                crate.GetComponent<Crate>().row = row;
                crate.transform.position = GridManager.grid.GetCellCenterWorld(cellPosition);
                GridManager.Instance.UpdateCrateGrid(cellPosition, 0);
            }

            yield return new WaitForSeconds(levelConfig.spawnCrateDuration);
        }
    }

    private void NatureSunSpawn()
    {
        // 根据地图类型设置环境索引
        if (levelConfig.mapType == MapType.FrontyardNight ||
            levelConfig.mapType == MapType.BackyardNight ||
            levelConfig.mapType == MapType.RoofNight)
        {
            environmentIndex = 1;  // 黑夜
        }
        else
        {
            environmentIndex = 0;  // 白天
        }

        // 只有白天才自然生成阳光
        SunManager.Instance.NaturalSun = (environmentIndex == 0);
    }

    public void GameStart()
    {
        // 种植初始植物
        ReforcementPlant(levelConfig.originPlants);
        // 启用铲子
        shovelBank.SetActive(true);
        // 判断是否有手推车
        if (GlobalManager.Instance.unLockWheelBarrow && levelConfig.wheelBarrowUseable)
            wheelBarrowBank.SetActive(true);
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
                Vector3Int checkPoint = new(plantData.position.x - 6, plantData.position.y - 3);
                BasePlant basePlant = plantData.plant.GetComponent<BasePlant>();
                // 如果当前植物可叠种
                if (basePlant.plantType.HasFlag(PlantType.Stackable))
                {
                    // 如果当前格子存在该叠种植物 就转为卡片
                    if (GridManager.Instance.CheckStackableGridPlaceable(checkPoint, basePlant.GetType()))
                    {
                        InitialDisposableSeed(plantData.seed, plantData.originVeterancy + 1, false);
                        continue;
                    }
                }
                // 如果当前植物为花盆
                else if (basePlant.plantType.HasFlag(PlantType.Pot))
                {
                    // 如果当前格子存在花盆或植物 就转为卡片
                    if (GridManager.Instance.GetBaseGroundPlant(checkPoint, typeof(Pot)) != null || GridManager.Instance.ExistPlant(checkPoint))
                    {
                        InitialDisposableSeed(plantData.seed, plantData.originVeterancy + 1, false);
                        continue;
                    }
                }
                else
                {
                    // 如果当前格子不可种植 就转为卡片
                    if (!GridManager.Instance.CheckGridPlaceable(checkPoint))
                    {
                        InitialDisposableSeed(plantData.seed, plantData.originVeterancy + 1, false);
                        continue;
                    }
                }

                GameObject plant = ObjectPool.Instance.GetFromPool(plantData.plant.name);
                Util.DirectPlacement(plant, checkPoint,
                    levelConfig.mapType == MapType.RoofDay || levelConfig.mapType == MapType.RoofNight,
                    plantData.originVeterancy);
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
        disposableSeed.plant = seedData.plant;
        disposableSeed.originRank = rank;
        disposableSeed.SeedChooseName = seedData.plant.name.Replace("(Clone)", "");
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
        disposableSeed.plant = seedData.plant;
        disposableSeed.originRank = rank;
        disposableSeed.SeedChooseName = seedData.plant.name.Replace("(Clone)", "");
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
        conveyorBelt.DOAnchorPosY(-70, 0.4f);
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
