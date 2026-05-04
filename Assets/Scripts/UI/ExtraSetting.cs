using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExtraSetting : MonoBehaviour
{
    [SerializeField] private Slider difficultSlider;
    [SerializeField] private TMP_Text difficultText;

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
}
