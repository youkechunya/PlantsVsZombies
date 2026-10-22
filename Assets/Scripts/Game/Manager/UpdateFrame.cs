using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class UpdateFrameManager : MonoBehaviour
{
    public static UpdateFrameManager instance;

    const float fpsMeasurePeriod = 0.5f;
    private float m_FpsNextPeriod = 0;
    public int FPS = 60;
    [SerializeField] private TMP_Text fpsText;

    // FPS 统计相关
    private int m_FpsAccumulator = 0;
    private float m_FpsNextPeriodOld = 0;
    private int m_CurrentFps;

    [Header("帧率显示设置")]
    [SerializeField] private bool showFPS = true;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    [DllImport("kernel32.dll")]
    private static extern uint SetThreadExecutionState(uint esFlags);

    private const uint ES_CONTINUOUS = 0x80000000;
    private const uint ES_SYSTEM_REQUIRED = 0x00000001;
    private const uint ES_DISPLAY_REQUIRED = 0x00000002;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeFrameRate();
    }

    private void InitializeFrameRate()
    {
        // 强制关闭垂直同步
        QualitySettings.vSyncCount = 0;

        Application.targetFrameRate = FPS;

        m_FpsNextPeriod = Time.realtimeSinceStartup + fpsMeasurePeriod;
        m_FpsNextPeriodOld = m_FpsNextPeriod;

        // 阻止系统进入省电模式
        SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
    }

    private void Update()
    {
        m_FpsAccumulator++;

        if (Time.realtimeSinceStartup > m_FpsNextPeriod)
        {
            m_CurrentFps = (int)(m_FpsAccumulator / fpsMeasurePeriod);
            m_FpsAccumulator = 0;
            m_FpsNextPeriod += fpsMeasurePeriod;

            if (showFPS && fpsText != null)
            {
                UpdateFPSText();
            }
        }
    }

    private void UpdateFPSText()
    {
        fpsText.text = m_CurrentFps.ToString();

        // 根据帧率改变颜色
        if (m_CurrentFps >= FPS - 5)
        {
            fpsText.color = normalColor;
        }
        else if (m_CurrentFps >= 30)
        {
            fpsText.color = warningColor;
        }
        else
        {
            fpsText.color = criticalColor;
        }
    }

    // 手动设置帧率的方法
    public void SetTargetFrameRate(int targetFPS)
    {
        FPS = targetFPS;
        Application.targetFrameRate = targetFPS;
    }

    // 切换垂直同步（调试用）
    public void ToggleVSync()
    {
        QualitySettings.vSyncCount = QualitySettings.vSyncCount == 0 ? 1 : 0;
    }

    // 获取当前帧率
    public int GetCurrentFPS()
    {
        return m_CurrentFps;
    }

    void OnDestroy()
    {
        // 恢复系统默认电源策略
        SetThreadExecutionState(ES_CONTINUOUS);
    }
}