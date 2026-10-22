using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ConveyorBelt : MonoBehaviour
{
    private List<DisposableSeedWithWeight> seeds;
    [SerializeField] private GameObject defaultSeed;

    private readonly float speed = 100f;

    [SerializeField] private GameObject[] seedInConveyorBelt;
    public float baseCardSpawnDuration = 4f;
    private float nextCardDuration = 4f;

    [SerializeField] private GameObject root;

    [SerializeField] private RectTransform belt1;
    [SerializeField] private RectTransform belt2;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get => levelConfig;
        set
        {
            levelConfig = value;
            baseCardSpawnDuration = LevelConfig.conveyorBeltSeedSpawnDuration;
        }
    }

    private void OnEnable()
    {
        seeds = LevelManager.Instance.levelConfig.conveyorBeltPlants;
    }

    private void Update()
    {
        SpawnSeed();
        belt1.anchoredPosition += speed * Time.deltaTime * Vector2.left;
        belt2.anchoredPosition += speed * Time.deltaTime * Vector2.left;

        CheckAndResetBelt(belt1, belt2);
        CheckAndResetBelt(belt2, belt1);
    }

    private void CheckAndResetBelt(RectTransform current, RectTransform other)
    {
        // 如果当前传送带完全移出左侧（超出遮罩范围）
        if (current.anchoredPosition.x <= -750)
        {
            // 重置到另一个传送带的右侧
            current.anchoredPosition = new Vector2(
                other.anchoredPosition.x + 750,
                current.anchoredPosition.y
            );
            current.SetSiblingIndex(0);
        }
    }

    private void SpawnSeed()
    {
        if (seedInConveyorBelt.Length > 15)
            return;

        // 更新计时器
        if (nextCardDuration > 0)
        {
            nextCardDuration -= Time.deltaTime;
            return;  // 还没到时间，不生成卡片
        }

        InitialSeed(GetWeightedSeedData());

        seedInConveyorBelt = GameObject.FindGameObjectsWithTag("ConveyorbeltSeed");
        if (seedInConveyorBelt.Length <= 4)
            nextCardDuration = baseCardSpawnDuration;
        else if (seedInConveyorBelt.Length <= 6)
            nextCardDuration = baseCardSpawnDuration + baseCardSpawnDuration * 0.1f;
        else if (seedInConveyorBelt.Length <= 8)
            nextCardDuration = baseCardSpawnDuration + baseCardSpawnDuration * 0.25f;
        else if (seedInConveyorBelt.Length <= 15)
            nextCardDuration = 10;

    }


    private SeedData GetWeightedSeedData()
    {
        // 获取当前可选取植物的权重
        List<int> weights = seeds.Select(z => z.weight).ToList();
        // 获取权重合
        int sumWeight = weights.Sum();
        // 随机抽取一个数然后根据这个数落在哪个权重区来选取植物
        int random = Random.Range(0, sumWeight);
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

    private GameObject InitialSeed(SeedData seedData)
    {
        GameObject seed = Instantiate(defaultSeed, root.transform);
        seed.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        seed.GetComponent<RectTransform>().anchoredPosition = new Vector2(450, 0f);
        ConveyorbeltSeed disposableSeed = seed.GetComponent<ConveyorbeltSeed>();
        disposableSeed.unit = seedData.prefab;
        disposableSeed.originRank = levelConfig.originPlantRank;
        disposableSeed.SeedChooseName = seedData.prefab.name.Replace("(Clone)", "");
        disposableSeed.LevelConfig = LevelConfig;
        return seed;
    }
}
