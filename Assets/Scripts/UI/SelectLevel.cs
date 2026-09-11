using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        }
    }

    public void SelectedGame()
    {
        if (parentMenu == null || parentMenu.selectedGameBoard == null)
        {
            LevelPackage levelPackage = new()
            {
                levelConfig = levelConfig,
                Adjutant = (AdjutantType)Random.Range(0, 2),
                factionConfig = GlobalManager.Instance.defaultPlant
            };
            GlobalManager.Instance.currentLevelPackage = levelPackage;
            SceneManager.LoadSceneAsync(LoadingManager.GAME);
        }
        else
        {
            SelectedGame selectedBoard = parentMenu.selectedGameBoard.GetComponent<SelectedGame>();
            selectedBoard.title.text = levelConfig.levelName;
            selectedBoard.levelConfig = levelConfig;
            parentMenu.selectedGameBoard.SetActive(true);
        }
    }
}
