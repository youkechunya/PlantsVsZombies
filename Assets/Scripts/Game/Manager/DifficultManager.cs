using System.Collections.Generic;
using UnityEngine;

public class DifficultManager : MonoBehaviour
{
    public static DifficultManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    static DifficultManager()
    {
        ChangeDifficult(1);
    }

    public static int currentDifficult = 1;

    [SerializeField] private List<DifficultConfig> difficultConfigs = new();
    [SerializeField] private List<PlantCommanderData> plantCommanderDatas = new();
    [SerializeField] private List<ZombieCommanderData> zombieCommanderDatas = new();

    public static void ChangeDifficult(int value)
    {
        currentDifficult = value;
    }

    public DifficultConfig GetCurrentDifficultConfig()
    {
        if (difficultConfigs == null || difficultConfigs.Count == 0)
            return null;

        int index = currentDifficult - 1;

        if (LevelManager.Instance != null && LevelManager.Instance.levelConfig != null)
        {
            if (LevelManager.Instance.levelConfig.gameFaction == GameFaction.Plant)
                index = currentDifficult - 1;
            else
                index = 0;
        }
        return difficultConfigs[Mathf.Clamp(index, 0, difficultConfigs.Count - 1)];
    }

    public PlantCommanderData GetPlantCommanderDatas()
    {
        if (plantCommanderDatas == null || plantCommanderDatas.Count == 0)
            return null;

        int index = currentDifficult - 1;

        if (LevelManager.Instance != null && LevelManager.Instance.levelConfig != null)
        {
            if (LevelManager.Instance.levelConfig.gameFaction == GameFaction.Zombie)
                index = currentDifficult - 1;
            else
                index = 0;
        }

        return plantCommanderDatas[Mathf.Clamp(index, 0, plantCommanderDatas.Count - 1)];
    }

    public ZombieCommanderData GetZombieCommanderData()
    {
        if (zombieCommanderDatas == null || zombieCommanderDatas.Count == 0)
            return null;

        int index = currentDifficult - 1;

        if (LevelManager.Instance != null && LevelManager.Instance.levelConfig != null)
        {
            if (LevelManager.Instance.levelConfig.gameFaction == GameFaction.Plant)
                index = currentDifficult - 1;
            else
                index = 0;
        }

        return zombieCommanderDatas[Mathf.Clamp(index, 0, zombieCommanderDatas.Count - 1)];
    }

    /// <summary>
    /// 计算当前波的僵尸初始等级
    /// </summary>
    /// <param name="currentWave">当前波</param>
    /// <param name="totalWave">总波</param>
    /// <param name="currentRank">当前僵尸的初始等级</param>
    /// <returns></returns>
    public static int CalculateZombieSpawnerOriginRank(int currentWave, int totalWave, int currentRank)
    {
        int resultRank = currentRank;
        switch (currentDifficult)
        {
            // 休闲
            case 1:
                break;
            // 普通
            case 2:
                if (currentWave >= totalWave * 3 / 4)
                    if (resultRank < 2)
                        resultRank = 2;
                break;
            // 困难
            case 3:
                if (currentWave == totalWave)
                    resultRank = 3;
                if (currentWave >= totalWave / 2)
                    if (resultRank < 2)
                        resultRank = 2;
                break;
            // 噩梦
            case 4:
                if (currentWave == totalWave)
                    resultRank = 3;
                if (currentWave >= totalWave * 3 / 4)
                    if (resultRank < 2)
                        resultRank = 2;
                break;
            // 终结
            case 5:
                if (currentWave >= totalWave / 4)
                    if (resultRank < 2)
                        resultRank = 2;
                if (currentWave >= totalWave * 3 / 4)
                    resultRank = 3;
                break;
        }
        return resultRank;
    }

    /// <summary>
    /// 仅用于显示：按玩家在设置里选的难度取，不受僵尸模式固定用休闲的影响
    /// </summary>
    public DifficultConfig GetDisplayDifficultConfig()
    {
        if (difficultConfigs == null || difficultConfigs.Count == 0)
            return null;

        int index = Mathf.Clamp(currentDifficult - 1, 0, difficultConfigs.Count - 1);
        return difficultConfigs[index];
    }

    /// <summary>
    /// 无尽模式：按轮数计算僵尸的初始星级
    /// </summary>
    public static int CalculateEndlessZombieOriginRank(int round, int currentRank)
    {
        int resultRank = currentRank;
        int veteranRound, eliteRound;

        switch (currentDifficult)
        {
            // 休闲
            case 1:
                veteranRound = 15; eliteRound = 30;
                break;
            // 普通
            case 2:
                veteranRound = 10; eliteRound = 20;
                break;
            // 困难
            case 3:
                veteranRound = 7; eliteRound = 18;
                break;
            // 噩梦
            case 4:
                veteranRound = 5; eliteRound = 10;
                break;
            // 终结
            case 5:
                veteranRound = 3; eliteRound = 7;
                break;
            default:
                return resultRank;
        }

        if (round >= eliteRound)
            resultRank = Mathf.Max(resultRank, 3);
        else if (round >= veteranRound)
            resultRank = Mathf.Max(resultRank, 2);

        return resultRank;
    }
}
