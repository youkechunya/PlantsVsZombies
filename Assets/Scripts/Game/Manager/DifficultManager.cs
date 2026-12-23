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
}
