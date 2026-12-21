using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectedGame : MonoBehaviour
{
    private RectTransform rectTransform;

    public TMP_Text title;

    [SerializeField] private TMP_Dropdown adjutantDropdown;
    [SerializeField] private TMP_Dropdown factionDropdown;
    [SerializeField] private TMP_Dropdown propDropdown;
    [SerializeField] private List<AdjutantType> adjutants;
    [SerializeField] private List<FactionConfig> factionConfigs;
    [SerializeField] private List<PropType> props;

    /// <summary>
    /// 关卡配置
    /// </summary>
    public LevelConfig levelConfig;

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
    }

    public void StartGame()
    {
        if (levelConfig.type == LevelType.Endless)
            GlobalManager.Instance.currentArchiveID = 0;
        LevelPackage levelPackage = new()
        {
            levelConfig = levelConfig,
            Adjutant = adjutants[adjutantDropdown.value],
            factionConfig = factionDropdown == null ? factionConfigs[0] : factionConfigs[factionDropdown.value]
        };
        if (propDropdown != null && props != null)
            levelPackage.propType = props[propDropdown.value];
        GlobalManager.Instance.currentLevelPackage = levelPackage;
        SceneManager.LoadSceneAsync(LoadingManager.GAME);
    }

    public void ReturnToMenu()
    {
        gameObject.SetActive(false);
    }
}

public class LevelPackage
{
    public LevelConfig levelConfig;
    private AdjutantType adjutant;
    public AdjutantType Adjutant
    {
        get { return adjutant; }
        set
        {
            adjutant = value;

            if (adjutant == AdjutantType.Eva)
            {
                adjutantColor = Color.blue;
            }
            else if (adjutant == AdjutantType.Sofia)
            {
                adjutantColor = Color.red;
            }
            else if (adjutant == AdjutantType.Yuri)
            {
                adjutantColor = Color.red + Color.blue;
            }
            else
            {
                adjutantColor = Color.white;
            }
        }
    }
    public Color adjutantColor;
    public FactionConfig factionConfig;
    public PropType propType;
}
