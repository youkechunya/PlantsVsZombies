using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndlessBoard : MonoBehaviour
{
    private RectTransform rectTransform;

    public TMP_Text title;

    [SerializeField] private GameObject newGameBoard;

    [SerializeField] private List<TMP_Text> completedFlags = new();

    /// <summary>
    /// 关卡配置
    /// </summary>
    public LevelConfig levelConfig;

    [SerializeField] private float rainbowSpeed = 0.35f;
    [SerializeField] private List<TMP_Text> slotTitles = new();

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        rectTransform.anchoredPosition = new Vector2(0, -Screen.height / 2);
        rectTransform.localScale = Vector2.zero;
        rectTransform.DOAnchorPos(new Vector2(0, 0), 0.2f).SetLink(gameObject);
        rectTransform.DOScale(Vector3.one, 0.2f).SetLink(gameObject);

        int levelID = levelConfig != null ? levelConfig.levelID : 0;

        for (int i = 0; i < EndlessSaveSystem.ArchiveCount; i++)
        {
            int archiveID = i + 1;

            if (i < slotTitles.Count && slotTitles[i] != null)
                slotTitles[i].text = levelID > 0
                    ? EndlessSaveSystem.GetArchiveTitle(levelID, archiveID)
                    : EndlessSaveSystem.EmptyArchiveName;

            if (i < completedFlags.Count && completedFlags[i] != null)
                completedFlags[i].text = levelID > 0
                    ? EndlessSaveSystem.GetFlagText(levelID, archiveID)
                    : string.Empty;
        }

        // 用各存档里的旗数刷新该关卡最高纪录
        if (levelID > 0 && levelID - 1 < GlobalManager.Instance.survivalHighestFlags.Length)
        {
            int best = GlobalManager.Instance.survivalHighestFlags[levelID - 1];
            for (int i = 0; i < EndlessSaveSystem.ArchiveCount; i++)
            {
                EndlessData d = EndlessSaveSystem.Load(levelID, i + 1);
                if (d != null && d.currentCompletedFlag > best)
                    best = d.currentCompletedFlag;
            }

            if (best > GlobalManager.Instance.survivalHighestFlags[levelID - 1])
            {
                GlobalManager.Instance.survivalHighestFlags[levelID - 1] = best;
                SaveSystem.Instance.SaveProgressImmediately();
            }
        }
    }
    private void Update()
    {
        foreach (TMP_Text flag in completedFlags)
            ApplyRainbow(flag);
    }

    private void ApplyRainbow(TMP_Text target)
    {
        if (target == null || target.textInfo == null || target.textInfo.characterCount == 0)
            return;

        target.ForceMeshUpdate();

        TMP_TextInfo textInfo = target.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible)
                continue;

            // 每个字符颜色随时间往不同方向流动
            float hue = Mathf.Repeat(Time.unscaledTime * rainbowSpeed + i * 0.06f, 1f);
            Color32 color = Color.HSVToRGB(hue, 1f, 1f);

            Color32[] colors = textInfo.meshInfo[charInfo.materialReferenceIndex].colors32;
            int v = charInfo.vertexIndex;
            colors[v] = color;
            colors[v + 1] = color;
            colors[v + 2] = color;
            colors[v + 3] = color;
        }

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
            textInfo.meshInfo[i].mesh.colors32 = textInfo.meshInfo[i].colors32;

        target.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }

    public void NewGame()
    {
        GlobalManager.Instance.currentArchiveID = 0;
        newGameBoard.SetActive(true);
        newGameBoard.GetComponent<SelectedGame>().levelConfig = levelConfig;
    }

    public void LoadGame(int archiveID)
    {
        if (levelConfig == null)
            return;

        EndlessData data = EndlessSaveSystem.Load(levelConfig.levelID, archiveID);
        if (data == null)
            return;

        GlobalManager.Instance.currentArchiveID = archiveID;

        if (data.difficult >= 1)
            DifficultManager.ChangeDifficult(data.difficult);

        FactionConfig faction = levelConfig.factionConfig == null
            ? GlobalManager.Instance.defaultPlant
            : levelConfig.factionConfig;

        List<SeedData> seeds = new();
        foreach (int id in data.selectedCard)
        {
            SeedData seed = faction.seedDatas.Find(s => s != null && s.id == id);
            if (seed != null)
                seeds.Add(seed);
        }

        GlobalManager.Instance.currentLevelPackage = new LevelPackage
        {
            levelConfig = levelConfig,
            Adjutant = data.adjutant,
            factionConfig = faction,
            propType = data.propType,
        };
        GlobalManager.Instance.pendingSwitch = true;
        GlobalManager.Instance.pendingLevelConfig = levelConfig;
        GlobalManager.Instance.carriedSeeds = seeds;
        GlobalManager.Instance.carriedSun = data.carriedSun;
        GlobalManager.Instance.pendingSurvivalData = data;

        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(LoadingManager.GAME);
    }

    /// <summary>
    /// 把选中无尽关卡的背景和图标同步到新游戏/加载游戏按钮上
    /// </summary>
    public void SetVisual(Sprite background, Sprite icon)
    {
        SetButtonSprite("NewGame", background, icon);
        SetButtonSprite("LoadGame1", background, icon);
        SetButtonSprite("LoadGame2", background, icon);
        SetButtonSprite("LoadGame3", background, icon);
        SetButtonSprite("LoadGame4", background, icon);
        SetButtonSprite("LoadGame5", background, icon);
    }

    private void SetButtonSprite(string buttonName, Sprite background, Sprite icon)
    {
        Transform button = transform.Find(buttonName);
        if (button == null)
            return;

        Transform bg = button.Find("Background");
        if (bg != null && bg.TryGetComponent(out Image bgImage))
            bgImage.sprite = background;

        Transform img = button.Find("Image");
        if (img != null && img.TryGetComponent(out Image iconImage))
            iconImage.sprite = icon;
    }

    public void ReturnToMenu()
    {
        gameObject.SetActive(false);
    }
}
