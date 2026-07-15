using System;
using System.IO;
using TMPro;
using UnityEngine;

public class ProductionErrorHandler : MonoBehaviour
{
    [SerializeField] private GameObject errorPopupPrefab;

    private readonly string savePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private const string saveFolder = "YouKeChunYa\\PlantsVsZombies";
    private const string errorFileName = "error.log";

    private string fullPath;
    private bool isRestarting = false;

    private void Start()
    {
        // 初始化路径
        fullPath = Path.Combine(savePath, saveFolder, errorFileName);

        // 确保目录存在
        EnsureDirectoryExists();

        // 订阅日志事件
        Application.logMessageReceived += OnProductionError;
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= OnProductionError;
    }

    private void EnsureDirectoryExists()
    {
        try
        {
            string directoryPath = Path.Combine(savePath, saveFolder);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"创建日志目录失败: {e.Message}");
        }
    }

    private void OnProductionError(string logString, string stackTrace, LogType type)
    {
        if (isRestarting) return;

        if (type == LogType.Error || type == LogType.Exception)
        {
            isRestarting = true;

            // 保存错误日志
            SaveErrorLog(logString, stackTrace);

            // 显示错误弹窗
            ShowErrorPopup();

            // 延迟重启
            Invoke(nameof(RestartGame), 10f);
        }
    }

    private void SaveErrorLog(string logString, string stackTrace)
    {
        try
        {
            // 确保目录存在
            EnsureDirectoryExists();

            // 添加时间戳
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logContent = $"[{timestamp}]\n错误: {logString}\n堆栈: {stackTrace}\n{new string('-', 80)}\n";

            // 写入文件
            File.AppendAllText(fullPath, logContent);
        }
        catch (Exception e)
        {
            Debug.LogError($"保存错误日志失败: {e.Message}");

            // 尝试保存到临时目录
            try
            {
                string tempPath = Path.GetTempPath();
                string tempFile = Path.Combine(tempPath, "PvZ_Error.log");
                File.WriteAllText(tempFile, $"{logString}\n{stackTrace}");
            }
            catch { }
        }
    }

    private void ShowErrorPopup()
    {
        try
        {
            TMP_Text textComponent = errorPopupPrefab.GetComponentInChildren<TMP_Text>();
            if (textComponent != null)
            {
                textComponent.text = "不好意思~当你看到这条消息的时候" +
                                    "说明游戏出bug啦~" +
                                    "请在群里反馈吧~" +
                                    "注意：记得把日志发给我~" +
                                    $"日志路径: {fullPath}";
            }
            errorPopupPrefab.SetActive(true);
        }
        catch (Exception e)
        {
            Debug.LogError($"显示错误弹窗失败: {e.Message}");
        }
    }

    private void RestartGame()
    {
        if (errorPopupPrefab != null)
            errorPopupPrefab.SetActive(false);

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}