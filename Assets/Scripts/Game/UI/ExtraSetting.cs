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
    [SerializeField] private Image generateCrateCheckbox;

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
        generateCrateCheckbox.sprite = GlobalManager.Instance.naturalGenerateCrate ? checkboxSelected : checkbox;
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

    public void ChangeGenerateCrate()
    {
        GlobalManager.Instance.naturalGenerateCrate = !GlobalManager.Instance.naturalGenerateCrate;
        generateCrateCheckbox.sprite = GlobalManager.Instance.naturalGenerateCrate ? checkboxSelected : checkbox;
    }

    public void UnlockAllProgress()
    {
        GlobalManager gm = GlobalManager.Instance;

        // 冒险全通，并解锁所有冒险关卡页
        for (int i = 0; i < gm.advantureCompleted.Length; i++)
            gm.advantureCompleted[i] = true;
        gm.unlockAdvantageLevel = gm.advantureCompleted.Length;

        // 挑战全通
        for (int i = 0; i < gm.challengeCompleted.Length; i++)
            gm.challengeCompleted[i] = true;

        // 卡片全解锁 + 植物图鉴
        for (int i = 0; i < gm.unlockPlant.Length; i++)
            gm.unlockPlant[i] = true;

        // 僵尸图鉴
        for (int i = 0; i < gm.encounteredZombie.Length; i++)
            gm.encounteredZombie[i] = true;

        // 手推车解锁
        gm.unLockWheelBarrow = true;

        SaveSystem.Instance.SaveProgressImmediately();
    }
}
