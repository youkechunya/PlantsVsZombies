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
        GlobalManager.Instance.currentLevel = levelConfig;
        SceneManager.LoadSceneAsync(LoadingManager.GAME);
    }
}
