using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TechnologyTree : MonoBehaviour
{
    private readonly Dictionary<TechnologyType, int> technologyDict = new();

    private readonly Dictionary<TechnologyType, bool> unlockTechnology = new();

    private List<GameObject> constructionList = new();
    private List<TechnologyConfig> technologyConfigs = new();

    private List<TechnologyType> existTechnology = new();

    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private TrainingManager traingManager;

    [SerializeField] private GameObject icon;

    public void Initialized(LineupTechnologyList technologyList)
    {
        technologyConfigs = technologyList.construction;
        technologyConfigs = SortTechnologies(technologyConfigs);
        for (int i = 0; i < technologyConfigs.Count; i++)
        {
            technologyDict.Add(technologyConfigs[i].technologyType, i);
            bool unlock = technologyConfigs[i].requiredTechnology.Count == 0;
            unlockTechnology.Add(technologyConfigs[i].technologyType, unlock);
            GameObject icon = Instantiate(this.icon, buildingManager.transform);
            icon.name = technologyConfigs[i].name;
            icon.transform.Find("Icon").GetComponent<Image>().sprite = technologyConfigs[i].icon;
            Technology technology = icon.GetComponent<Technology>();
            technology.cost = technologyConfigs[i].cost;
            technology.prefab = technologyConfigs[i].prefab;
            technology.technologyManager = buildingManager;
            this.constructionList.Add(icon);
            buildingManager.AddConstructionToList(technology);
            icon.SetActive(unlock);
        }
    }

    public void UpdateTechnology(TechnologyType technology)
    {
        if (existTechnology.Contains(technology))
            return;

        existTechnology.Add(technology);
        foreach (var config in technologyConfigs)
        {
            bool existAllRequire = true;
            foreach (var require in config.requiredTechnology)
            {
                if (!existTechnology.Contains(require))
                {
                    existAllRequire = false;
                    break;
                }
            }
            if (existAllRequire)
                AddTechnology(config.technologyType);
        }
    }

    /// <summary>
    /// 获取科技
    /// </summary>
    /// <param name="technology"></param>
    public void AddTechnology(TechnologyType technology)
    {
        unlockTechnology[technology] = true;
        constructionList[technologyDict[technology]].SetActive(true);
    }

    /// <summary>
    /// 损失科技
    /// </summary>
    /// <param name="technology"></param>
    public void RemoveTechnology(TechnologyType technology)
    {
        unlockTechnology[technology] = false;
        constructionList[technologyDict[technology]].SetActive(false);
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
}
