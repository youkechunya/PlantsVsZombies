using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 帧率统计与显示。
/// </summary>
public class UpdateFrameManager : MonoBehaviour
{
    public static UpdateFrameManager instance;

    /// <summary>统计窗口（秒）</summary>
    private const float fpsMeasurePeriod = 0.5f;

    /// <summary>目标帧率，同时作为颜色分级的基准</summary>
    public int FPS = 60;

    /// <summary>场景里已存在的帧率文本；为空时会自动创建</summary>
    [SerializeField] private TMP_Text fpsText;

    [Header("帧率显示设置")]
    [SerializeField] private bool showFPS = true;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color criticalColor = Color.red;

    // 统计
    private int frames;
    private float elapsed;
    private int m_CurrentFps;

    // 显示
    private Canvas fpsCanvas;
    private RectTransform fpsRect;
    private int lastScreenWidth;
    private int lastScreenHeight;

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    [DllImport("kernel32.dll")]
    private static extern uint SetThreadExecutionState(uint esFlags);
#endif

    private const uint ES_CONTINUOUS = 0x80000000;
    private const uint ES_SYSTEM_REQUIRED = 0x00000001;
    private const uint ES_DISPLAY_REQUIRED = 0x00000002;

    private void Awake()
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
        SetupFpsView();
    }

    private void InitializeFrameRate()
    {
        // 强制关闭垂直同步
        QualitySettings.vSyncCount = 0;

        Application.targetFrameRate = FPS;

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        // 阻止 Windows 进入省电模式（Android / iOS 上没有这个 API）
        SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
#endif
    }

    /// <summary>
    /// 搭一个独立的覆盖层，把帧率文本放进去
    /// </summary>
    private void SetupFpsView()
    {
        if (!showFPS)
        {
            if (fpsText != null)
                fpsText.gameObject.SetActive(false);
            return;
        }

        // 独立 Canvas：Overlay + 顶格排序，不受场景里其他 Canvas 影响
        GameObject canvasObj = new("FpsCanvas", typeof(RectTransform));
        canvasObj.transform.SetParent(transform, false);

        fpsCanvas = canvasObj.AddComponent<Canvas>();
        fpsCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        fpsCanvas.sortingOrder = 32000;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (fpsText == null)
        {
            GameObject textObj = new("FpsText", typeof(RectTransform));
            textObj.transform.SetParent(canvasObj.transform, false);

            fpsText = textObj.AddComponent<TextMeshProUGUI>();
            fpsText.fontSize = 36;
            fpsText.alignment = TextAlignmentOptions.TopRight;
            fpsText.raycastTarget = false;
        }
        else
        {
            // 复用场景里那个文本，挪到新 Canvas 下，否则切场景会被销毁
            fpsText.transform.SetParent(canvasObj.transform, false);
        }

        fpsRect = fpsText.rectTransform;
        fpsRect.anchorMin = new Vector2(1f, 1f);
        fpsRect.anchorMax = new Vector2(1f, 1f);
        fpsRect.pivot = new Vector2(1f, 1f);
        fpsRect.sizeDelta = new Vector2(200f, 60f);

        ApplySafeAreaOffset();
    }

    /// <summary>
    /// 贴右上角，并按安全区内缩（避开刘海 / 挖孔）
    /// </summary>
    private void ApplySafeAreaOffset()
    {
        if (fpsRect == null || fpsCanvas == null)
            return;

        Rect safeArea = Screen.safeArea;
        float scale = fpsCanvas.scaleFactor > 0f ? fpsCanvas.scaleFactor : 1f;

        // safeArea 是屏幕像素坐标，换算成 canvas 单位
        float rightInset = (Screen.width - safeArea.xMax) / scale;
        float topInset = (Screen.height - safeArea.yMax) / scale;

        fpsRect.anchoredPosition = new Vector2(-rightInset - 12f, -topInset - 12f);

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }

    private void Update()
    {
        frames++;
        elapsed += Time.unscaledDeltaTime;

        // 分辨率或旋转变化时重新贴合安全区
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            ApplySafeAreaOffset();

        if (elapsed < fpsMeasurePeriod)
            return;

        m_CurrentFps = Mathf.RoundToInt(frames / elapsed);
        frames = 0;
        elapsed = 0f;

        if (showFPS && fpsText != null)
            UpdateFPSText();
    }

    private void UpdateFPSText()
    {
        fpsText.text = m_CurrentFps.ToString();

        if (m_CurrentFps >= FPS - 5)
            fpsText.color = normalColor;
        else if (m_CurrentFps >= 30)
            fpsText.color = warningColor;
        else
            fpsText.color = criticalColor;
    }

    /// <summary>
    /// 手动设置帧率
    /// </summary>
    public void SetTargetFrameRate(int targetFPS)
    {
        FPS = targetFPS;
        Application.targetFrameRate = targetFPS;
    }

    /// <summary>
    /// 切换垂直同步（调试用）
    /// </summary>
    public void ToggleVSync()
    {
        QualitySettings.vSyncCount = QualitySettings.vSyncCount == 0 ? 1 : 0;
    }

    public int GetCurrentFPS()
    {
        return m_CurrentFps;
    }

    private void OnDestroy()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        // 恢复系统默认电源策略
        SetThreadExecutionState(ES_CONTINUOUS);
#endif
    }
}
