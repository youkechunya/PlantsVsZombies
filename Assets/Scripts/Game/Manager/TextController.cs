using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class TextController : MonoBehaviour
{
    public static TextController Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 文本预制体
    public GameObject textPrefab;
    // 当前游戏的信息文本提示
    public GameObject levelInfomationList;
    // 当前播放的句子索引
    public int textIndex = 0;
    public bool firstSoundPlay = false;

    private readonly Queue<GameObject> textPool = new();

    private bool displaying;

    private readonly Queue<string> textQueue = new();

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;
            plotCache = (levelConfig != null && levelConfig.taskBrief != null)
           ? new List<TaskBrief.PlotPoint>(levelConfig.taskBrief.plotPoints)
           : new List<TaskBrief.PlotPoint>();

            TrySubscribe();
        }
    }

    private List<TaskBrief.PlotPoint> plotCache = new();

    /// <summary>
    /// 每播放完一条文本时触发，参数是该条文本内容
    /// </summary>
    public event Action<string> OnTextPlayed;

    private bool subscribed;

    private void Start()
    {
        TrySubscribe();
    }

    private void Update()
    {
        if (!subscribed)
            TrySubscribe();
    }

    private void TrySubscribe()
    {
        if (subscribed)
            return;

        if (ZombieSpawner.Instance == null)
            return;

        ZombieSpawner.Instance.OnWaveChanged += ShowPlot;
        // 首次调用用于触发初始剧情
        GameEvents.OnGameStart += ShowPlot;
        subscribed = true;
    }

    public void ShowText(string text, Color color)
    {
        textQueue.Enqueue(text);
        if (displaying)
            return;
        StartCoroutine(ShowTextIEnumerator(color));
    }

    IEnumerator ShowTextIEnumerator(Color color)
    {
        displaying = true;
        string text = textQueue.Dequeue();

        GameObject textObj = GetFromPool();
        Infomation info = textObj.GetComponent<Infomation>();
        TMP_Text txt = info.text;

        txt.alignment = TextAlignmentOptions.Left;
        txt.color = color;

        // 完整文本先塞进去用于量宽度，但一个字都不显示
        txt.text = text;
        txt.maxVisibleCharacters = 0;
        txt.ForceMeshUpdate(true, true);

        yield return null;

        float textLength = txt.preferredWidth;

        Image background = textObj.transform.GetChild(0).gameObject.GetComponent<Image>();
        background.rectTransform.anchorMin = new Vector2(0, 0.5f);
        background.rectTransform.anchorMax = new Vector2(0, 0.5f);
        background.rectTransform.pivot = new Vector2(0f, 0.5f);
        background.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textLength + 8f);
        background.rectTransform.anchoredPosition = new Vector2(0, 0);

        // 打字机：文本只赋一次，靠 maxVisibleCharacters 推进
        int total = txt.textInfo.characterCount;

        for (int i = 1; i <= total; i++)
        {
            txt.maxVisibleCharacters = i;

            if (textIndex == 0 && !firstSoundPlay)
            {
                AudioManager.Instance.sfxPool.PlaySFX(SfxType.message);
                firstSoundPlay = true;
            }
            else if (textIndex > 0)
            {
                AudioManager.Instance.sfxPool.PlaySFX(SfxType.text);
            }

            yield return new WaitForSeconds(0.04f);
        }

        txt.maxVisibleCharacters = int.MaxValue;
        textIndex += 1;
        displaying = false;
        OnTextPlayed?.Invoke(text);
        if (textQueue.Count > 0)
        {
            yield return new WaitForSeconds(0.5f);
            StartCoroutine(ShowTextIEnumerator(color));
        }
        yield return new WaitForSeconds(5f);
        ReturnToPool(textObj);
    }

    private GameObject GetFromPool()
    {
        GameObject obj;
        if (textPool.Count == 0)
        {
            obj = Instantiate(textPrefab, levelInfomationList.transform);
        }
        else
        {
            obj = textPool.Dequeue();
            obj.SetActive(true);
        }
        obj.transform.SetAsLastSibling();
        return obj;
    }

    private void ReturnToPool(GameObject obj)
    {
        textPool.Enqueue(obj);
        obj.SetActive(false);
    }

    public void RefreshText()
    {
        textIndex = 0;
        firstSoundPlay = false;
    }

    private void ShowPlot()
    {
        if (this == null || !isActiveAndEnabled)
            return;

        if (ZombieSpawner.Instance == null)
            return;

        Color color = LevelManager.Instance.adjutantColor;

        // 正向遍历，收集本波次节点（保证从上到下顺序）
        List<TaskBrief.PlotPoint> toPlay = new();
        for (int i = 0; i < plotCache.Count; i++)
        {
            if (plotCache[i].showWave == ZombieSpawner.Instance.Wave)
                toPlay.Add(plotCache[i]);
        }

        foreach (TaskBrief.PlotPoint point in toPlay)
        {
            foreach (string line in point.plot)
                ShowText(line, color);

            // 订阅：等这个节点的最后一句播完，再从缓存删除
            // 用一个计数器记录还剩几句
            int remaining = point.plot.Count;
            void handler(string playedText)
            {
                // 只处理属于本节点的句子
                if (point.plot.Contains(playedText))
                {
                    if (--remaining == 0)
                    {
                        plotCache.Remove(point);
                        OnTextPlayed -= handler;
                    }
                }
            }

            OnTextPlayed += handler;
        }
    }

    private void OnDestroy()
    {
        if (subscribed)
        {
            if (ZombieSpawner.Instance != null)
                ZombieSpawner.Instance.OnWaveChanged -= ShowPlot;

            GameEvents.OnGameStart -= ShowPlot;
        }

        if (Instance == this)
            Instance = null;

        subscribed = false;
    }
}
