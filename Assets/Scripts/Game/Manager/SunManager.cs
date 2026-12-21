using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class SunManager : MonoBehaviour
{
    public static SunManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        sun = 0;
        numberOfSunshineProduced = 0;
        sunText = GameObject.Find("Sun").GetComponent<TMP_Text>();
    }

    public int maxSun = 10000;

    private int sun;
    public int Sun
    {
        get => sun;
        set
        {
            if (value > maxSun)
                value = maxSun;

            sun = value;
            sunText.text = sun.ToString();
        }
    }

    public RectTransform bankCollector;
    public TMP_Text sunText;

    private LevelConfig config;
    public LevelConfig Config
    {
        get => config;
        set
        {
            config = value;

            int levelSun = Config.originSun;
            levelSun = (int)(levelSun * DifficultManager.Instance.GetCurrentDifficultConfig().originSunMagnification);
            sunText.text = levelSun.ToString();
        }
    }

    private bool naturalSun;
    /// <summary>
    /// 自然阳光产出
    /// </summary>
    public bool NaturalSun
    {
        get => naturalSun;
        set
        {
            naturalSun = value;
        }
    }

    /// <summary>
    /// 本关已生产阳光数
    /// </summary>
    private int numberOfSunshineProduced;
    /// <summary>
    /// 下个自然阳光产生间隔
    /// </summary>
    private float nextSunDuration;

    private void OnEnable()
    {
        GameEvents.OnSunManagerInitial += SunInitial;
        CalculateNextSunDuration();
    }

    private void Update()
    {
        if (!LevelManager.Instance.IsStart)
            return;

        if (!naturalSun)
            return;

        if (nextSunDuration > 0)
        {
            nextSunDuration -= Time.deltaTime;
            return;
        }

        float x = UnityEngine.Random.Range(-3.0f, 4.5f);
        GameObject sun = ObjectPool.Instance.GetFromPool(ObjectName.Sun);
        sun.GetComponent<Sun>().SunValue = 25;
        sun.transform.position = new Vector2(x, 3.5f);
        float y = UnityEngine.Random.Range(1.7f, -2.3f);
        sun.transform.DOMoveY(y, 5f).SetLink(gameObject);
        numberOfSunshineProduced++;
        CalculateNextSunDuration();
    }

    private void OnDisable()
    {
        GameEvents.OnSunManagerInitial -= SunInitial;
    }

    private void SunInitial()
    {
        UpdateBankCollectorPosition();
        Sun = Convert.ToInt32(sunText.text);
    }

    private void UpdateBankCollectorPosition()
    {
        bankCollector = GameObject.Find("BankPosition").GetComponent<RectTransform>();
    }

    private void CalculateNextSunDuration()
    {
        int a = Mathf.Clamp(10 * numberOfSunshineProduced + 425, 0, 950);
        int b = UnityEngine.Random.Range(0, 274);
        nextSunDuration = (a + b) / 100;
    }
}
