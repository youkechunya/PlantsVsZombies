using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExtraSetting : MonoBehaviour
{
    [SerializeField] private Slider difficultSlider;
    [SerializeField] private TMP_Text difficultText;

    private bool fullScreen;
    [SerializeField] private Image fullScreenCheckbox;
    [SerializeField] private GameObject fullScreenOption;

    [SerializeField] private Image autoCollectorCheckbox;

    [SerializeField] private Sprite checkbox;
    [SerializeField] private Sprite checkboxSelected;

    private static readonly bool MobileMode = Application.isMobilePlatform;

    private void OnEnable()
    {
        difficultSlider.value = DifficultManager.currentDifficult;
        difficultText.text = DifficultManager.Instance.GetCurrentDifficultConfig().difficultName;
        difficultText.color = DifficultManager.Instance.GetCurrentDifficultConfig().color;
        fullScreen = GlobalManager.Instance.fullScreen;
        fullScreenCheckbox.sprite = fullScreen ? checkboxSelected : checkbox;
        autoCollectorCheckbox.sprite = GlobalManager.Instance.autoCollect ? checkboxSelected : checkbox;
        fullScreenOption.SetActive(!MobileMode);
    }

    public void ChangedDifficult()
    {
        DifficultManager.ChangeDifficult((int)difficultSlider.value);
        difficultText.text = DifficultManager.Instance.GetCurrentDifficultConfig().difficultName;
        difficultText.color = DifficultManager.Instance.GetCurrentDifficultConfig().color;
    }

    public void ChangeScreen()
    {
        fullScreen = !fullScreen;
        if (fullScreen)
        {
            Screen.SetResolution(1536, 864, FullScreenMode.FullScreenWindow);
        }
        else
        {
            Screen.SetResolution(1536, 864, FullScreenMode.Windowed);
        }
        fullScreenCheckbox.sprite = fullScreen ? checkboxSelected : checkbox;
        GlobalManager.Instance.fullScreen = fullScreen;
    }

    public void ChangeAutoCollector()
    {
        GlobalManager.Instance.autoCollect = !GlobalManager.Instance.autoCollect;
        autoCollectorCheckbox.sprite = GlobalManager.Instance.autoCollect ? checkboxSelected : checkbox;
    }
}
