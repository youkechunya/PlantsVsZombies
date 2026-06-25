using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "NewLevelConfig", menuName = "PVZ/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [System.Serializable]
    public class OriginPlant
    {
        public Vector3Int position;
        public GameObject plant;
        public int originVeterancy;
        public SeedData seed;
    }

    [System.Serializable]
    public class ReforcementPlants
    {
        public int wave;
        public List<OriginPlant> plants;
        public string[] adjutantText;
    }

    [Header("关卡类型")]
    public LevelType type;

    [Header("关卡ID")]
    public int levelID;

    [Header("关卡名称")]
    public string levelName;

    [Header("地图")]
    public MapType mapType;

    [Header("可否选卡")]
    public bool selectable = true;

    [Header("锁卡槽")]
    public int[] originSeedID;

    [Header("是否生成箱子")]
    public bool spawnCrate = true;

    [Header("每个箱子生成的时间间隔")]
    public float spawnCrateDuration = 150;

    [Header("解锁植物ID")]
    public int[] unLockPlantsID;

    [Header("遇见的新僵尸ID")]
    public int[] encounteredZombiesId;

    [Header("背景音乐")]
    public AudioClip[] bgm;

    [Header("总波数")]
    public int totalWave;

    [Header("旗帜波数")]
    public int flagWave;

    [Header("僵尸移速倍率")]
    public float zombieSpeedMagnification = 0.2f;

    [Header("植物冷却倍率")]
    public float cooldownMagnification = 1f;

    [Header("出怪倍率")]
    public float spawnMagnification = 1;

    [Header("保护波数（即不受出怪倍率影响的波数）")]
    public int protectWaveNumber = 5;

    [Header("本关僵尸列表")]
    public List<ZombieData> zombieList;

    [Header("墓碑生成情况")]
    public int[] tombstoneData = new int[9];

    [Header("本关Boss")]
    public List<GameObject> bossList;

    [Header("初始植物【(0，0)为左下第一格】")]
    public List<OriginPlant> originPlants;

    [Header("传送带种子")]
    public List<DisposableSeedWithWeight> conveyorBeltPlants;

    [Header("传送带种子生成时间")]
    public float conveyorBeltSeedSpawnDuration = 4;

    [Header("一次性种子")]
    public List<DisposableSeedWithWeight> disposableSeeds;

    [Header("一次性种子生成时间")]
    public float disposableSeedSpawnDuration = 60;

    [Header("关卡氛围灯")]
    public Color lightColor = new(1, 1, 1, 1);

    [Header("关卡初始阳光")]
    public int originSun = 50;

    [Header("植物初始星级")]
    public int originPlantRank = 1;

    [Header("僵尸初始星级")]
    public int originZombieRank = 1;

    [Header("是否生成迷雾")]
    public bool generateFog;

    [Header("迷雾图片集")]
    public Sprite[] fogSprites;

    [Header("迷雾范围")]
    public Vector2Int fogXRange;
    public Vector2Int fogYRange;

    [Header("增援植物【(0，0)为左下第一格】")]
    public List<ReforcementPlants> reinforcementPlants;

    [Header("手推车无冷却模式")]
    public bool wheelBarrowNoCooling;

    [Header("是否生成小推车")]
    public bool hasLawnMover = true;

    public LevelConfig Clone()
    {
        LevelConfig clone = CreateInstance<LevelConfig>();

        clone.type = this.type;
        clone.levelID = this.levelID;
        clone.levelName = this.levelName;
        clone.mapType = this.mapType;
        clone.selectable = this.selectable;
        clone.spawnCrate = this.spawnCrate;
        clone.spawnCrateDuration = this.spawnCrateDuration;
        clone.unLockPlantsID = this.unLockPlantsID;
        clone.encounteredZombiesId = this.encounteredZombiesId;
        clone.bgm = this.bgm;
        clone.totalWave = this.totalWave;
        clone.flagWave = this.flagWave;
        clone.zombieSpeedMagnification = this.zombieSpeedMagnification;
        clone.cooldownMagnification = this.cooldownMagnification;
        clone.spawnMagnification = this.spawnMagnification;
        clone.protectWaveNumber = this.protectWaveNumber;
        clone.zombieList = new List<ZombieData>(this.zombieList);
        clone.tombstoneData = (int[])this.tombstoneData.Clone();
        clone.bossList = new List<GameObject>(this.bossList);
        clone.originPlants = new List<OriginPlant>(this.originPlants);
        clone.conveyorBeltPlants = new List<DisposableSeedWithWeight>(this.conveyorBeltPlants);
        clone.disposableSeeds = new List<DisposableSeedWithWeight>(this.disposableSeeds);
        clone.disposableSeedSpawnDuration = this.disposableSeedSpawnDuration;
        clone.lightColor = this.lightColor;
        clone.originSun = this.originSun;
        clone.originPlantRank = this.originPlantRank;
        clone.originZombieRank = this.originZombieRank;
        clone.generateFog = this.generateFog;
        clone.fogSprites = this.fogSprites;
        clone.fogXRange = this.fogXRange;
        clone.fogYRange = this.fogYRange;
        clone.reinforcementPlants = this.reinforcementPlants;
        clone.wheelBarrowNoCooling = this.wheelBarrowNoCooling;
        clone.hasLawnMover = this.hasLawnMover;

        return clone;
    }
}
