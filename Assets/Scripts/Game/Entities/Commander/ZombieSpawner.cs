using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ZombieSpawner : MonoBehaviour
{
    class SummonZombieInfo
    {
        public ZombieType type;
        public int count;
        public int row;
        public Vector3 position;

        public SummonZombieInfo()
        {
            position = new Vector3(-1, -1);
        }

        public SummonZombieInfo(ZombieType type, int count)
        {
            this.type = type;
            this.count = count;
            position = new Vector3(-1, -1);
        }
    }

    public static ZombieSpawner Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        GameEvents.OnReselectCard += SurvivalHideFlag;
        GameEvents.OnRestartGame += SurvivalResetFlag;
    }

    /// <summary>
    /// 级别上限，用于控制当前波次生成的僵尸总战力值
    /// </summary>
    private int levelCap;

    private int wave = 0;
    /// <summary>
    /// 当前波次
    /// </summary>
    public int Wave
    {
        get => wave;
        set
        {
            wave = value;
            OnWaveChanged?.Invoke();
        }
    }
    [SerializeField] private int totalWave;
    public int TotalWave => totalWave;
    /// <summary>
    /// 最近一次完整刷出僵尸的波次
    /// </summary>
    private int spawnedWave;
    public int SpawnedWave => spawnedWave;

    private int currentRound = 0;
    public int CurrentRound
    {
        get => currentRound;
        set
        {
            currentRound = value;
            if (forceSelectCardCoroutine != null)
                StopCoroutine(forceSelectCardCoroutine);
        }
    }
    /// <summary>
    /// 当前即将进行的旗帜波次，初始是 1
    /// </summary>
    private int currentFlagWave = 1;
    public int CurrentFlagWave
    {
        get => currentFlagWave;
        set
        {
            currentFlagWave = value;
        }
    }
    public event Action OnWaveChanged;

    /// <summary>
    /// 波次间隔
    /// </summary>
    [SerializeField] private float nextWaveRemain;
    public float NextWaveRemain => nextWaveRemain;
    private readonly float waveIntervalMin = 25f;
    private readonly float waveIntervalMax = 31f;

    /// <summary>
    /// 当前波次的总血量
    /// </summary>
    [SerializeField] private int waveHP;
    /// <summary>
    /// 触发下一波的临界血量
    /// </summary>
    [SerializeField] private int criticalWaveHP;
    /// <summary>
    /// 当前波次的剩余血量
    /// </summary>
    public int currentWaveHP;
    private LevelConfig levelConfig;
    /// <summary>
    /// 本关信息
    /// </summary>
    public LevelConfig LevelConfig
    {
        get => levelConfig;
        set
        {
            levelConfig = value;

            if (levelConfig.totalWave != 0)
            {
                flagBar = slider.GetComponent<FlagBar>();
                // 动态生成本关旗帜数
                for (int i = 0; i < LevelConfig.flagWave; i++)
                {
                    float flagPos = -63 + (63 + 72) / LevelConfig.flagWave * i;
                    GameObject f = Instantiate(flag, slider.gameObject.transform);
                    RectTransform rectTransform = f.GetComponent<RectTransform>();
                    rectTransform.anchoredPosition = new Vector2(flagPos, 7);
                    rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    Transform part2 = f.transform.Find("Part2");
                    flagPartDefaultPos.Add(part2 != null ? ((RectTransform)part2).anchoredPosition : Vector2.zero);
                    flagBar.flags.Add(f);
                }
                flagBar.flagPart.SetSiblingIndex(slider.transform.childCount - 1);
            }

            levelName.text = levelConfig.levelName;

            DifficultConfig displayConfig = DifficultManager.Instance.GetDisplayDifficultConfig();
            difficultName.text = displayConfig.difficultName;
            difficultName.color = displayConfig.color;

            // 生成地面碰撞体
            int totalRow = 0;
            for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
            {
                float rowY = levelConfig.gridConfig.grids[i].TopRowY;
                for (int j = levelConfig.gridConfig.grids[i].topLeftCorner.x; j <= levelConfig.gridConfig.grids[i].bottomRightCorner.x; j++)
                {
                    GameObject row = new()
                    {
                        layer = LayerMask.NameToLayer("Ground")
                    };
                    row.transform.SetParent(mapTransform);
                    row.transform.localPosition = new Vector3(0, rowY);
                    row.AddComponent<GroundRow>().row = j;
                    EdgeCollider2D edge = row.AddComponent<EdgeCollider2D>();
                    edge.isTrigger = true;
                    Vector2[] collRange;
                    if (levelConfig.mapConfig.maps[i].onRoof)
                        collRange = new Vector2[] { new(7, 0), new(1.2f, 0), new(-7, -2f) };
                    else
                        collRange = new Vector2[] { new(-9, 0), new(9, 0) };
                    edge.points = collRange;
                    LevelManager.Instance.rows.Add(j, row);
                    rowY -= levelConfig.gridConfig.grids[i].EachRowOffset;
                }
                totalRow += levelConfig.gridConfig.grids[i].Rows;
            }


            int rowIndex = 0;
            for (int i = 0; i < levelConfig.gridConfig.grids.Count; i++)
            {
                for (int j = levelConfig.gridConfig.grids[i].topLeftCorner.x; j <= levelConfig.gridConfig.grids[i].bottomRightCorner.x; j++)
                {
                    rowDict.Add(j, rowIndex++);
                    eachRowCount.Add(0);
                }
            }
        }
    }

    [SerializeField] private Slider slider;
    public FlagBar flagBar;
    [SerializeField] private GameObject flag;
    private readonly List<Vector2> flagPartDefaultPos = new();

    [SerializeField] private GameObject hugeWaveText;
    [SerializeField] private TMP_Text levelName;
    [SerializeField] private TMP_Text difficultName;

    [SerializeField] private ZombieData flagZombie;

    /// <summary>
    /// 当前总的生成的僵尸列表
    /// </summary>
    public Dictionary<int, GameObject> zombieList = new();
    /// <summary>
    /// 当前波生成的僵尸列表
    /// </summary>
    public List<BaseZombie> currentWaveZombieList = new();
    /// <summary>
    /// 剩余僵尸数
    /// </summary>
    [SerializeField] private TMP_Text zombieCountText;

    /// <summary>
    /// 在箱子中开出钱的次数
    /// </summary>
    public int getMoneyTimes = 0;

    private Tombstone[] tombstones;

    [SerializeField] private Transform mapTransform;

    /// <summary>
    /// 每一行的冰道
    /// </summary>
    public Dictionary<int, Ice> iceLineRenderers = new();
    public LineRenderer GetIceLine(int row)
    {
        if (iceLineRenderers.TryGetValue(row, out var iceLine))
            return iceLine.line;
        else
            return null;
    }

    private readonly List<SummonZombieInfo> playerSummonZombieList = new();
    public void PlayerAddZombie(ZombieType zombieType, int row, Vector3 position = new())
    {
        var find = playerSummonZombieList.Find(zombie => zombie.type == zombieType && zombie.row == row);
        if (find != null)
        {
            find.count++;
        }
        else
        {
            SummonZombieInfo info = new()
            {
                type = zombieType,
                count = 1,
                row = row,
                position = position
            };
            playerSummonZombieList.Add(info);
        }
    }

    private readonly Dictionary<int, int> rowDict = new();
    public List<int> eachRowCount = new();

    private readonly float groanDuration = 5;
    private float nextGroanTime = 5;

    public float spawnMagnification = 1f;

    private Coroutine forceSelectCardCoroutine;
    /// <summary>
    /// 生存模式下是否提前进入选卡
    /// </summary>
    public bool selectCardAdvance;

    public readonly float forcedEnterSelectedDuration = 49f;
    public float startForcedRemainTime;
    public float ForcedRemainTime =>
    forceSelectCardCoroutine == null
        ? 0f
        : Mathf.Max(0f, forcedEnterSelectedDuration - (Time.time - startForcedRemainTime));

    /// <summary>
    /// 每行距离上次、上上次被选中的次数
    /// </summary>
    private readonly Dictionary<int, int> rowLastPicked = new();
    private readonly Dictionary<int, int> rowSecondLastPicked = new();

    /// <summary>
    /// 每行小推车最近一次被用掉的波数（没丢过车 = 0）
    /// </summary>
    private readonly Dictionary<int, int> rowLastMowerWave = new();

    private void Start()
    {
        slider.gameObject.SetActive(false);
    }

    private void Update()
    {
        // 下一波倒计时
        nextWaveRemain -= Time.deltaTime;

        //if (Keyboard.current.mKey.wasPressedThisFrame)
        //{
        //    RandomSpawnZombie(GetWaveZombie());
        //}
        if (Wave > 0 && nextGroanTime > 0)
        {
            nextGroanTime -= Time.deltaTime;
        }
    }

    protected Coroutine delayCoroutine, spawnZombieCoroutine, zombieGroanCoroutine;

    public void SummonZombie()
    {
        if (levelConfig.type == LevelType.Endless)
            totalWave = levelConfig.totalWave * currentRound;
        else
            totalWave = levelConfig.totalWave;
        if (delayCoroutine != null)
            StopCoroutine(delayCoroutine);
        delayCoroutine = StartCoroutine(Delay());
    }

    IEnumerator Delay()
    {
        foreach (var boss in levelConfig.bossList)
        {
            if (boss.spawnWhenStart)
            {
                SpawnBoss(boss.zombieData);
            }
        }
        float wait = levelConfig.firstWaveAppearTime;
        while (wait > 0f && !resumed)
        {
            wait -= Time.deltaTime;
            yield return null;
        }
        slider.gameObject.SetActive(true);
        // 首波僵尸出现音效
        AudioManager.Instance.sfxPool.PlaySFX("awooga");
        if (spawnZombieCoroutine != null)
            StopCoroutine(spawnZombieCoroutine);
        spawnZombieCoroutine = StartCoroutine(SummonZombieIEnumerator());
        if (zombieGroanCoroutine != null)
            StopCoroutine(zombieGroanCoroutine);
        zombieGroanCoroutine = StartCoroutine(ZombieGroan());
    }

    public void SpawnBoss(ZombieData boss)
    {
        GameObject newBoss = ObjectPool.Instance.GetFromPool(boss.type.ToString());
        BaseZombie bossConfig = newBoss.GetComponent<BaseZombie>();
        bossConfig.sortingGroup.sortingOrder = 9999;
        bossConfig.masterSpeed.ResetValue();
        newBoss.GetComponent<Animator>().speed = 1f;
        Vector3 spawnPosition = new(7, 3.61f);
        newBoss.transform.position = spawnPosition;
        bossConfig.WaitingStart = false;
        OnSpawnNewZombie(newBoss);
    }

    IEnumerator SummonZombieIEnumerator()
    {
        // 当没到最后一波时
        while (wave < totalWave)
        {
            if (PauseManager.Instance.isPause)
            {
                yield return null;
                continue;
            }

            if (nextWaveRemain > 0)
            {
                if (currentWaveHP <= criticalWaveHP && nextWaveRemain >= 2f)
                    nextWaveRemain = 2f;

                yield return null;
                continue;
            }
            // 进行当前一波
            Wave++;

            // 墓碑生成判定
            // 先判断是否自然生成
            if (levelConfig.naturalTombstone && levelConfig.tombstoneSituation != null)
            {
                // 遍历每张地图墓碑生成情况
                for (int i = 0; i < levelConfig.tombstoneSituation.Count; i++)
                {
                    if (i >= levelConfig.gridConfig.grids.Count)
                        break;

                    var situation = levelConfig.tombstoneSituation[i];
                    // 判断是否可以生成墓碑
                    if (situation.tombstoneSpawnEveryWaves <= 0)
                        continue;
                    if (Wave % situation.tombstoneSpawnEveryWaves != 0)
                        continue;

                    // 如果该地图不自然生成墓碑就跳过
                    if (situation.tombstonePerSpawn <= 0)
                        continue;

                    if (situation.tombstoneSpawnCols == null || situation.tombstoneSpawnCols.Count < 2)
                        continue;

                    GridConfig.Grid mapGrid = levelConfig.gridConfig.grids[i];

                    int colMin = mapGrid.topLeftCorner.y + situation.tombstoneSpawnCols[0];
                    int colMax = mapGrid.topLeftCorner.y + situation.tombstoneSpawnCols[1];
                    int rowMin = mapGrid.topLeftCorner.x;
                    int rowMax = mapGrid.bottomRightCorner.x;

                    for (int j = 0; j < situation.tombstonePerSpawn; j++)
                    {
                        if (!TombstoneManager.Instance.SpawnInRange(colMin, colMax, rowMin, rowMax))
                            break;
                    }
                }
            }

            // 重置下一波出现时间
            nextWaveRemain = UnityEngine.Random.Range(waveIntervalMin, waveIntervalMax);
            // 获取当前波僵尸情况
            List<SummonZombieInfo> waveInfo = GetWaveZombie();
            // 计算当前波僵尸总血量
            CalculateWaveTotalHP();

            // 如果是最后一波
            if (Wave == totalWave)
            {
                // 如果不是生存模式
                if (levelConfig.type != LevelType.Endless)
                    yield return new WaitForSeconds(3f);
                else
                {
                    if (forceSelectCardCoroutine != null)
                        StopCoroutine(forceSelectCardCoroutine);
                    forceSelectCardCoroutine = StartCoroutine(ForceReturnToSelectCard(forcedEnterSelectedDuration));
                    startForcedRemainTime = Time.time;
                }
            }
            // 如果是一大波
            if (Wave == LevelConfig.totalWave / LevelConfig.flagWave * (currentFlagWave - 1))
            {
                yield return new WaitForSeconds(6f);
                tombstones = FindObjectsOfType<Tombstone>();
                foreach (var tombstone in tombstones)
                {
                    tombstone.spawner = this;
                    tombstone.OnSpawnZombie?.Invoke(false);
                }
                SpawnFlagZombie();
            }

            foreach (var boss in levelConfig.bossList)
            {
                if (Wave == boss.appearWave && !boss.spawnWhenStart)
                {
                    SpawnBoss(boss.zombieData);
                }
            }

            // 生成僵尸
            RandomSpawnZombie(waveInfo);
            SpawnPlayerZombie(playerSummonZombieList);
            playerSummonZombieList.Clear();
            spawnedWave = Wave;
            StartCoroutine(OnWaveMoving());
        }
    }

    private IEnumerator ForceReturnToSelectCard(float duration)
    {
        yield return new WaitForSeconds(duration);
        LevelManager.Instance.StartSeedSelection();
    }

    private void SpawnFlagZombie()
    {
        for (int i = 0; i < levelConfig.mapConfig.maps.Count; i++)
        {
            int randomRow = UnityEngine.Random.Range(levelConfig.gridConfig.grids[i].topLeftCorner.x, levelConfig.gridConfig.grids[i].bottomRightCorner.x);
            float randomSpeedModifier = UnityEngine.Random.Range(0.5f, 1f);
            SpawnZombie(flagZombie.type.ToString(), randomSpeedModifier, randomRow);
        }
    }

    /// <summary>
    /// 根据当前波的信息在随机行生成僵尸
    /// </summary>
    /// <param name="waveInfo"></param>
    private void RandomSpawnZombie(List<SummonZombieInfo> waveInfo)
    {
        if (waveInfo == null)
            return;

        // 循环遍历波中存在的僵尸生成信息
        for (int i = 0; i < waveInfo.Count; i++)
        {
            ZombieType type = waveInfo[i].type;
            List<int> spawnableRow = new();

            // 雪橇车：只能用冰道行
            if (type == ZombieType.Bobsled)
            {
                foreach (var kv in iceLineRenderers)
                {
                    if (kv.Value != null && kv.Value.line != null)
                        spawnableRow.Add(kv.Key);
                }
                if (spawnableRow.Count == 0)
                    continue;
            }
            // 泳池专属僵尸：只能用水池行
            else if (ZombieRules.spawnOnPoolOnly.Contains(type))
            {
                foreach (var grid in levelConfig.gridConfig.grids)
                {
                    if (grid.poolRows == null) continue;
                    foreach (var row in grid.poolRows)
                        spawnableRow.Add(row);
                }

                if (spawnableRow.Count == 0)
                    continue;
            }
            // 其他僵尸
            else
            {
                bool swimmable = ZombieRules.swimmableZombie.Contains(type);
                foreach (var grid in levelConfig.gridConfig.grids)
                {
                    for (int row = grid.topLeftCorner.x; row <= grid.bottomRightCorner.x; row++)
                    {
                        bool isPool = grid.poolRows != null && grid.poolRows.Contains(row);
                        if (isPool && !swimmable)
                            continue;
                        spawnableRow.Add(row);
                    }
                }

                if (spawnableRow.Count == 0)
                    continue;
            }

            // 遍历僵尸数量
            for (int j = 0; j < waveInfo[i].count; j++)
            {
                int randomRow = PickSpawnRow(spawnableRow);
                // 因为雪橇车小队不是用僵尸生成而是雪橇车生成，所以要单独讨论
                if (type == ZombieType.Bobsled)
                {
                    Ice ice = iceLineRenderers[randomRow];
                    GameObject bobsled = ObjectPool.Instance.GetFromPool(type.ToString());
                    bobsled.transform.position = ice.line.GetPosition(1) + new Vector3(0, -0.86f, 0);
                    Bobsled bobsledConfig = bobsled.GetComponent<Bobsled>();
                    bobsledConfig.row = randomRow;
                    bobsledConfig.Spawner = this;
                    bobsledConfig.ice = ice.line;
                    // 图层顺序依次为底座植物，包围植物后层，植物，包围植物前层，僵尸后层（大部分僵尸），雪橇车后层，僵尸中层，雪橇车前层，僵尸前层
                    bobsledConfig.spriteList[0].sortingOrder = randomRow * 9 + 5;
                    bobsledConfig.spriteList[1].sortingOrder = randomRow * 9 + 7;
                    continue;
                }

                float randomSpeedModifier = UnityEngine.Random.Range(-0.3f, 0.3f);
                SpawnZombie(type.ToString(), randomSpeedModifier, randomRow);
            }
        }
    }

    private void SpawnPlayerZombie(List<SummonZombieInfo> waveInfo)
    {
        if (waveInfo == null)
            return;

        for (int i = 0; i < waveInfo.Count; i++)
        {
            for (int j = 0; j < waveInfo[i].count; j++)
            {
                if (waveInfo[i].type == ZombieType.Bobsled)
                {
                    bool existIce = false;
                    foreach (var iceCheck in iceLineRenderers.Values)
                    {
                        if (iceCheck != null)
                            existIce = true;
                    }
                    if (!existIce)
                        continue;

                    int randomIceRow = 0;
                    Ice ice = null;
                    int tryCount = 0;
                    List<int> iceRows = iceLineRenderers.Keys.ToList();
                    do
                    {
                        if (tryCount >= 20)
                            break;
                        tryCount++;
                        int random = UnityEngine.Random.Range(0, iceRows.Count());
                        randomIceRow = iceRows[random];
                    } while (!iceLineRenderers.TryGetValue(randomIceRow, out ice));
                    if (tryCount >= 20)
                        break;
                    if (ice.line == null)
                        break;

                    GameObject bobsled = ObjectPool.Instance.GetFromPool(waveInfo[i].type.ToString());
                    bobsled.transform.position = ice.line.GetPosition(1) + new Vector3(0, -0.86f, 0);
                    Bobsled bobsledConfig = bobsled.GetComponent<Bobsled>();
                    bobsledConfig.row = randomIceRow;
                    bobsledConfig.Spawner = this;
                    bobsledConfig.ice = ice.line;
                    // 图层顺序依次为底座植物，包围植物后层，植物，包围植物前层，僵尸后层（大部分僵尸），雪橇车后层，僵尸中层，雪橇车前层，僵尸前层
                    bobsledConfig.spriteList[0].sortingOrder = randomIceRow * Util.eachRowSortingOrder + 5;
                    bobsledConfig.spriteList[1].sortingOrder = randomIceRow * Util.eachRowSortingOrder + 7;
                    continue;
                }
                if (waveInfo[i].type == ZombieType.BungiZombie)
                {
                    SpawnZombie(waveInfo[i].type.ToString(), waveInfo[i].row, waveInfo[i].position);
                    continue;
                }
                float randomSpeedModifier = UnityEngine.Random.Range(-0.3f, 0.3f);
                SpawnZombie(waveInfo[i].type.ToString(), randomSpeedModifier, waveInfo[i].row);
            }
        }
    }

    /// <summary>
    /// 获取当前波次的僵尸种类及数量
    /// </summary>
    /// <returns></returns>
    private List<SummonZombieInfo> GetWaveZombie()
    {
        // 清空当前波的僵尸列表
        currentWaveZombieList.Clear();
        List<SummonZombieInfo> result = new();
        // 先计算级别上限
        CalculateLevelCap();
        int remainCap = levelCap;

        // 如果剩余级别上限大于 0 
        while (remainCap > 0)
        {
            // 筛选出可选僵尸种类并通过战力值降序排序
            var option = LevelConfig.zombieList.Where(z => z.powerValue <= remainCap)
                .Where(z => levelConfig.type != LevelType.Endless
                         || allowedZombieTypes.Count == 0
                         || allowedZombieTypes.Contains(z.type))
                .Where(z => levelConfig.type != LevelType.Endless
                         || ZombieRules.GetMinAppearRound(z.type) <= CurrentRound)
                .OrderByDescending(z => z.powerValue)
                .ToList();

            if (option.Count == 0)
            {
                Debug.LogWarning($"第{Wave}波：没有可用的僵尸配置");
                return result;
            }
            // 根据权重抽取僵尸
            var select = GetWeightedZombieData(option, Wave);
            // 判断唯一性
            if (select.prefab.TryGetComponent<BaseZombie>(out var zombie))
            {
                if (ZombieRules.limitExistZombie.ContainsKey(zombie.zombieType))
                {
                    if (zombie.IsAtLimit())
                        continue;
                    else
                        GameState.AddLimitExistZombie(zombie.zombieType);
                }
            }
            // 将抽取到的僵尸添加至结果
            AddOrIncrement(result, select.type);

            remainCap -= select.powerValue;

            // 雪人的额外判断
            float random = UnityEngine.Random.Range(0.0f, 100.0f);
            if (random < 0.01f)
            {
                AddOrIncrement(result, ZombieType.YetiZombie);
                remainCap -= Util.yetiValueCap;
            }
        }
        Debug.Log($"第{Wave}波生成: {string.Join(", ", result.Select(r => $"{r.type}x{r.count}"))}, 总战力:{levelCap}");
        return result;
    }

    /// <summary>
    /// 加权算法获取随机僵尸
    /// </summary>
    /// <param name="available"></param>
    /// <param name="currentWave"></param>
    /// <returns></returns>
    private ZombieData GetWeightedZombieData(List<ZombieData> available, int currentWave)
    {
        // 获取当前可选取僵尸的权重
        List<int> weights = available.Select(z => z.GetWeight(currentWave)).ToList();
        // 获取权重和
        int sumWeight = weights.Sum();
        // 随机抽取一个数然后根据这个数落在哪个权重区来选取僵尸
        int random = UnityEngine.Random.Range(0, sumWeight);
        // 当前权重区
        int current = 0;
        for (int i = 0; i < available.Count; i++)
        {
            current += weights[i];
            if (random < current)
            {
                return available[i];
            }
        }
        // 保底（一般不会执行到这）
        return available.Last();
    }

    private void AddOrIncrement(List<SummonZombieInfo> list, ZombieType type)
    {
        var existing = list.Find(z => z.type == type);
        if (existing != null)
        {
            existing.count++;
        }
        else
        {
            list.Add(new SummonZombieInfo(type, 1));
        }

        currentWaveZombieList.Add(FindZombieConfig(type));
    }

    private BaseZombie FindZombieConfig(ZombieType zombieType)
    {
        foreach (var zombie in levelConfig.zombieList)
        {
            if (zombie == null)
                continue;
            if (zombie.type == zombieType)
            {
                if (zombie.prefab == null)
                    continue;
                if (zombie.prefab.TryGetComponent(out BaseZombie baseZombie))
                    return baseZombie;
            }
        }
        return null;
    }

    /// <summary>
    /// 计算当前波次的级别上限
    /// </summary>
    private void CalculateLevelCap()
    {
        if (LevelConfig.flagWave == 0)
        {
            Debug.LogError("警告！当前关卡未设置旗帜波！");
            this.levelCap = 1;
            return;
        }

        // 每波级别上限 = int(int((当前波数 + 已完成波数 * 每轮总波数) * 0.8) / 2) + 1，旗帜波再 * 2.5 并向下取整。
        // 每大波内的总小波数（每轮总波数）
        int totalWavePerRound = levelConfig.totalWave / levelConfig.flagWave;
        int waveInRound = wave + (currentFlagWave - 1) * totalWavePerRound;
        // c = int(int((当前波数 + 已完成轮数 * 每轮总波数) * 0.8) / 2) + 1
        int levelCap = (int)(waveInRound * 0.8f) / 2 + 1;
        // 旗帜波判定
        if (Wave == totalWavePerRound * currentFlagWave)
        {
            levelCap = (int)(levelCap * 2.5f);
            CurrentFlagWave++;
            hugeWaveText.SetActive(true);
        }

        // 关卡额外倍率
        if (wave > levelConfig.protectWaveNumber)
        {
            levelCap = (int)(levelCap * levelConfig.spawnMagnification);
        }

        // 难度额外倍率
        levelCap = (int)(levelCap * DifficultManager.Instance.GetCurrentDifficultConfig().levelCapMagnification);
        levelCap += DifficultManager.Instance.GetCurrentDifficultConfig().extraLevelCap;

        levelCap += levelConfig.originLevelCap;

        // 钱箱子额度
        if (getMoneyTimes > 0)
        {
            levelCap += 4 * getMoneyTimes;
            getMoneyTimes = 0;
        }

        int atLeast = levelConfig.originLevelCap > 0 ? levelConfig.originLevelCap : 1;
        // 保底额度
        levelCap = Mathf.Max(atLeast, levelCap);
        if (levelConfig.type == LevelType.Endless)
            levelCap = Mathf.Min(levelCap, 500);
        this.levelCap = levelCap;
    }

    /// <summary>
    /// 进度条移动
    /// </summary>
    /// <returns></returns>
    IEnumerator OnWaveMoving()
    {
        if (Wave == totalWave)
        {
            LevelManager.Instance.LastWaveSpawn = true;
        }

        float progress = GetWaveProgress();

        while (slider.value < progress)
        {
            slider.value += Time.deltaTime / 10;
            yield return null;
        }

        RefreshWaveProgress();
    }

    /// <summary>
    /// 更新剩余僵尸提示
    /// </summary>
    public void SetZombieRemainText()
    {
        zombieCountText.text = "剩余僵尸数：" + zombieList.Count;
    }

    public void RemoveZombie(GameObject zombie)
    {
        if (zombie == null)
            return;
        if (zombieList.Remove(zombie.GetInstanceID()))
            SetZombieRemainText();
    }

    protected IEnumerator ZombieGroan()
    {
        if (zombieList.Count <= 0 || nextGroanTime > 0)
        {
            yield return null;
        }
        nextGroanTime = groanDuration;
        int random = UnityEngine.Random.Range(1, 7);
        AudioManager.Instance.sfxPool.PlaySFX("groan" + random);
    }

    /// <summary>
    /// 将当前僵尸添加至当前波
    /// </summary>
    /// <param name="newZombie"></param>
    public void OnSpawnNewZombie(GameObject newZombie)
    {
        if (zombieList.ContainsKey(newZombie.GetInstanceID()))
            return;

        BaseZombie zombieConfig = newZombie.GetComponent<BaseZombie>();
        zombieConfig.belongingWave = Wave;
        zombieConfig.spawner = this;
        zombieList.Add(newZombie.GetInstanceID(), newZombie);
        SetZombieRemainText();
        LevelManager.Instance.SubscribeForLastWaveZombie(newZombie);
    }

    /// <summary>
    /// 只计算由系统生成的当前波次的僵尸总血量。不考虑玩家生成。
    /// 注：二类防具的血量只取 20% 且舞王召唤的伴舞以及蹦极僵尸等不计入总血量
    /// </summary>
    private void CalculateWaveTotalHP()
    {
        waveHP = 0;
        foreach (var zombie in currentWaveZombieList)
        {
            if (zombie == null)
                continue;
            if (zombie.zombieType == ZombieType.BungiZombie)
                continue;
            waveHP += zombie.characterConfig.maxHealth;
            if (zombie.armor != null)
            {
                waveHP += zombie.armor.GetArmorHPForWaveHP();
            }
        }
        currentWaveHP = waveHP;
        criticalWaveHP = (int)(waveHP * UnityEngine.Random.Range(0.5f, 0.65f));
    }

    /// <summary>
    /// 生成僵尸（在行尾）
    /// </summary>
    /// <param name="zombieName"></param>
    /// <param name="speedModifier"></param>
    /// <param name="spawnRow"></param>
    public void SpawnZombie(string zombieName, float speedModifier, int spawnRow)
    {
        GameObject newZombie = ObjectPool.Instance.GetFromPool(zombieName);
        BaseZombie zombie = newZombie.GetComponent<BaseZombie>();
        zombie.Row = spawnRow;
        zombie.UpdateSortingLayer();
        float randomOffset = UnityEngine.Random.Range(-0.5f, 0.5f);
        int mapIndex = Util.GetRowInMapIndex(spawnRow, levelConfig.gridConfig);
        // 在当前地图的行信息
        int mapRow = spawnRow - levelConfig.gridConfig.grids[mapIndex].topLeftCorner.x;
        Vector3 spawnPosition = new(0.7f * levelConfig.gridConfig.grids[mapIndex].Cols + LevelConfig.gridConfig.zombieSpawnOffset + randomOffset,
            levelConfig.gridConfig.grids[mapIndex].TopRowY - mapRow * levelConfig.gridConfig.grids[mapIndex].EachRowOffset);
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        float speedModifierPercent = speedModifier + (LevelConfig.zombieSpeedMagnification - 1);
        zombie.masterSpeed.AddModifier(new AttributeModifier(speedModifierPercent, ModifierType.Percent, null));
        newZombie.GetComponent<Animator>().speed = zombie.masterSpeed.GetValue();
        OnSpawnNewZombie(newZombie);
        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.AddZombie(spawnRow, zombie);

        eachRowCount[rowDict[spawnRow]]++;
    }

    /// <summary>
    /// 在任意位置生成僵尸，只传 x 坐标即可
    /// </summary>
    /// <param name="zombieName"></param>
    /// <param name="spawnRow"></param>
    /// <param name="position"></param>
    public void SpawnZombie(string zombieName, int spawnRow, Vector3 position)
    {
        GameObject newZombie = ObjectPool.Instance.GetFromPool(zombieName);
        BaseZombie zombie = newZombie.GetComponent<BaseZombie>();
        zombie.PlayerSpawn = true;
        zombie.Row = spawnRow;
        zombie.UpdateSortingLayer();
        int mapIndex = Util.GetRowInMapIndex(spawnRow, levelConfig.gridConfig);
        // 在当前地图的行信息
        int mapRow = spawnRow - levelConfig.gridConfig.grids[mapIndex].topLeftCorner.x;
        Vector3 spawnPosition = new(position.x, levelConfig.gridConfig.grids[mapIndex].TopRowY - mapRow * levelConfig.gridConfig.grids[mapIndex].EachRowOffset);
        if (zombie is BungiZombie bungiZombie)
        {
            // 世界坐标 → 格子坐标，行号强制用本次生成的行
            Vector3Int targetCell = GridManager.WorldToCell(position, mapIndex);
            int minCol = levelConfig.gridConfig.grids[mapIndex].topLeftCorner.y;
            int maxCol = levelConfig.gridConfig.grids[mapIndex].bottomRightCorner.y;

            bungiZombie.CellPosition = new Vector3Int(
                Mathf.Clamp(targetCell.x, minCol, maxCol),
                spawnRow);
        }
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        OnSpawnNewZombie(newZombie);
        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.AddZombie(spawnRow, zombie);

        eachRowCount[rowDict[spawnRow]]++;
    }

    public void DeductCurrentWaveHP(int value)
    {
        currentWaveHP -= value;
    }

    public void RemoveIce(int row)
    {
        if (iceLineRenderers.TryGetValue(row, out var ice) && ice != null)
        {
            ice.ReturnDuration = 0.2f;
        }
    }

    private void SurvivalHideFlag()
    {
        slider.gameObject.SetActive(false);
    }

    private void SurvivalResetFlag()
    {
        slider.gameObject.SetActive(true);
        slider.value = 0;
        LowerAllFlags();
    }

    /// <summary>
    /// 把进度条上的所有旗帜放回未升起状态
    /// </summary>
    public void LowerAllFlags()
    {
        if (flagBar == null)
            return;

        for (int i = 0; i < flagBar.flags.Count; i++)
        {
            GameObject flag = flagBar.flags[i];
            if (flag == null)
                continue;

            if (flag.TryGetComponent<Animator>(out var animator))
                animator.Play("BeforePlace", 0, 0f);

            if (i < flagPartDefaultPos.Count)
            {
                Transform part2 = flag.transform.Find("Part2");
                if (part2 is RectTransform rect)
                    rect.anchoredPosition = flagPartDefaultPos[i];
            }
        }
    }

    public void RestoreZombie(EndlessData.ZombieData zd)
    {
        GameObject go = ObjectPool.Instance.GetFromPool(zd.prefabName);
        if (go == null) return;

        BaseZombie zombie = go.GetComponent<BaseZombie>();
        zombie.Row = zd.row;
        zombie.UpdateSortingLayer();
        go.transform.position = zd.position;
        zombie.WaitingStart = false;

        if (zombie.armor != null)
            zombie.armor.RestoreArmorHPs(zd.armorHps);
        zombie.Health = zd.currentHealth;

        if (zd.bewitched)
            zombie.buffManager.AddBuff(BuffType.Bewitched, null);

        OnSpawnNewZombie(go);
        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.AddZombie(zd.row, zombie);
        if (rowDict.TryGetValue(zd.row, out int idx))
            eachRowCount[idx]++;
    }

    private bool resumed;

    public void RestoreWave(int savedWave, int savedRound, float savedNextWaveRemain, float remainForcedEnterSelectedDuration)
    {
        currentRound = Mathf.Max(
            Mathf.Max(1, savedRound),
            savedWave > 0 ? Mathf.CeilToInt((float)savedWave / levelConfig.totalWave) : 1);
        int perRoundWave = levelConfig.totalWave / levelConfig.flagWave;
        CurrentFlagWave = perRoundWave > 0 ? savedWave / perRoundWave + 1 : 1;
        totalWave = levelConfig.totalWave * currentRound;
        spawnedWave = savedWave;
        Wave = savedWave;
        LevelManager.Instance.LastWaveSpawn = wave == totalWave;

        if (wave == totalWave)
        {
            if (remainForcedEnterSelectedDuration <= 0f)
                remainForcedEnterSelectedDuration = forcedEnterSelectedDuration;

            if (forceSelectCardCoroutine != null)
                StopCoroutine(forceSelectCardCoroutine);

            startForcedRemainTime = Time.time - (forcedEnterSelectedDuration - remainForcedEnterSelectedDuration);
            forceSelectCardCoroutine = StartCoroutine(ForceReturnToSelectCard(remainForcedEnterSelectedDuration));
        }

        nextWaveRemain = savedNextWaveRemain;
        resumed = true;
    }

    private float GetWaveProgress()
    {
        int current = spawnedWave;

        if (levelConfig.type == LevelType.Endless)
        {
            if (current == currentRound * levelConfig.totalWave)
                return 1f;
            return (float)(current % levelConfig.totalWave) / levelConfig.totalWave;
        }

        return (float)current / LevelConfig.totalWave;
    }

    public void RefreshWaveProgress()
    {
        slider.value = GetWaveProgress();

        if (levelConfig.type == LevelType.Endless)
            levelName.text = $"{levelConfig.levelName}(已完成 {currentFlagWave - 1} 旗)";
    }

    /// <summary>
    /// 读档后用当前轮次/旗帜波数把已经触发的旗子摆成升起状态
    /// </summary>
    public void RestoreFlagDisplay()
    {
        if (levelConfig.type != LevelType.Endless || flagBar == null || flagBar.flags.Count == 0)
            return;

        int flagCount = levelConfig.flagWave;
        int passed = (CurrentFlagWave - 1) - (currentRound - 1) * flagCount;
        passed = Mathf.Clamp(passed, 0, flagCount);

        for (int i = 0; i < passed; i++)
        {
            int index = (flagCount - 1) - i;
            if (index < 0 || index >= flagBar.flags.Count)
                continue;

            if (flagBar.flags[index].TryGetComponent<Animator>(out var animator))
                animator.Play("FlagTrigger", 0, 1f);
        }
    }

    private readonly HashSet<ZombieType> allowedZombieTypes = new();
    public IEnumerable<ZombieType> AllowedZombieTypes => allowedZombieTypes;
    /// <summary>
    /// 按第几次选卡随机本轮准许出现的僵尸类型
    /// </summary>
    public void RollAllowedZombieTypes(int round)
    {
        allowedZombieTypes.Clear();
        if (levelConfig.type != LevelType.Endless)
            return;

        List<ZombieData> pool = levelConfig.zombieList
            .Where(z => z != null
                     && !ZombieRules.notSelectableZombie.Contains(z.type)
                     && ZombieRules.GetMinAppearRound(z.type) <= round)
            .ToList();
        if (pool.Count == 0)
            return;

        // 必出普僵
        AddAllowed(ZombieType.RegularZombie, pool);

        // 0~4 随机：等于 0 出读报，否则出路障
        AddAllowed(UnityEngine.Random.Range(0, 5) == 0 ? ZombieType.NewspaperZombie : ZombieType.ConeHeadZombie, pool);

        // 类型总数 = 轮数<8 ? 轮数+1 : 9
        int target = round < 8 ? round + 1 : 9;

        // 从剩余候选中不重复随机补足
        while (allowedZombieTypes.Count < target)
        {
            List<ZombieData> rest = pool.Where(z => !allowedZombieTypes.Contains(z.type)).ToList();
            if (rest.Count == 0)
                break;
            allowedZombieTypes.Add(rest[UnityEngine.Random.Range(0, rest.Count)].type);
        }
    }

    private void AddAllowed(ZombieType type, List<ZombieData> pool)
    {
        if (pool.Any(z => z.type == type))
            allowedZombieTypes.Add(type);
    }

    public void RestoreAllowedZombieTypes(List<int> types)
    {
        allowedZombieTypes.Clear();
        if (types == null)
            return;
        foreach (int t in types)
            allowedZombieTypes.Add((ZombieType)t);
    }

    public void OnMowerUsed(int row)
    {
        rowLastMowerWave[row] = Wave;
    }

    /// <summary>
    /// 出怪选行：行权重 + 上次/上上次被选中的平滑权重
    /// </summary>
    private int PickSpawnRow(List<int> spawnableRow)
    {
        // 判断当前是否为最后一波
        bool isLastWave = levelConfig.type != LevelType.Endless && Wave == totalWave;

        //  获取行索引
        List<int> rows = new(rowDict.Keys);
        // 每一行的权重
        float[] weights = new float[rows.Count];
        // 总权重
        float sumWeight = 0f;

        // 遍历每一行
        for (int i = 0; i < rows.Count; i++)
        {
            int row = rows[i];
            float weight = 0f;

            // 如果对于该僵尸而言当前行是可生成的
            if (spawnableRow.Contains(row))
            {
                // 如果是最后一波则将权重设为 1 
                if (isLastWave)
                {
                    weight = 1f;
                }
                else
                {
                    // 获取当前行的小推车丢失的波
                    int lastMowerWave = rowLastMowerWave.TryGetValue(row, out int wave) ? wave : 0;
                    // 计算当前行距离丢失小推车的波次
                    int mowerTest = Wave - lastMowerWave;
                    // 如果小于等于 1（刚丢车不久），则权重设为 0.01，3波后恢复
                    if (mowerTest <= 1)
                        weight = 0.01f;
                    else if (mowerTest <= 2)
                        weight = 0.5f;
                    else
                        weight = 1f;
                }
            }

            weights[i] = weight;
            sumWeight += weight;
        }

        // 如果总权重小于 0（多半出 bug 了），纯随机
        if (sumWeight <= 0f)
            return spawnableRow[UnityEngine.Random.Range(0, spawnableRow.Count)];

        // 平滑权重数组
        float[] smooth = new float[rows.Count];
        float sumSmooth = 0f;

        for (int i = 0; i < rows.Count; i++)
        {
            // 如果当前行权重小于等于 0 ，跳过
            if (weights[i] <= 0f)
                continue;

            int row = rows[i];
            // 计算当前行的权重在总权重中的比例
            float weightP = weights[i] / sumWeight;
            if (weightP < 0.000001f)
                continue;

            // 当前行距离上次被选取
            int last = rowLastPicked.TryGetValue(row, out int l) ? l : 0;
            // 当前行距离上上次被选取
            int secondLast = rowSecondLastPicked.TryGetValue(row, out int s) ? s : 0;

            // LastPicked 对结果的影响因子称为 PLast
            float pLast = (6f * last * weightP + 6f * weightP - 3f) / 4f;
            // SecondLastPicked 对结果的影响因子称为 PSecondLast
            float pSecondLast = (secondLast * weightP + weightP - 1f) / 4f;

            smooth[i] = weightP * Mathf.Clamp(pLast + pSecondLast, 0.01f, 100f);
            sumSmooth += smooth[i];
        }

        // 如果总权重小于等于 0 则在最后一行生成
        if (sumSmooth <= 0f)
            return rows[^1];

        // 生成一个随机数
        float rand = UnityEngine.Random.value * sumSmooth;
        int pickedIndex = rows.Count - 1;
        // 遍历每一行
        for (int i = 0; i < rows.Count; i++)
        {
            // 如果当前行的平滑权重小于等于 0 则直接跳过
            if (smooth[i] <= 0f)
                continue;
            rand -= smooth[i];
            // 如果减到当前行是随机数小于等于 0 了，就选中当前行的索引
            if (rand <= 0f)
            {
                pickedIndex = i;
                break;
            }
        }

        // 第 j 行插入事件
        int pickedRow = rows[pickedIndex];
        // 遍历每一行
        for (int i = 0; i < rows.Count; i++)
        {
            // 如果当前行的权重小于等于 0 则直接跳过
            if (weights[i] <= 0f)
                continue;

            int row = rows[i];
            // 如果某一行发生出怪，则所有行的上次和上上次被选取增加1，然后本行距离上次被选取（即当次选取）为 0 ，上上次被选取改为上次被选取。
            rowLastPicked[row] = (rowLastPicked.TryGetValue(row, out int l) ? l : 0) + 1;
            rowSecondLastPicked[row] = (rowSecondLastPicked.TryGetValue(row, out int s) ? s : 0) + 1;
        }

        rowSecondLastPicked[pickedRow] = rowLastPicked[pickedRow];
        rowLastPicked[pickedRow] = 0;

        return pickedRow;
    }


    private void OnDestroy()
    {
        GameEvents.OnReselectCard -= SurvivalHideFlag;
        GameEvents.OnRestartGame -= SurvivalResetFlag;
    }
}
