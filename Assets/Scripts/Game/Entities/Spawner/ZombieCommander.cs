using System.Collections.Generic;
using UnityEngine;

public class ZombieCommander : MonoBehaviour
{
    public int brain;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;
            zombieSeed = levelConfig.zombieSeeds;

            cooldown.Clear();
            currentCooldown.Clear();
            int maxConsume = 0;
            for (int i = 0; i < zombieSeed.Count; i++)
            {
                cooldown.Add(zombieSeed[i].cooldown);
                currentCooldown.Add(0);
                if (zombieSeed[i].objectType == PlantCategory.Produce)
                    produceSeedIndex = i;
                if (zombieSeed[i].cost > maxConsume)
                    maxConsume = zombieSeed[i].cost;
            }

            commanderData = LevelManager.Instance.difficultZombieCommanderDatas[DifficultManager.currentDifficult - 1];
            brain = 50;
            placeDuration = commanderData.actionDuration;
            lowBrainThreshold = maxConsume;
        }
    }

    private ZombieCommanderData commanderData;

    /// <summary>
    /// 可放置的僵尸卡片
    /// </summary>
    private List<SeedData> zombieSeed;
    /// <summary>
    /// 可放置僵尸的冷却
    /// </summary>
    private readonly List<float> cooldown = new();
    /// <summary>
    /// 当前冷却列表
    /// </summary>
    [SerializeField] private List<float> currentCooldown = new();

    /// <summary>
    /// 行动频率
    /// </summary>
    private float placeDuration;
    [SerializeField] private float nextPlaceTimeRemain;

    /// <summary>
    /// 生产型卡片在 seed 列表中的索引
    /// </summary>
    private int produceSeedIndex = -1;

    /// <summary>
    /// 产能低于这个值就优先补生产者墓碑
    /// </summary>
    private int lowBrainThreshold = 100;

    private int producePlantCount = 0;

    private void Update()
    {
        if (LevelManager.Instance.PlantCommanderDie || !LevelRecorder.Instance.startGame)
            return;

        UpdateCooldown();

    }

    private void UpdateCooldown()
    {
        for (int i = 0; i < currentCooldown.Count; i++)
        {
            if (currentCooldown[i] > 0)
                currentCooldown[i] -= Time.deltaTime;
        }
    }

    private bool IsOnCooldown(int seedIndex)
        => currentCooldown[seedIndex] > 0f;

    private bool CanAfford(int seedIndex)
        => brain >= zombieSeed[seedIndex].cost;

    private bool IsCardUsable(int seedIndex)
        => !IsOnCooldown(seedIndex) && CanAfford(seedIndex);

    
}
