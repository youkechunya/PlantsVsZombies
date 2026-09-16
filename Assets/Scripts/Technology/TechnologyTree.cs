using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TechnologyTree : MonoBehaviour
{
    private readonly Dictionary<TechnologyType, int> technologyDict = new();
    private readonly Dictionary<UnitConfig, int> unitDict = new();
    /// <summary>
    /// 该科技持有数量
    /// </summary>
    private readonly Dictionary<TechnologyType, int> technologyCount = new();

    /// <summary>
    /// 该科技是否解锁
    /// </summary>
    private readonly Dictionary<TechnologyType, bool> unlockTechnology = new();

    private readonly List<GameObject> constructionList = new();
    private List<TechnologyConfig> buildingTechnologyConfigs = new();
    private readonly List<GameObject> unitList = new();
    private List<UnitConfig> unitTechnologyConfigs = new();

    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private TrainingManager traingManager;

    [SerializeField] private GameObject buildingIcon;
    [SerializeField] private GameObject trainingIcon;

    private List<Seed> seeds = new();

    private bool lowPower;

    public void Initialized(LineupTechnologyList technologyList)
    {
        // 获取所有建筑科技
        buildingTechnologyConfigs = technologyList.construction;
        buildingTechnologyConfigs = SortTechnologies(buildingTechnologyConfigs);
        // 配置科技表
        for (int i = 0; i < buildingTechnologyConfigs.Count; i++)
        {
            // 在字典中添加该建筑
            technologyDict.Add(buildingTechnologyConfigs[i].technologyType, i);
            // 添加数量表
            technologyCount.Add(buildingTechnologyConfigs[i].technologyType, 0);
            // 判断是否解锁
            bool unlock = buildingTechnologyConfigs[i].requiredTechnology.Count == 0;
            //设置解锁情况
            unlockTechnology.Add(buildingTechnologyConfigs[i].technologyType, unlock);
            // 生成图标
            GameObject icon = Instantiate(buildingIcon, buildingManager.transform);
            icon.name = buildingTechnologyConfigs[i].name;
            icon.transform.Find("Icon").GetComponent<Image>().sprite = buildingTechnologyConfigs[i].icon;
            Technology technology = icon.GetComponent<Technology>();
            technology.cost = buildingTechnologyConfigs[i].cost;
            technology.prefab = buildingTechnologyConfigs[i].prefab;
            technology.technologyManager = buildingManager;
            technology.technologyType = buildingTechnologyConfigs[i].technologyType;
            constructionList.Add(icon);
            buildingManager.AddConstructionToList(technology);
            icon.SetActive(unlock);
        }

        unitTechnologyConfigs = technologyList.unit;
        // 配置科技表
        for (int i = 0; i < unitTechnologyConfigs.Count; i++)
        {
            // 在字典中添加该建筑
            unitDict.Add(unitTechnologyConfigs[i], i);
            // 判断是否解锁
            bool unlock = unitTechnologyConfigs[i].requiredTechnology.Count == 0;
            // 生成图标
            GameObject icon = Instantiate(trainingIcon, traingManager.transform);
            icon.name = unitTechnologyConfigs[i].name;
            icon.transform.Find("Icon").GetComponent<Image>().sprite = unitTechnologyConfigs[i].icon;
            Technology technology = icon.GetComponent<Technology>();
            technology.cost = unitTechnologyConfigs[i].cost;
            technology.prefab = unitTechnologyConfigs[i].prefab;
            technology.technologyManager = traingManager;
            unitList.Add(icon);
            traingManager.AddUnitToList(technology);
            icon.SetActive(unlock);
        }
    }

    public void InitializedSeedList(List<Seed> seeds)
    {
        this.seeds = seeds;
        foreach (var seed in seeds)
        {
            if (seed.seedData.requiredTechnology == null || seed.seedData.requiredTechnology.Count == 0)
                seed.UpdateLock(true);
            else
                seed.UpdateLock(false);
        }
    }

    public void UpdateTechnology()
    {
        foreach (var config in buildingTechnologyConfigs)
        {
            bool existAllRequire = true;
            foreach (var require in config.requiredTechnology)
            {
                if (technologyCount[require] == 0)
                {
                    existAllRequire = false;
                    break;
                }
            }
            if (existAllRequire)
                ShowTechnology(config.technologyType);
            else
                HideTechnology(config.technologyType);
        }
        foreach (var config in seeds)
        {
            bool existAllRequire = true;
            if (config.seedData.requiredTechnology == null)
                return;
            foreach (var require in config.seedData.requiredTechnology)
            {
                if (technologyCount[require] <= 0 || !unlockTechnology[require])
                {
                    existAllRequire = false;
                    break;
                }
            }
            if (existAllRequire)
                config.UpdateLock(true);
            else
                config.UpdateLock(false);
        }

        UpdateUnitTechnology();
    }

    private void UpdateUnitTechnology()
    {
        foreach (var config in unitTechnologyConfigs)
        {
            bool existAllRequire = true;
            foreach (var require in config.requiredTechnology)
            {
                if (technologyCount[require] == 0)
                {
                    existAllRequire = false;
                    break;
                }
            }
            if (existAllRequire)
                ShowUnitTechnology(config);
            else
                HideUnitTechnology(config);
        }
    }

    /// <summary>
    /// 获取科技
    /// </summary>
    /// <param name="technology"></param>
    public void ShowTechnology(TechnologyType technology)
    {
        unlockTechnology[technology] = true;
        constructionList[technologyDict[technology]].SetActive(true);
    }

    /// <summary>
    /// 损失科技
    /// </summary>
    /// <param name="technology"></param>
    public void HideTechnology(TechnologyType technology)
    {
        unlockTechnology[technology] = false;
        constructionList[technologyDict[technology]].SetActive(false);

        if (buildingManager == null)
            return;
        if (buildingManager.CurrentProcess != null)
        {
            if (buildingManager.CurrentProcess.technologyType == technology)
            {
                buildingManager.OnCancel(buildingManager.CurrentProcess);
            }
        }
    }

    public void ShowUnitTechnology(UnitConfig unitConfig)
    {
        unitList[unitDict[unitConfig]].SetActive(true);
    }

    public void HideUnitTechnology(UnitConfig unitConfig)
    {
        unitList[unitDict[unitConfig]].SetActive(false);

        if (traingManager == null)
            return;
        if (traingManager.CurrentProcess != null)
        {
            if (traingManager.CurrentProcess == unitConfig)
            {
                traingManager.OnCancel(traingManager.CurrentProcess);
            }
        }
    }

    public void AddTechnology(TechnologyType technology)
    {
        // 如果是雷达且当前数量为 0 ，获取雷达效果
        if (technology == TechnologyType.Radar && (!technologyCount.TryGetValue(technology, out int count) || count == 0))
        {
            GetRadar();
        }

        if (!technologyCount.ContainsKey(technology))
            technologyCount[technology] = 0;

        technologyCount[technology]++;
        UpdateTechnology();
    }

    public void RemoveTechnology(TechnologyType technology)
    {
        if (!technologyCount.TryGetValue(technology, out int count))
            return;

        if (count <= 0)
            return;

        // 如果是雷达且移除后数量变为 0 ，失去雷达效果
        if (technology == TechnologyType.Radar && count - 1 == 0)
        {
            LostRadar();
        }

        technologyCount[technology] = count - 1;
        UpdateTechnology();
    }

    /// <summary>
    /// 对科技配置列表进行排序，并返回排序后的列表
    /// </summary>
    public List<TechnologyConfig> SortTechnologies(List<TechnologyConfig> techList)
    {
        var result = new List<TechnologyConfig>();
        // 已处理的
        var processed = new HashSet<TechnologyType>();
        var remaining = new List<TechnologyConfig>(techList);

        // 循环处理，每次处理一层
        while (remaining.Count > 0)
        {
            // 先找出像发电厂这种可以直接建造的建筑
            List<TechnologyConfig> currentLayer = remaining.Where(tech =>
                tech.requiredTechnology == null ||
                tech.requiredTechnology.Count == 0 ||
                tech.requiredTechnology.All(req => processed.Contains(req))
            ).ToList();

            if (currentLayer.Count == 0)
            {
                // 如果有循环依赖，将剩余的按名称排序添加到末尾
                remaining = remaining.OrderBy(t => t.name).ToList();
                result.AddRange(remaining);
                break;
            }

            // 对当前层的科技按名称首字母排序
            currentLayer = currentLayer.OrderBy(t => t.name).ToList();

            // 添加到结果列表
            result.AddRange(currentLayer);

            // 标记为已处理
            foreach (var tech in currentLayer)
            {
                processed.Add(tech.technologyType);
                remaining.Remove(tech);
            }
        }

        return result;
    }

    public void GetRadar()
    {
        PowerManager.Instance.UpdateRadarExist(true);
    }

    public void LostRadar()
    {
        PowerManager.Instance.UpdateRadarExist(false);
    }

    public void LowPower()
    {
        if (lowPower)
            return;
        lowPower = true;
        foreach (var tech in buildingTechnologyConfigs)
        {
            if (tech.needPower)
            {
                unlockTechnology[tech.technologyType] = false;
            }
        }
        UpdateTechnology();
    }

    public void Power()
    {
        if (!lowPower)
            return;
        lowPower = false;
        foreach (var tech in buildingTechnologyConfigs)
        {
            if (tech.needPower && technologyCount[tech.technologyType] > 0)
            {
                unlockTechnology[tech.technologyType] = true;
            }
        }
        UpdateTechnology();
    }
}
