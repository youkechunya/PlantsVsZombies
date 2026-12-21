using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLevelConfig", menuName = "PVZ/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [System.Serializable]
    public class OriginPlant
    {
        public Vector3Int position;
        public GameObject plant;
        public int originVeterancy = 1;
        public SeedData seed;
    }

    [System.Serializable]
    public class OriginCrate
    {
        public Vector3Int position;
        public GameObject crate;
    }

    [System.Serializable]
    public class ReforcementPlants
    {
        public int wave;
        public List<OriginPlant> plants;
        public string[] adjutantText;
    }

    [System.Serializable]
    public class Boss
    {
        public bool spawnWhenStart;
        public int appearWave;
        public ZombieData zombieData;
    }

    [System.Serializable]
    public class TombstoneSpawnSituation
    {
        [Header("初始墓碑生成情况")]
        public List<int> tombstoneData;

        [Header("墓碑自然生成列")]
        public List<int> tombstoneSpawnCols;

        [Header("每次生成几座")]
        public int tombstonePerSpawn = 1;

        [Header("每隔几波生成一次墓碑")]
        public int tombstoneSpawnEveryWaves = 1;
    }

    [Header("--------------关卡基本配置---------------")]
    [Header("玩家阵营")]
    public GameFaction gameFaction;

    [Header("关卡类型")]
    public LevelType type;

    [Header("关卡ID")]
    public int levelID;

    [Header("关卡名称")]
    public string levelName;

    [Header("地图")]
    public MapConfig mapConfig;
    public GridConfig gridConfig;

    [Header("是否生成小推车")]
    public bool hasLawnMover = true;

    [Header("关卡氛围灯")]
    public Color lightColor = new(1, 1, 1, 1);

    [Header("关卡初始阳光")]
    public int originSun = 50;

    [Header("排山倒海模式")]
    public bool enableColumnLikeYouSeeEm = false;

    [Header("第一波僵尸出现时间")]
    public float firstWaveAppearTime = 18f;

    [Header("选卡音乐")]
    public BGMType selectMusic;

    [Header("背景音乐")]
    public BGMType[] bgm;

    [Header("是否有雨")]
    public bool raining;

    [Header("获胜是否停雨")]
    public bool endStopRain;

    [Header("下一关配置（没有会返回大厅）")]
    public LevelConfig nextLevelConfig;

    [Header("关卡阵营配置")]
    public FactionConfig factionConfig;

    [Header("任务简报")]
    public TaskBrief taskBrief;

    [Header("关卡机制")]
    public List<GameObject> levelMechanisms;

    [Space(50)]
    [Header("--------------僵尸出怪配置---------------")]
    [Header("如果是生存模式，则总波数为每次选卡后的总波数")]
    [Header("总波数")]
    public int totalWave;

    [Header("旗帜波数")]
    public int flagWave;

    [Header("僵尸移速倍率")]
    public float zombieSpeedMagnification = 0.2f;

    [Header("出怪倍率")]
    public float spawnMagnification = 1;

    [Header("僵尸每波的保底战力值")]
    public int originLevelCap = 0;

    [Header("本关僵尸列表")]
    public List<ZombieData> zombieList;

    [Header("本关Boss")]
    public List<Boss> bossList;

    [Header("保护波数（即不受出怪倍率影响的波数）")]
    public int protectWaveNumber = 5;

    [Header("僵尸初始星级")]
    public int originZombieRank = 1;

    [Space(50)]
    [Header("--------------玩家卡片配置---------------")]
    [Header("可否选卡")]
    public bool selectable = true;

    [Header("锁卡槽")]
    public int[] originSeedID;

    [Header("初始植物【(0，0)为左下第一格】")]
    public List<OriginPlant> originPlants;

    [Header("植物冷却倍率")]
    public float cooldownMagnification = 1f;

    [Header("传送带种子")]
    public List<DisposableSeedWithWeight> conveyorBeltPlants;

    [Header("传送带种子生成时间")]
    public float conveyorBeltSeedSpawnDuration = 4;

    [Header("一次性种子")]
    public List<DisposableSeedWithWeight> disposableSeeds;

    [Header("一次性种子生成时间")]
    public float disposableSeedSpawnDuration = 60;

    [Header("植物初始星级")]
    public int originPlantRank = 1;

    [Header("增援植物【(0，0)为左下第一格】")]
    public List<ReforcementPlants> reinforcementPlants;

    [Space(50)]
    [Header("--------------箱子配置---------------")]
    [Header("是否强制该关生成箱子")]
    public bool forceGeneraterCrate = false;

    [Header("是否允许生成箱子（可被设置影响）")]
    public bool spawnCrate = true;

    [Header("每个箱子生成的时间间隔")]
    public float spawnCrateDuration = 150;

    [Header("初始箱子")]
    public List<OriginCrate> originCrates;

    [Space(50)]
    [Header("--------------通关配置---------------")]
    [Header("解锁植物ID")]
    public int[] unLockPlantsID;

    [Header("遇见的新僵尸ID")]
    public int[] encounteredZombiesId;

    [Space(50)]
    [Header("--------------迷雾配置---------------")]
    [Header("是否生成迷雾")]
    public bool generateFog;

    [Header("迷雾图片集")]
    public Sprite[] fogSprites;

    [Space(50)]
    [Header("-----------墓碑生成情况-----------")]
    [Header("地图墓碑信息")]
    public List<TombstoneSpawnSituation> tombstoneSituation;

    [Header("是否开启关卡中途自然生成墓碑")]
    public bool naturalTombstone;

    [Space(50)]
    [Header("--------------手推车配置---------------")]
    [Header("手推车是否可用")]
    public bool wheelBarrowUseable = true;

    [Header("手推车无冷却模式")]
    public bool wheelBarrowNoCooling;

    [Space(50)]
    [Header("--------------房屋配置---------------")]
    [Header("房屋血量")]
    public int houseHealth = 1;

    [Space(50)]
    [Header("--------------植物指挥官配置---------------")]
    [Header("初始阳光")]
    public int plantCommanderOriginSun = 50;

    [Header("植物指挥官携带卡片")]
    public List<SeedData> plantSeeds;

    [Header("--------------僵尸指挥官配置---------------")]
    [Header("是否出现僵尸指挥官")]
    public bool zombieCommanderAppear;
    [Header("僵尸指挥官携带卡片")]
    public List<SeedData> zombieSeeds;
    [Header("建筑可延伸的最大列数")]
    public int maxConstructionExtendCols;
}
