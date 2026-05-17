using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExtraSetting : MonoBehaviour
{
    [SerializeField] private Slider difficultSlider;
    [SerializeField] private TMP_Text difficultText;

    private bool fullScreen;
    [SerializeField] private Image fullScreenCheckbox;

    [SerializeField] private Sprite checkbox;
    [SerializeField] private Sprite checkboxSelected;

    private void OnEnable()
    {
        difficultSlider.value = DifficultManager.currentDifficult;
        difficultText.text = DifficultManager.DifficultName;
        difficultText.color = DifficultManager.Color;
    }

    public void ChangedDifficult()
    {
        DifficultManager.ChangeDifficult((int)difficultSlider.value);
        difficultText.text = DifficultManager.DifficultName;
        difficultText.color = DifficultManager.Color;
    }

    public void ChangeScreen()
    {
        fullScreen = !fullScreen;
        if (fullScreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Screen.SetResolution(1536, 864, false);
        }
        fullScreenCheckbox.sprite = fullScreen ? checkboxSelected : checkbox;
    }
}
