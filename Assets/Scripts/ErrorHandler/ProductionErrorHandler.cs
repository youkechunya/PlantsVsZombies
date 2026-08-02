using System;
using System.IO;
using TMPro;
using UnityEngine;
using System.Text;
using System.Diagnostics;
using System.Reflection;

public class ProductionErrorHandler : MonoBehaviour
{
    [SerializeField] private GameObject errorPopupPrefab;
    [SerializeField] private TMP_Text errorText; // 错误弹窗的文本组件

    private readonly string savePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private const string saveFolder = "YouKeChunYa\\PlantsVsZombiesRA";
    private const string errorFileName = "error.log";

    private string fullPath;
    private bool isRestarting = false;
    private bool hasError = false;

    private void Start()
    {
        // 初始化路径
        fullPath = Path.Combine(savePath, saveFolder, errorFileName);

        // 确保目录存在
        EnsureDirectoryExists();

        // 设置堆栈跟踪类型为完整
        Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.Full);
        Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.Full);

        // 订阅日志事件（只订阅主线程的，避免重复）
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
            UnityEngine.Debug.LogError($"创建日志目录失败: {e.Message}");
        }
    }

    private void OnProductionError(string logString, string stackTrace, LogType type)
    {
        // 防止重复处理
        if (isRestarting || hasError) return;

        if (type == LogType.Error || type == LogType.Exception)
        {
            hasError = true;
            isRestarting = true;

            // 保存错误日志（只保存一次）
            SaveErrorLog(logString, stackTrace, type);

            // 显示错误弹窗
            ShowPopup();
        }
    }

    private void ShowPopup()
    {
        GameEvents.OnGamePause();
        errorPopupPrefab.SetActive(true);
    }

    /// <summary>
    /// 用户点击关闭按钮时调用（如果不想重启）
    /// </summary>
    public void OnCloseButtonClick()
    {
        if (errorPopupPrefab != null)
            errorPopupPrefab.SetActive(false);

        // 重置状态，允许继续游戏
        isRestarting = false;
        hasError = false;
    }

    /// <summary>
    /// 获取当前调用堆栈，并尝试定位到具体的脚本和行号
    /// </summary>
    private string GetDetailedStackTrace()
    {
        StringBuilder sb = new();
        sb.AppendLine("【详细堆栈信息】");

        try
        {
            StackTrace stackTrace = new(true);
            StackFrame[] frames = stackTrace.GetFrames();

            if (frames != null && frames.Length > 0)
            {
                int startFrame = Math.Min(3, frames.Length);

                for (int i = startFrame; i < frames.Length; i++)
                {
                    StackFrame frame = frames[i];
                    if (frame == null) continue;

                    MethodBase method = frame.GetMethod();
                    if (method == null) continue;

                    string methodName = method.Name;
                    string className = method.DeclaringType?.Name ?? "UnknownClass";
                    string fullMethodName = $"{className}.{methodName}";

                    string fileName = frame.GetFileName();
                    int lineNumber = frame.GetFileLineNumber();
                    int columnNumber = frame.GetFileColumnNumber();

                    if (!string.IsNullOrEmpty(fileName) && lineNumber > 0)
                    {
                        string shortFileName = Path.GetFileName(fileName);
                        sb.AppendLine($"   at {fullMethodName} in {shortFileName}:line {lineNumber} (col {columnNumber})");
                    }
                    else
                    {
                        int ilOffset = frame.GetILOffset();
                        if (ilOffset >= 0)
                        {
                            sb.AppendLine($"   at {fullMethodName} [IL offset: {ilOffset}]");
                        }
                        else
                        {
                            sb.AppendLine($"   at {fullMethodName}");
                        }
                    }
                }
            }
            else
            {
                sb.AppendLine("   [无法获取详细堆栈，使用环境堆栈:]");
                sb.AppendLine(Environment.StackTrace);
            }
        }
        catch (Exception e)
        {
            sb.AppendLine($"   [获取堆栈信息时出错: {e.Message}]");
            try
            {
                sb.AppendLine(Environment.StackTrace);
            }
            catch { }
        }

        return sb.ToString();
    }

    /// <summary>
    /// 尝试从错误信息中提取脚本名称
    /// </summary>
    private string ExtractScriptName(string logString)
    {
        try
        {
            string pattern = @"at\s+(\w+)\.(\w+)\s+\((.+?\.cs):(\d+)\)";
            var match = System.Text.RegularExpressions.Regex.Match(logString, pattern);

            if (match.Success)
            {
                string className = match.Groups[1].Value;
                string methodName = match.Groups[2].Value;
                string fileName = Path.GetFileName(match.Groups[3].Value);
                string lineNumber = match.Groups[4].Value;

                return $"脚本: {fileName}, 类: {className}, 方法: {methodName}, 行号: {lineNumber}";
            }

            pattern = @"\(at\s+Assets/(.+?\.cs):(\d+)\)";
            match = System.Text.RegularExpressions.Regex.Match(logString, pattern);

            if (match.Success)
            {
                string fileName = Path.GetFileName(match.Groups[1].Value);
                string lineNumber = match.Groups[2].Value;
                return $"脚本: {fileName}, 行号: {lineNumber}";
            }

            return "无法从错误信息中提取脚本位置";
        }
        catch
        {
            return "提取脚本信息失败";
        }
    }

    /// <summary>
    /// 获取当前激活的GameObject信息
    /// </summary>
    private string GetActiveGameObjectInfo()
    {
        try
        {
            GameObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GameObject>();
            int activeCount = 0;

            foreach (var obj in allObjects)
            {
                if (obj.activeInHierarchy)
                {
                    activeCount++;
                    var components = obj.GetComponents<Component>();
                    foreach (var comp in components)
                    {
                        if (comp != null)
                        {
                            string compName = comp.GetType().Name;
                            if (compName.Contains("Plant") || compName.Contains("Place") || compName.Contains("Zombie"))
                            {
                                return $"相关对象: {obj.name}, 组件: {compName}";
                            }
                        }
                    }
                }
            }

            return $"场景中激活对象数量: {activeCount}";
        }
        catch
        {
            return "无法获取对象信息";
        }
    }

    private void SaveErrorLog(string logString, string stackTrace, LogType type)
    {
        try
        {
            EnsureDirectoryExists();

            StringBuilder sb = new();

            // 添加分隔线和标题
            sb.AppendLine(new string('=', 100));
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}]");
            sb.AppendLine($"日志类型: {type}");
            sb.AppendLine($"错误内容: {logString}");

            // 检查是否有堆栈信息
            if (string.IsNullOrEmpty(stackTrace) || stackTrace.Trim() == "")
            {
                sb.AppendLine("【警告】堆栈信息为空！正在尝试主动获取...");
                sb.AppendLine();

                // 尝试从错误信息中提取脚本位置
                string scriptInfo = ExtractScriptName(logString);
                sb.AppendLine($"从错误信息提取: {scriptInfo}");
                sb.AppendLine();

                // 获取详细的堆栈信息
                string detailedStack = GetDetailedStackTrace();
                sb.AppendLine(detailedStack);
                sb.AppendLine();

                // 获取对象信息
                sb.AppendLine($"对象信息: {GetActiveGameObjectInfo()}");
                sb.AppendLine();

                // 添加可能的关联信息
                sb.AppendLine("【可能相关的脚本信息】");

                string[] commonScripts = { "BeforePlace", "BasePlant", "Seed", "GridManager", "LevelManager", "BaseZombie" };
                foreach (string scriptName in commonScripts)
                {
                    if (logString.Contains(scriptName))
                    {
                        sb.AppendLine($"   - 错误可能涉及脚本: {scriptName}");
                    }
                }

                // 获取当前所有激活的 BeforePlace 对象（如果有）
                try
                {
                    var beforePlaces = UnityEngine.Object.FindObjectsOfType<BeforePlace>();
                    if (beforePlaces.Length > 0)
                    {
                        sb.AppendLine($"   - 当前激活的 BeforePlace 对象数量: {beforePlaces.Length}");
                        foreach (var bp in beforePlaces)
                        {
                            if (bp != null && bp.gameObject.activeInHierarchy)
                            {
                                sb.AppendLine($"     * {bp.gameObject.name} (位置: {bp.transform.position})");
                            }
                        }
                    }
                }
                catch { }
            }
            else
            {
                sb.AppendLine($"堆栈信息: {stackTrace}");

                // 即使有堆栈，也尝试提取脚本信息作为补充
                string scriptInfo = ExtractScriptName(logString);
                if (!string.IsNullOrEmpty(scriptInfo))
                {
                    sb.AppendLine($"从错误信息提取: {scriptInfo}");
                }
            }

            // 添加系统信息
            sb.AppendLine();
            sb.AppendLine("【系统信息】");
            sb.AppendLine($"场景: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
            sb.AppendLine($"运行时间: {Time.realtimeSinceStartup:F2}秒");
            sb.AppendLine(new string('-', 100));
            sb.AppendLine();

            // 只写入一个文件
            File.AppendAllText(fullPath, sb.ToString());

            // 控制台输出
            UnityEngine.Debug.Log($"错误已记录到: {fullPath}");
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"保存错误日志失败: {e.Message}");

            // 尝试保存到临时目录
            try
            {
                string tempPath = Path.GetTempPath();
                string tempFile = Path.Combine(tempPath, "PvZ_Error_Last.log");
                File.WriteAllText(tempFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{logString}\n{stackTrace}");
            }
            catch { }
        }
    }

    public void RestartGame()
    {
        if (errorPopupPrefab != null)
            errorPopupPrefab.SetActive(false);

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        GameEvents.OnGameUnPause?.Invoke();
    }
}