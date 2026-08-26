using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PowerManager : MonoBehaviour
{
    /// <summary>
    /// 当前电量
    /// </summary>
    private int power;
    public int Power
    {
        get => power;
        set
        {
            power = Mathf.Max(0, value);
            if (powerUpdateCoroutine != null)
                StopCoroutine(powerUpdateCoroutine);
            powerUpdateCoroutine = StartCoroutine(SmoothUpdatePower());
        }
    }

    /// <summary>
    /// 当前负载（用电量）
    /// </summary>
    private int load;
    public int Load
    {
        get => load;
        set
        {
            load = Mathf.Max(0, value);
            if (loadUpdateCoroutine != null)
                StopCoroutine(loadUpdateCoroutine);
            loadUpdateCoroutine = StartCoroutine(SmoothUpdateLoad());
        }
    }

    private Coroutine powerUpdateCoroutine;
    private Coroutine loadUpdateCoroutine;

    [SerializeField] private Slider powerSlider;
    [SerializeField] private Slider yellowSlider;
    [SerializeField] private Slider loadSlider;

    private int maxPower = 1000;
    private int maxLoad = 1000;

    private float smoothSpeed = 0.5f;

    // 当前显示数值（用于平滑过渡）
    private float currentDisplayPower;
    private float currentDisplayLoad;
    private float currentDisplayYellow;

    // 当前目标数值
    private float targetDisplayPower;
    private float targetDisplayLoad;
    private float targetDisplayYellow;

    private void Start()
    {
        currentDisplayPower = power;
        currentDisplayLoad = load;
        currentDisplayYellow = GetYellowThreshold();

        targetDisplayPower = currentDisplayPower;
        targetDisplayLoad = currentDisplayLoad;
        targetDisplayYellow = currentDisplayYellow;

        UpdateSliders();
    }

    private void Update()
    {
        // 只在没有协程运行时进行平滑插值
        if (powerUpdateCoroutine == null && loadUpdateCoroutine == null)
        {
            currentDisplayPower = Mathf.Lerp(currentDisplayPower, targetDisplayPower, Time.deltaTime * smoothSpeed);
            currentDisplayLoad = Mathf.Lerp(currentDisplayLoad, targetDisplayLoad, Time.deltaTime * smoothSpeed);
            currentDisplayYellow = Mathf.Lerp(currentDisplayYellow, targetDisplayYellow, Time.deltaTime * smoothSpeed);

            if (Mathf.Abs(currentDisplayPower - targetDisplayPower) < 0.01f)
                currentDisplayPower = targetDisplayPower;
            if (Mathf.Abs(currentDisplayLoad - targetDisplayLoad) < 0.01f)
                currentDisplayLoad = targetDisplayLoad;
            if (Mathf.Abs(currentDisplayYellow - targetDisplayYellow) < 0.01f)
                currentDisplayYellow = targetDisplayYellow;

            UpdateSliders();
        }
    }

    /// <summary>
    /// 计算 Slider 值 (0~1)
    /// </summary>
    private float GetSliderValue(float currentValue, int maxValue)
    {
        if (maxValue <= 0) return 0f;
        return Mathf.Clamp01(currentValue / maxValue);
    }

    /// <summary>
    /// 获取黄色警告线位置（电量的20%）
    /// </summary>
    private float GetYellowThreshold()
    {
        return power * 0.2f;
    }

    /// <summary>
    /// 更新所有 Slider
    /// </summary>
    private void UpdateSliders()
    {
        if (powerSlider != null)
            powerSlider.value = GetSliderValue(currentDisplayPower, maxPower);

        if (loadSlider != null)
            loadSlider.value = GetSliderValue(currentDisplayLoad, maxLoad);

        if (yellowSlider != null)
            yellowSlider.value = GetSliderValue(currentDisplayYellow, maxPower);
    }

    /// <summary>
    /// 平滑更新电量
    /// </summary>
    private IEnumerator SmoothUpdatePower()
    {
        float startPower = currentDisplayPower;
        float startYellow = currentDisplayYellow;

        targetDisplayPower = power;
        targetDisplayYellow = GetYellowThreshold();

        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * smoothSpeed;
            float t = Mathf.Clamp01(elapsed);
            float smoothT = t * t * (3f - 2f * t);

            currentDisplayPower = Mathf.Lerp(startPower, targetDisplayPower, smoothT);
            currentDisplayYellow = Mathf.Lerp(startYellow, targetDisplayYellow, smoothT);

            UpdateSliders();
            yield return null;
        }

        currentDisplayPower = targetDisplayPower;
        currentDisplayYellow = targetDisplayYellow;
        UpdateSliders();

        powerUpdateCoroutine = null;
    }

    /// <summary>
    /// 平滑更新负载
    /// </summary>
    private IEnumerator SmoothUpdateLoad()
    {
        float startLoad = currentDisplayLoad;
        targetDisplayLoad = load;

        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * smoothSpeed;
            float t = Mathf.Clamp01(elapsed);
            float smoothT = t * t * (3f - 2f * t);
            currentDisplayLoad = Mathf.Lerp(startLoad, targetDisplayLoad, smoothT);

            UpdateSliders();
            yield return null;
        }

        currentDisplayLoad = targetDisplayLoad;
        UpdateSliders();

        loadUpdateCoroutine = null;
    }

    public void AddPower(int amount)
    {
        Power += amount;
    }

    public void AddLoad(int amount)
    {
        Load += amount;
    }

    public void SubtractPower(int amount)
    {
        Power -= amount;
    }

    public void SubtractLoad(int amount)
    {
        Load -= amount;
    }

    #region 编辑器工具

#if UNITY_EDITOR
    [ContextMenu("增加电力 +100")]
    private void TestAddPower() => AddPower(100);

    [ContextMenu("增加电力 +1000")]
    private void TestAddPower1000() => AddPower(1000);

    [ContextMenu("减少电力 -100")]
    private void TestSubtractPower() => SubtractPower(100);

    [ContextMenu("增加负载 +50")]
    private void TestAddLoad() => AddLoad(50);

    [ContextMenu("减少负载 -50")]
    private void TestSubtractLoad() => SubtractLoad(50);
#endif

    #endregion
}