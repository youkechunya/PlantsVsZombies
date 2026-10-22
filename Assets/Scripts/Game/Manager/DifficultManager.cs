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

    /// <summary>
    /// 初始阳光倍率
    /// </summary>
    public static float OriginSunMagnification { get; private set; }
    /// <summary>
    /// 僵尸级别上限倍率
    /// </summary>
    public static float LevelCapMagnification { get; private set; }
    /// <summary>
    /// 手推车冷却时间
    /// </summary>
    public static float WheelbarrowCooldown { get; private set; }
    /// <summary>
    /// 旗帜数量倍率
    /// </summary>
    public static float FlagMagnification { get; private set; }
    /// <summary>
    /// 难度名称
    /// </summary>
    public static string DifficultName { get; private set; }
    /// <summary>
    /// 颜色
    /// </summary>
    public static Color Color { get; private set; }

    public static void ChangeDifficult(int value)
    {
        switch (value)
        {
            case 1:
                DifficultName = "休闲";
                OriginSunMagnification = 10;
                LevelCapMagnification = 0.8f;
                WheelbarrowCooldown = 0f;
                Color = Color.green;
                break;
            case 2:
                DifficultName = "普通";
                OriginSunMagnification = 5;
                LevelCapMagnification = 1f;
                WheelbarrowCooldown = 5f;
                Color = Color.grey;
                break;
            case 3:
                DifficultName = "困难";
                OriginSunMagnification = 3;
                LevelCapMagnification = 1.15f;
                WheelbarrowCooldown = 10f;
                Color = Color.blue;
                break;
            case 4:
                DifficultName = "噩梦";
                OriginSunMagnification = 2;
                LevelCapMagnification = 1.3f;
                WheelbarrowCooldown = 5f;
                Color = Color.red;
                break;
            case 5:
                DifficultName = "终结";
                OriginSunMagnification = 1;
                LevelCapMagnification = 1.5f;
                WheelbarrowCooldown = 3f;
                Color = Color.red + Color.blue;
                break;
        }
        currentDifficult = value;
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
}
