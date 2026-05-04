using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public class LevelEditor : MonoBehaviour
{
    public static LevelEditor Instance { get; private set; }

    private readonly string savePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private const string saveFolder = "YouKeChunYa\\PlantsVsZombies";
    private const string saveFileName = "levelData";

    private DirectoryInfo directoryInfo;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        directoryInfo = new DirectoryInfo(Path.Combine(savePath, saveFolder));
    }

    public void GenerateConfigFromLevel(LevelConfig sourceConfig)
    {
        if (sourceConfig == null) return;

        string folderPath = Path.Combine(directoryInfo.FullName, saveFileName + sourceConfig.levelID);

        if (Directory.Exists(folderPath))
            return;

        Directory.CreateDirectory(folderPath);

        // 创建配置副本
        LevelConfig newConfig = sourceConfig.Clone();

        // 使用 JSON 保存
        string jsonPath = Path.Combine(folderPath, $"Level_{sourceConfig.levelID}.json");
        string jsonData = JsonUtility.ToJson(newConfig, true);
        File.WriteAllText(jsonPath, jsonData);
    }

    public LevelConfig GetLevelConfig(int id)
    {
        string jsonPath = Path.Combine(directoryInfo.FullName, saveFileName + id, $"Level_{id}.json");

        if (!File.Exists(jsonPath))
            return null;

        string jsonData = File.ReadAllText(jsonPath);
        LevelConfig config = ScriptableObject.CreateInstance<LevelConfig>();
        JsonUtility.FromJsonOverwrite(jsonData, config);

        return config;
    }

    public bool ExistFile(int id)
    {
        string path = Path.Combine(directoryInfo.FullName, saveFileName + id);
        return Directory.Exists(path);
    }
}
