using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(100)] // 延迟执行
public class SaveSystem : MonoBehaviour
{
    private readonly string savePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    private const string saveFolder = "YouKeChunYa\\PlantsVsZombies";

    private const string saveFileName = "playerData";

    private DirectoryInfo directoryInfo;

    public SaveData saveData = new();

    private void Awake()
    {
        directoryInfo = new DirectoryInfo(Path.Combine(savePath, saveFolder));
    }

    private void OnEnable()
    {
        string info = Path.Combine(directoryInfo.FullName, saveFileName + ".json");
        if (File.Exists(info))
        {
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
                for (int i = 0; i < saveData.encounteredZombie.Length; i++)
                {
                    GlobalManager.Instance.encounteredZombie[i] = saveData.encounteredZombie[i];
                }
            }
            // 加载当前最后冒险关卡进度
            AdvantageBoard.AdventureLevel = saveData.advantureLevel;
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
        }
    }

    private void OnDisable()
    {
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }

        saveData.advantureLevel = AdvantageBoard.AdventureLevel;
        saveData.bgmVolume = AudioManager.Instance.BGMVolume;
        saveData.sfxVolume = AudioManager.Instance.SFXVolume;
        saveData.timeState = PauseManager.Instance.lastState;
        saveData.unlockPlant = GlobalManager.Instance.unlockPlant;
        saveData.encounteredZombie = GlobalManager.Instance.encounteredZombie;
        saveData.unLockWheelBarrow = GlobalManager.Instance.unLockWheelBarrow;
        saveData.advantureCompleted = GlobalManager.Instance.advantureCompleted;
        saveData.miniGameCompleted = GlobalManager.Instance.miniGameCompleted;
        saveData.difficult = DifficultManager.currentDifficult;
        saveData.lastSelectedCards = GlobalManager.Instance.lastSeedChoosed;

        string data = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(Path.Combine(directoryInfo.FullName, saveFileName + ".json"), data);
    }
}
