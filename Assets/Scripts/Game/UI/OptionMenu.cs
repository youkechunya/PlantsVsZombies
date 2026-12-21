using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionMenu : MonoBehaviour
{
    /// <summary>
    /// 中间三个按钮
    /// </summary>
    public GameObject InternalOptions;
    public TMP_Text bottomButtonText;

    /// <summary>
    /// 重开二次提示
    /// </summary>
    [SerializeField] private GameObject confirmRestart;
    /// <summary>
    /// 返回大厅二次提示
    /// </summary>
    [SerializeField] private GameObject confirmReturnToMenu;

    [SerializeField] private GameObject endlessSaveBoard;

    public void CheckAlmanac()
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.graveButton);
        GlobalManager.Instance.ui.OpenAlmanac();
    }

    public void Restart()
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.graveButton);
        confirmRestart.SetActive(false);
        gameObject.SetActive(false);
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        GameEvents.OnGameUnPause?.Invoke();
    }

    public void ConfirmRestart() => confirmRestart.SetActive(true);

    public void ConfirmReturnToMenu() => confirmReturnToMenu.SetActive(true);

    public void ReturnToMenuOrSave()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.levelConfig.type == LevelType.Endless)
        {
            confirmReturnToMenu.SetActive(false);
            endlessSaveBoard.SetActive(true);
        }
        else
        {
            ReturnToMenu();
        }
    }

    public void ReturnToMenu()
    {
        confirmReturnToMenu.SetActive(false);
        gameObject.SetActive(false);
        GameEvents.OnGameUnPause?.Invoke();
        GameEvents.OnReturnToMenu?.Invoke();
    }

    public void ReturnToGame()
    {
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.graveButton);
        GameEvents.OnGameUnPause?.Invoke();
    }

    public void Cancel()
    {
        if (confirmRestart.activeInHierarchy)
            confirmRestart.SetActive(false);
        else if (confirmReturnToMenu.activeInHierarchy)
            confirmReturnToMenu.SetActive(false);
    }
}
