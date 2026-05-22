using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SelectLevel : MonoBehaviour
{
    private LevelType levelType;

    [SerializeField] private LevelConfig levelConfig;
    [SerializeField] private GameObject trophy;

    private void Awake()
    {
        EventTrigger trigger = GetComponent<EventTrigger>();
        EventTrigger.Entry entry = new()
        {
            eventID = EventTriggerType.Drag
        };
        entry.callback.AddListener((data) =>
        {
            GenerateLevelConfig();
        });
        trigger.triggers.Add(entry);
        transform.Find("Title").GetComponent<TMP_Text>().text = levelConfig.levelName;
    }

    private void OnEnable()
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
        if (LevelEditor.Instance == null)
        {
            GlobalManager.Instance.currentLevel = levelConfig;
            SceneManager.LoadSceneAsync(LoadingManager.GAME);
        }
        else
        {
            if (LevelEditor.Instance.ExistFile(levelConfig.levelID))
            {
                LevelConfig config = LevelEditor.Instance.GetLevelConfig(levelConfig.levelID);
                GlobalManager.Instance.currentLevel = config;
                SceneManager.LoadSceneAsync(LoadingManager.GAME);
            }
            else
            {
                GlobalManager.Instance.currentLevel = levelConfig;
                SceneManager.LoadSceneAsync(LoadingManager.GAME);
            }
        }
    }

    public void GenerateLevelConfig()
    {
        if (LevelEditor.Instance == null)
            return;

        LevelEditor.Instance.GenerateConfigFromLevel(levelConfig);
    }
}
