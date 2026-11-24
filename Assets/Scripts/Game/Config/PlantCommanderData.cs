using UnityEngine;

/// <summary>
/// 植物指挥官的惯用种植习惯
/// </summary>
[CreateAssetMenu(menuName = "PVZ/PlantCommanderData")]
public class PlantCommanderData : ScriptableObject
{
    [Header("初始阳光数")]
    public int originSun = 50;

    [Header("进房反击阳光数")]
    public int enterHouseDefentSun = 500;

    [Header("习惯种植范围（列索引区间，x=最小列, y=最大列）")]

    [Tooltip("生产型植物（向日葵）的种植列范围")]
    public Vector2 producePlant = new(0, 3);

    [Tooltip("攻击型植物的种植列范围")]
    public Vector2 frontAttackPlant = new(0, 6);
    public Vector2 rearAttackPlant = new(0, 6);

    [Tooltip("防御型植物的种植列范围")]
    public Vector2 defencePlant = new(3, 6);

    [Tooltip("辅助型植物的种植列范围")]
    public Vector2 assistPlant = new(0, 9);

    [Header("行动节奏")]
    [Tooltip("AI 每次行动的最小间隔（秒）")]
    public float actionDuration = 5f;
    [Tooltip("AI 移除无用植物的间隔（秒）")]
    public float updateUselessPlantDuration = 120;
    [Tooltip("AI 进房反击行动间隔（秒）")]
    public float enterHouseDefentDuration = 1f;


    public int GetMinCol(PlantType plantType) => Mathf.RoundToInt(Mathf.Min(GetRange(plantType).x, GetRange(plantType).y));
    public int GetMaxCol(PlantType plantType) => Mathf.RoundToInt(Mathf.Max(GetRange(plantType).x, GetRange(plantType).y)) + 1;

    private Vector2 GetRange(PlantType plantType)
    {
        if (PlantRules.producePlant.Contains(plantType))
            return producePlant;
        else if (PlantRules.frontAttackablePlant.Contains(plantType))
            return frontAttackPlant;
        else if (PlantRules.rearAttackablePlant.Contains(plantType))
            return rearAttackPlant;
        else if (PlantRules.defencePlant.Contains(plantType))
            return defencePlant;
        else if (PlantRules.assistPlant.Contains(plantType))
            return assistPlant;
        else
            return producePlant;
    }
}
