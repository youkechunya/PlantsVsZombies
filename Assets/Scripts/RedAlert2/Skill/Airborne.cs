using UnityEngine;
using UnityEngine.UI;

public class Airborne : BaseSkill
{
    [SerializeField] private GameObject defaultParachSeed;
    private GameObject seedRoot;

    [SerializeField] private SeedData[] seedDatas;

    protected override void Awake()
    {
        base.Awake();
        seedRoot = LevelManager.Instance.seedRoot;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        AudioManager.Instance.adjutant.PlaySound("selecttarget");
    }

    protected override void SkillAction()
    {
        for (int i = 0; i < 5; i++)
        {
            int random = Random.Range(0, seedDatas.Length);
            InitialParachSeed(seedDatas[random], 1);
        }
    }

    public GameObject InitialParachSeed(SeedData seedData, int rank)
    {
        GameObject seed = Instantiate(defaultParachSeed, seedRoot.transform);
        seed.transform.Find("Background").GetComponent<Image>().sprite = seedData.background;
        seed.transform.Find("Icon").GetComponent<Image>().sprite = seedData.icon;
        seed.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
        ParachSeed parachSeed = seed.GetComponent<ParachSeed>();
        parachSeed.plant = seedData.plant;
        parachSeed.originRank = rank;
        parachSeed.seedChooseName = seedData.plant.name.Replace("(Clone)", "");
        parachSeed.LevelConfig = LevelManager.Instance.levelConfig;
        return seed;
    }
}
