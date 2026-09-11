using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PowerManager : MonoBehaviour
{
    public static PowerManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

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
            CheckPower();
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
            CheckPower();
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

    [SerializeField] private int maxPower = 1000;
    [SerializeField] private int maxLoad = 1000;

    [SerializeField] private float smoothSpeed = 0.5f;

    // 当前显示数值（用于平滑过渡）
    private float currentDisplayPower;
    private float currentDisplayLoad;
    private float currentDisplayYellow;

    // 当前目标数值
    private float targetDisplayPower;
    private float targetDisplayLoad;
    private float targetDisplayYellow;

    // 建造列表
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private TrainingManager trainingManager;

    public bool existRadar;

    private TechnologyTree technologyTree;

    private void Start()
    {
        // 确保 Slider 的 maxValue 为 1（如果 Inspector 中已设置，这行可省略）
        if (powerSlider != null) powerSlider.maxValue = 1f;
        if (loadSlider != null) loadSlider.maxValue = 1f;
        if (yellowSlider != null) yellowSlider.maxValue = 1f;

        currentDisplayPower = power;
        currentDisplayLoad = load;
        currentDisplayYellow = GetYellowThreshold();

        targetDisplayPower = currentDisplayPower;
        targetDisplayLoad = currentDisplayLoad;
        targetDisplayYellow = currentDisplayYellow;

        technologyTree = FindAnyObjectByType<TechnologyTree>();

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
    /// 计算 Slider 值 (0~1)，确保不超过 1
    /// </summary>
    private float GetSliderValue(float currentValue, int maxValue)
    {
        if (maxValue <= 0) return 0f;
        // 先确保 currentValue 不超过 maxValue，再计算百分比
        float clampedValue = Mathf.Min(currentValue, maxValue);
        return Mathf.Clamp01(clampedValue / maxValue);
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

    private void CheckPower()
    {
        if (Load > Power)
        {
            AudioManager.Instance.adjutant.PlaySound(AdjutantSound.LowPower);
            LevelManager.Instance.UnlockRadar = false;
            buildingManager.speed = 0.1f;
            trainingManager.speed = 0.1f;
            technologyTree.LowPower();
        }
        else
        {
            LevelManager.Instance.UnlockRadar = existRadar;
            buildingManager.speed = 0.2f;
            trainingManager.speed = 0.2f;
            technologyTree.Power();
        }
    }

    public void UpdateRadarExist(bool exist)
    {
        existRadar = exist;
        CheckPower();
    }
}