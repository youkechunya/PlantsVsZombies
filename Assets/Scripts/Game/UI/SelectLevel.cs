using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectLevel : MonoBehaviour
{
    private LevelType levelType;

    [SerializeField] private LevelConfig levelConfig;
    [SerializeField] private GameObject trophy;

    private StartMenu parentMenu;

    private void Awake()
    {
        transform.Find("Title").GetComponent<TMP_Text>().text = levelConfig.levelName;
        parentMenu = GetComponentInParent<StartMenu>();
    }

    private void Start()
    {
        levelType = levelConfig.type;
        switch (levelType)
        {
            case LevelType.Advantage:
                trophy.SetActive(GlobalManager.Instance.advantureCompleted[levelConfig.levelID - 1]);
                break;
            case LevelType.MiniGame:
                trophy.SetActive(GlobalManager.Instance.miniGameCompleted[levelConfig.levelID - 1]);
                break;
            case LevelType.Challenge:
                trophy.SetActive(GlobalManager.Instance.challengeCompleted[levelConfig.levelID - 1]);
                break;
            case LevelType.Campaign:
                trophy.SetActive(GlobalManager.Instance.campaignCompleted[levelConfig.levelID - 1]);
                break;
        }
    }

    public void SelectedGame()
    {
        if (levelConfig.type == LevelType.Endless)
        {
            EndlessBoard survivalBoard = parentMenu.survivalSelectGameBoard.GetComponent<EndlessBoard>();
            survivalBoard.title.text = levelConfig.levelName;
            survivalBoard.levelConfig = levelConfig;

            Transform bg = transform.Find("Background");
            Transform icon = transform.Find("Image");
            survivalBoard.SetVisual(
                bg != null ? bg.GetComponent<Image>().sprite : null,
                icon != null ? icon.GetComponent<Image>().sprite : null);

            survivalBoard.gameObject.SetActive(true);
        }
        else
        {
            // 卡片冒险
            if (parentMenu == null || parentMenu.selectedPlantGameBoard == null || parentMenu.selectedZombieGameBoard == null)
            {
                LevelPackage levelPackage = new()
                {
                    levelConfig = levelConfig,
                    Adjutant = (AdjutantType)Random.Range(1, 3),
                    factionConfig = levelConfig.factionConfig == null ? GlobalManager.Instance.defaultPlant : levelConfig.factionConfig,
                };
                GlobalManager.Instance.currentLevelPackage = levelPackage;
                SceneManager.LoadSceneAsync(LoadingManager.GAME);
            }
            // 战役模式
            else
            {
                if (levelConfig.factionConfig != null)
                {
                    LevelPackage levelPackage = new()
                    {
                        levelConfig = levelConfig,
                        Adjutant = 0,
                        factionConfig = levelConfig.factionConfig
                    };
                    GlobalManager.Instance.currentLevelPackage = levelPackage;
                    SceneManager.LoadSceneAsync(LoadingManager.GAME);
                }
                else
                {
                    SelectedGame selectedBoard;
                    if (levelConfig.gameFaction == GameFaction.Zombie)
                        selectedBoard = parentMenu.selectedZombieGameBoard.GetComponent<SelectedGame>();
                    else
                        selectedBoard = parentMenu.selectedPlantGameBoard.GetComponent<SelectedGame>();
                    selectedBoard.title.text = levelConfig.levelName;
                    selectedBoard.levelConfig = levelConfig;
                    selectedBoard.gameObject.SetActive(true);
                }
            }
        }
    }
}
