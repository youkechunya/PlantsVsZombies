using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZombieSpawner : MonoBehaviour
{
    class SummonZombieInfo
    {
        public ZombieType type;
        public int count;
        public int row;

        public SummonZombieInfo() { }

        public SummonZombieInfo(ZombieType type, int count)
        {
            this.type = type;
            this.count = count;
        }
    }

    public static ZombieSpawner Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// 级别上限，用于控制当前波次生成的僵尸总战力值
    /// </summary>
    private int levelCap;
    /// <summary>
    /// 当前波次
    /// </summary>
    public int wave = 0;
    /// <summary>
    /// 当前旗帜波次
    /// </summary>
    private int currentFlagWave = 1;

    /// <summary>
    /// 波次间隔
    /// </summary>
    [SerializeField] private float nextWaveRemain;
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
                    flagBar.flags.Add(f);
                }
                flagBar.flagPart.SetSiblingIndex(slider.transform.childCount - 1);
            }

            levelName.text = levelConfig.levelName;
            difficultName.text = DifficultManager.DifficultName;
            difficultName.color = DifficultManager.Color;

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
            originRank = levelConfig.originZombieRank;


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
    [SerializeField] private GameObject hugeWaveText;
    [SerializeField] private TMP_Text levelName;
    [SerializeField] private TMP_Text difficultName;

    public LevelManager level;

    /// <summary>
    /// 当前生成的僵尸列表
    /// </summary>
    public Dictionary<int, GameObject> zombieList = new();
    /// <summary>
    /// 剩余僵尸数
    /// </summary>
    [SerializeField] private TMP_Text zombieCountText;

    /// <summary>
    /// 可游泳僵尸
    /// </summary>
    private readonly List<ZombieType> swimmableZombies = new()
    {
        ZombieType.RegularZombie, ZombieType.FlagZombie, ZombieType.ConeHeadZombie, ZombieType.BucketHeadZombie,
        ZombieType.SnorkelZombie, ZombieType.DolphinriderZombie,
        ZombieType.BalloonZombie
    };

    private readonly List<ZombieType> poolZombies = new()
    {
        ZombieType.SnorkelZombie,ZombieType.DolphinriderZombie
    };

    public int getMoneyTimes = 0;
    private int originRank = 1;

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
    public void PlayerAddZombie(ZombieType zombieType, int row)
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
                row = row
            };
            playerSummonZombieList.Add(info);
        }
    }

    private readonly Dictionary<int, int> rowDict = new();
    public List<int> eachRowCount = new();

    private void Start()
    {
        slider.gameObject.SetActive(false);
    }

    private void Update()
    {
        // 下一波倒计时
        nextWaveRemain -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.M))
        {
            RandomSpawnZombie(GetWaveZombie());
        }
    }

    protected Coroutine delayCoroutine, spawnZombieCoroutine;

    public void SummonZombie()
    {
        if (delayCoroutine != null)
            StopCoroutine(delayCoroutine);
        delayCoroutine = StartCoroutine(Delay());
    }

    IEnumerator Delay()
    {
        if (level.levelConfig.bossList.Count != 0)
        {
            GameObject newZombie = ObjectPool.Instance.GetFromPool(level.levelConfig.bossList[0].type.ToString());
            BaseZombie zombie = newZombie.GetComponent<BaseZombie>();
            zombie.sortingGroup.sortingOrder = 9999;
            zombie.masterSpeed.ResetValue();
            newZombie.GetComponent<Animator>().speed = 1f;
            Vector3 spawnPosition = new(7, 3.61f);
            newZombie.transform.position = spawnPosition;
            zombie.WaitingStart = false;
            newZombie.GetComponent<VeterancySystem>().OriginRank(originRank);
            OnSpawnNewZombie(newZombie);
        }
        yield return new WaitForSeconds(18f);
        slider.gameObject.SetActive(true);
        // 首波僵尸出现音效
        AudioManager.Instance.sfxPool.PlaySFX("awooga");
        if (spawnZombieCoroutine != null)
            StopCoroutine(spawnZombieCoroutine);
        spawnZombieCoroutine = StartCoroutine(SummonZombieIEnumerator());
    }

    IEnumerator SummonZombieIEnumerator()
    {
        // 当没到最后一波时
        while (wave < LevelConfig.totalWave)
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
            wave++;
            LevelManager.Instance.CurrentWave++;
            // 重置下一波出现时间
            nextWaveRemain = Random.Range(waveIntervalMin, waveIntervalMax);
            // 获取当前波僵尸情况
            List<SummonZombieInfo> waveInfo = GetWaveZombie();
            // 计算当前波僵尸总血量
            CalculateWaveTotalHP(waveInfo);

            switch (DifficultManager.currentDifficult)
            {
                // 休闲
                case 1:
                    break;
                // 普通
                case 2:
                    if (wave >= levelConfig.totalWave * 3 / 4)
                        if (originRank < 2)
                            originRank = 2;
                    break;
                // 困难
                case 3:
                    if (wave == levelConfig.totalWave)
                        originRank = 3;
                    if (wave >= levelConfig.totalWave / 2)
                        if (originRank < 2)
                            originRank = 2;
                    break;
                // 噩梦
                case 4:
                    if (wave == levelConfig.totalWave)
                        originRank = 3;
                    if (wave >= levelConfig.totalWave * 3 / 4)
                        if (originRank < 2)
                            originRank = 2;
                    break;
                // 终结
                case 5:
                    if (wave >= levelConfig.totalWave / 4)
                        if (originRank < 2)
                            originRank = 2;
                    if (wave >= levelConfig.totalWave * 3 / 4)
                        originRank = 3;
                    break;
            }

            // 如果是一大波
            if (wave == LevelConfig.totalWave / LevelConfig.flagWave * (currentFlagWave - 1))
            {
                yield return new WaitForSeconds(6f);
                tombstones = FindObjectsOfType<Tombstone>();
                foreach (var tombstone in tombstones)
                {
                    tombstone.spawner = this;
                    tombstone.OnSpawnZombie?.Invoke(false);
                }
            }
            // 如果是最后一波
            if (wave == LevelConfig.totalWave)
            {
                yield return new WaitForSeconds(3f);
            }
            // 生成僵尸
            RandomSpawnZombie(waveInfo);
            SpawnPlayerZombie(playerSummonZombieList);
            playerSummonZombieList.Clear();
            float yetiSpawn = Random.Range(0.0f, 100.0f);
            int randomMap = levelConfig.gridConfig.grids.Count;
            if (yetiSpawn <= 0.1f)
            {
                int randomRow = Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.x, levelConfig.gridConfig.grids[randomMap].bottomRightCorner.x + 1);
                int appearMapIndex = Util.GetRowInMapIndex(randomRow, levelConfig.gridConfig);
                if (levelConfig.gridConfig.grids[appearMapIndex].poolRows.Contains(randomRow))
                {
                    do
                    {
                        randomRow = Random.Range(levelConfig.gridConfig.grids[randomMap].topLeftCorner.x, levelConfig.gridConfig.grids[randomMap].bottomRightCorner.x + 1);
                    } while (levelConfig.gridConfig.grids[appearMapIndex].poolRows.Contains(randomRow));
                }
                float randomSpeedModifier = Random.Range(-0.3f, 0.1f);
                SpawnZombie("YetiZombie", randomSpeedModifier, randomRow);
            }
            StartCoroutine(OnWaveMoving());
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
            else if (poolZombies.Contains(type))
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
                bool swimmable = swimmableZombies.Contains(type);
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
                int randomRow = spawnableRow[Random.Range(0, spawnableRow.Count)];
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

                float randomSpeedModifier = Random.Range(-0.3f, 0.1f);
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
                        int random = Random.Range(0, iceRows.Count());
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
                float randomSpeedModifier = Random.Range(-0.3f, 0.1f);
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
        List<SummonZombieInfo> result = new();
        // 先计算级别上限
        CalculateLevelCap();
        int remainCap = levelCap;

        // 如果剩余级别上限大于 0 
        while (remainCap > 0)
        {
            // 筛选出可选僵尸种类并通过战力值降序排序
            var option = LevelConfig.zombieList.Where(z => z.powerValue <= remainCap)
                .OrderByDescending(z => z.powerValue)
                .ToList();

            if (option.Count == 0)
            {
                Debug.LogWarning($"第{wave}波：没有可用的僵尸配置");
                return result;
            }
            // 根据权重抽取僵尸
            var select = GetWeightedZombieData(option, wave);
            if (select.prefab.TryGetComponent<BaseZombie>(out var zombie))
            {
                if (zombie.onlyOne)
                {
                    if (LevelManager.Instance.ExistOnlyOneUnit(zombie.GetType()))
                        continue;
                    else
                        LevelManager.Instance.AddOnlyOneUnit(zombie.GetType());
                }
            }
            // 将抽取到的僵尸添加至结果
            AddOrIncrement(result, select.type);
            remainCap -= select.powerValue;
        }
        Debug.Log($"第{wave}波生成: {string.Join(", ", result.Select(r => $"{r.type}x{r.count}"))}, 总战力:{levelCap}");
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
        int random = Random.Range(0, sumWeight);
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
    }

    /// <summary>
    /// 计算当前波次的级别上限
    /// </summary>
    private void CalculateLevelCap()
    {
        // 每波级别上限 = int(int((当前波数 + 已完成选卡数 * 每轮总波数) * 0.8) / 2) + 1，旗帜波再* 2.5并向零取整。
        levelCap = (int)((wave + (currentFlagWave - 1) * LevelConfig.totalWave / LevelConfig.flagWave) * 0.8f * ((wave > LevelConfig.protectWaveNumber) ? LevelConfig.spawnMagnification : 0.2) / 2 + 1);
        levelCap += levelConfig.originLevelCap;
        if (LevelConfig.flagWave == 0)
        {
            Debug.LogError("警告！当前关卡未设置旗帜波！");
            return;
        }
        if (wave == LevelConfig.totalWave / LevelConfig.flagWave * currentFlagWave)
        {
            levelCap = (int)(levelCap * 2.5f);
            currentFlagWave++;
            hugeWaveText.SetActive(true);
            Debug.Log($"当前为旗帜波，级别上限为：{levelCap}");
        }
        if (getMoneyTimes > 0)
        {
            levelCap += 4 * getMoneyTimes;
            getMoneyTimes = 0;
        }
        levelCap = (int)(levelCap * DifficultManager.LevelCapMagnification);
        levelCap = Mathf.Max(1, levelCap);
    }

    /// <summary>
    /// 进度条移动
    /// </summary>
    /// <returns></returns>
    IEnumerator OnWaveMoving()
    {
        if (wave == LevelConfig.totalWave)
        {
            LevelManager.Instance.LastWaveSpawn = true;
        }
        while (slider.value < (float)wave / (float)LevelConfig.totalWave)
        {
            slider.value += Time.deltaTime / 10;
            yield return null;
        }
        slider.value = (float)wave / (float)LevelConfig.totalWave;
    }

    /// <summary>
    /// 计算当前波次生成的僵尸总血量。
    /// 注：二类防具的血量只取 20% 且舞王召唤的伴舞以及蹦极僵尸等不计入总血量
    /// </summary>
    /// <param name="waveInfomation"></param>
    private void CalculateWaveTotalHP(List<SummonZombieInfo> waveInfomation)
    {
        waveHP = 0;
        for (int i = 0; i < waveInfomation.Count; i++)
        {
            for (int j = 0; j < waveInfomation[i].count; j++)
            {
                switch (waveInfomation[i].type)
                {
                    case ZombieType.RegularZombie:
                    case ZombieType.SnorkelZombie:
                    case ZombieType.ArcherZombie:
                        waveHP += 270;
                        break;
                    case ZombieType.ConeHeadZombie:
                        waveHP += 270 + 370;
                        break;
                    case ZombieType.BucketHeadZombie:
                        waveHP += 270 + 1100;
                        break;
                    case ZombieType.PolevaulterZombie:
                    case ZombieType.DancingZombie:
                    case ZombieType.DolphinriderZombie:
                    case ZombieType.JackboxZombie:
                    case ZombieType.PogoZombie:
                        waveHP += 500;
                        break;
                    case ZombieType.ScreenDoorZombie:
                        waveHP += 270 + (int)(1100 * 0.2f);
                        break;
                    case ZombieType.FootballZombie:
                        waveHP += 270 + 1400;
                        break;
                    case ZombieType.NewspaperZombie:
                        waveHP += 270 + (int)(150 * 0.2f);
                        break;
                    case ZombieType.Zamboni:
                    case ZombieType.YetiZombie:
                        waveHP += 1350;
                        break;
                    case ZombieType.DiggerZombie:
                        waveHP += 270 + 100;
                        break;
                    case ZombieType.BalloonZombie:
                        waveHP += 270 + 20;
                        break;
                    case ZombieType.CatapultZombie:
                        waveHP += 500;
                        break;
                    case ZombieType.Gargantuar:
                        waveHP += 3000;
                        break;
                    case ZombieType.LadderZombie:
                        waveHP += 500;
                        break;
                    case ZombieType.GigaGargantuar:
                        waveHP += 6000;
                        break;
                    default:
                        break;
                }
            }
        }
        currentWaveHP = waveHP;
        criticalWaveHP = (int)(waveHP * Random.Range(0.5f, 0.65f));
    }

    /// <summary>
    /// 更新剩余僵尸提示
    /// </summary>
    public void SetZombieRemainText()
    {
        zombieCountText.text = "剩余僵尸数：" + zombieList.Count;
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
        zombieConfig.belongingWave = wave;
        zombieConfig.GetComponent<BaseZombie>().spawner = this;
        zombieList.Add(newZombie.GetInstanceID(), newZombie);
        SetZombieRemainText();
        LevelManager.Instance.SubscribeForLastWaveZombie(newZombie);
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
        float speedModifierPercent = speedModifier + (LevelConfig.zombieSpeedMagnification - 1);
        zombie.masterSpeed.AddModifier(new AttributeModifier(speedModifierPercent, ModifierType.Percent, null));
        newZombie.GetComponent<Animator>().speed = zombie.masterSpeed.GetValue();
        float randomOffset = Random.Range(-0.5f, 0.5f);
        int mapIndex = Util.GetRowInMapIndex(spawnRow, levelConfig.gridConfig);
        // 在当前地图的行信息
        int mapRow = spawnRow - levelConfig.gridConfig.grids[mapIndex].topLeftCorner.x;
        Vector3 spawnPosition = new(0.7f * levelConfig.gridConfig.grids[mapIndex].Cols + LevelConfig.gridConfig.zombieSpawnOffset + randomOffset,
            levelConfig.gridConfig.grids[mapIndex].TopRowY - mapRow * levelConfig.gridConfig.grids[mapIndex].EachRowOffset);
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        newZombie.GetComponent<VeterancySystem>().OriginRank(originRank);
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
        zombie.Row = spawnRow;
        zombie.UpdateSortingLayer();
        int mapIndex = Util.GetRowInMapIndex(spawnRow, levelConfig.gridConfig);
        // 在当前地图的行信息
        int mapRow = spawnRow - levelConfig.gridConfig.grids[mapIndex].topLeftCorner.x;
        Vector3 spawnPosition = new(position.x, levelConfig.gridConfig.grids[mapIndex].TopRowY - mapRow * levelConfig.gridConfig.grids[mapIndex].EachRowOffset);
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        newZombie.GetComponent<VeterancySystem>().OriginRank(originRank);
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
        if (row < iceLineRenderers.Count && iceLineRenderers[row] != null)
        {
            iceLineRenderers[row].ReturnDuration = 0.2f;
        }
    }
}
