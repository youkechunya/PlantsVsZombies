using UnityEngine;

/// <summary>
/// 僵尸指挥官的惯用习惯
/// </summary>
[CreateAssetMenu(menuName = "PVZ/ZombieCommanderData")]
public class ZombieCommanderData : ScriptableObject
{
    [Header("初始大脑数")]
    public int originBrain = 50;

    [Header("行动节奏")]
    [Tooltip("AI 每次行动的最小间隔（秒）")]
    public float actionDuration = 5f;

}
