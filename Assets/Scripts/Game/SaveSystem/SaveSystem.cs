using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(100)] // 延迟执行
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance {  get; private set; }

    private string savePath;

    private const string saveFileName = "playerData";

    private DirectoryInfo directoryInfo;

    public SaveData saveData = new();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        savePath = Application.persistentDataPath;
        directoryInfo = new DirectoryInfo(savePath);
    }

    private void Start()
    {
        LoadData();
    }

    public void SaveProgressImmediately()
    {
        SaveData();
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    private void OnDestroy()
    {
        SaveData();
    }

    private void SaveData()
    {
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }

        saveData.bgmVolume = AudioManager.Instance.BGMVolume;
        saveData.sfxVolume = AudioManager.Instance.SFXVolume;
        saveData.timeState = PauseManager.Instance.lastState;
        saveData.unlockPlant = GlobalManager.Instance.unlockPlant;
        saveData.encounteredZombie = GlobalManager.Instance.encounteredZombie;
        saveData.unlockAdvantageLevel = GlobalManager.Instance.unlockAdvantageLevel;
        saveData.unLockWheelBarrow = GlobalManager.Instance.unLockWheelBarrow;

        saveData.advantureCompleted = GlobalManager.Instance.advantureCompleted;
        saveData.miniGameCompleted = GlobalManager.Instance.miniGameCompleted;
        saveData.challengeCompleted = GlobalManager.Instance.challengeCompleted;
        saveData.campaignCompleted = GlobalManager.Instance.campaignCompleted;

        saveData.lastSelectedCards = GlobalManager.Instance.lastSeedChoosed;
        saveData.difficult = DifficultManager.currentDifficult;

        saveData.fullScreen = GlobalManager.Instance.fullScreen;
        saveData.autoCollect = GlobalManager.Instance.autoCollect;
        saveData.naturalGenerateCrate = GlobalManager.Instance.naturalGenerateCrate;

        saveData.survivalHighestFlags = GlobalManager.Instance.survivalHighestFlags;

        string data = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(Path.Combine(directoryInfo.FullName, saveFileName + ".json"), data);
    }

    private void LoadData()
    {
        string info = Path.Combine(directoryInfo.FullName, saveFileName + ".json");
        if (!File.Exists(info))
            return;

        string data = File.ReadAllText(info);
        saveData = JsonUtility.FromJson<SaveData>(data);
        if (saveData.advantureCompleted != null)
        {
            // 加载冒险进度
            for (int i = 0; i < saveData.advantureCompleted.Length; i++)
            {
                GlobalManager.Instance.advantureCompleted[i] = saveData.advantureCompleted[i];
            }
        }
        if (saveData.miniGameCompleted != null)
        {
            // 加载迷你游戏进度
            for (int i = 0; i < saveData.miniGameCompleted.Length; i++)
            {
                GlobalManager.Instance.miniGameCompleted[i] = saveData.miniGameCompleted[i];
            }
        }
        if (saveData.challengeCompleted != null)
        {
            // 加载挑战模式进度
            for (int i = 0; i < saveData.challengeCompleted.Length; i++)
            {
                GlobalManager.Instance.challengeCompleted[i] = saveData.challengeCompleted[i];
            }
        }
        if (saveData.campaignCompleted != null)
        {
            // 加载战役进度
            for (int i = 0; i < saveData.campaignCompleted.Length; i++)
            {
                GlobalManager.Instance.campaignCompleted[i] = saveData.campaignCompleted[i];
            }
        }
        if (saveData.unlockPlant != null)
        {
            // 加载解锁植物进度
            for (int i = 0; i < saveData.unlockPlant.Length; i++)
            {
                GlobalManager.Instance.unlockPlant[i] = saveData.unlockPlant[i];
            }
        }
        if (saveData.encounteredZombie != null)
        {
            // 加载遇见的僵尸进度
            int count = Mathf.Min(saveData.encounteredZombie.Length, GlobalManager.Instance.encounteredZombie.Length);
            for (int i = 0; i < count; i++)
                GlobalManager.Instance.encounteredZombie[i] = saveData.encounteredZombie[i];
        }
        // 加载冒险关卡解锁进度
        foreach (var completed in GlobalManager.Instance.advantureCompleted)
        {
            if (completed)
            {
                GlobalManager.Instance.unlockAdvantageLevel++;
            }
        }
        // 加载音乐音量
        AudioManager.Instance.BGMVolume = saveData.bgmVolume;
        // 加载音效音量
        AudioManager.Instance.SFXVolume = saveData.sfxVolume;
        // 加载游戏速度
        PauseManager.Instance.CurrentState = saveData.timeState;
        // 加载手推车解锁进度
        GlobalManager.Instance.unLockWheelBarrow = saveData.unLockWheelBarrow;
        // 加载难度
        DifficultManager.ChangeDifficult(saveData.difficult);
        // 加载最后一次选卡记录
        GlobalManager.Instance.lastSeedChoosed = saveData.lastSelectedCards;
        // 加载全屏设置
        GlobalManager.Instance.fullScreen = saveData.fullScreen;
        // 加载自动收集
        GlobalManager.Instance.autoCollect = saveData.autoCollect;
        // 加载箱子生成设定
        GlobalManager.Instance.naturalGenerateCrate = saveData.naturalGenerateCrate;
        if (saveData.survivalHighestFlags != null)
        {
            for (int i = 0; i < saveData.survivalHighestFlags.Length
                            && i < GlobalManager.Instance.survivalHighestFlags.Length; i++)
            {
                GlobalManager.Instance.survivalHighestFlags[i] = saveData.survivalHighestFlags[i];
            }
        }
        if (!Application.isMobilePlatform)
        {
            Screen.SetResolution(1536, 864, saveData.fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }
    }
}
