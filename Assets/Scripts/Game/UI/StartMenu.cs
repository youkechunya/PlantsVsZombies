using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using DG.Tweening;
using System.Collections;

public class StartMenu : MonoBehaviour
{
    public Image startBtn;
    [SerializeField] private GameObject startMenu;
    [SerializeField] private GameObject advantageBoard;
    [SerializeField] private GameObject miniGameBoard;
    [SerializeField] private GameObject challengeBoard;
    [SerializeField] private GameObject survivalBoard;

    [SerializeField] private GameObject extraSetting;
    private GameObject almanacBoard;
    [SerializeField] private GameObject helpBoard;

    public GameObject selectedPlantGameBoard;
    public GameObject selectedZombieGameBoard;
    public GameObject survivalSelectGameBoard;

    // 实现按任意键进行操作的 InputAction
    private InputAction anyInputAction;

    [SerializeField] private RectTransform tree;
    [SerializeField] private RectTransform tombStone;
    [SerializeField] private RectTransform woodSign1;
    [SerializeField] private RectTransform woodSign2;
    [SerializeField] private RectTransform woodSign3;
    [SerializeField] private Animator woodSignAnimator;

    [SerializeField] private StartMenu otherCanvas;
    [SerializeField] private GameObject otherCanvasTip;

    private void Awake()
    {
        almanacBoard = GlobalManager.Instance.ui.GetAlmanac();
        anyInputAction = new InputAction(type: InputActionType.Button);
        anyInputAction.AddBinding("<Keyboard>/anyKey");
        anyInputAction.AddBinding("<Mouse>/leftButton");
        anyInputAction.AddBinding("<Mouse>/rightButton");
        anyInputAction.AddBinding("<Mouse>/middleButton");
        anyInputAction.AddBinding("<Pointer>/press");
        anyInputAction.performed += _ => CloseHelp();
        ResetMenu();
    }

    public void ResetMenu()
    {
        startMenu.SetActive(true);
        tree.anchoredPosition = new Vector2(-800, 0);
        tombStone.anchoredPosition = new Vector2(-365, -600);
        woodSign1.anchoredPosition = new Vector2(0, 700);
        woodSign2.anchoredPosition = new Vector2(0, 700);
        woodSign3.anchoredPosition = new Vector2(-96.8f, 700);
        woodSignAnimator.enabled = false;
        tree.DOAnchorPos(new Vector2(238, 0), 0.5f).SetLink(tree.gameObject);
        tombStone.DOAnchorPos(new Vector2(-365, 280), 0.5f).SetLink(tombStone.gameObject);
        woodSign1.DOAnchorPos(new Vector2(0, 56), 1f).SetLink(woodSign1.gameObject);
        woodSign2.DOAnchorPos(new Vector2(0, -40.8f), 1.05f).SetLink(woodSign2.gameObject);
        woodSign3.DOAnchorPos(new Vector2(-96.8f, -83.7f), 1.1f).OnComplete(() =>
        {
            woodSignAnimator.enabled = true;
        }).SetLink(woodSign3.gameObject);
    }

    private IEnumerator OpenBoard(GameObject board, bool hideMenu = true)
    {
        board.SetActive(true);
        yield return null;
        if (hideMenu)
            startMenu.SetActive(false);
    }

    public void SelectedGame() => StartCoroutine(OpenBoard(advantageBoard));

    public void MiniGame() => StartCoroutine(OpenBoard(miniGameBoard));

    public void Challenge() => StartCoroutine(OpenBoard(challengeBoard));

    public void Survival() => StartCoroutine(OpenBoard(survivalBoard));

    public void OpenAlmanac() => StartCoroutine(OpenBoard(almanacBoard, false));

    public void OpenOptionMenu()
    {
        GlobalManager.Instance.ui.OpenOptionMenu(false);
    }

    public void OpenHelp()
    {
        helpBoard.SetActive(true);
        anyInputAction.Enable();
    }

    public void OpenExtraSetting() => StartCoroutine(OpenBoard(extraSetting));

    private void CloseHelp()
    {
        helpBoard.SetActive(false);
        anyInputAction.Disable();
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void CloseBoard(GameObject obj)
    {
        if (!gameObject.activeInHierarchy)
            return;

        AudioManager.Instance.sfxPool.PlaySFX(SfxType.buttonClick);
        obj.SetActive(false);
        ResetMenu();
    }

    public void ClickSound()
    {
        AudioManager.Instance.sfxPool.PlaySFX("tap1");
    }

    private void OnDestroy()
    {
        anyInputAction.performed -= _ => CloseHelp();
        anyInputAction?.Dispose();
    }

    public void BeforeOtherCanvasTip()
    {
        if (otherCanvasTip != null)
            otherCanvasTip.SetActive(true);
    }

    public void OtherCanvas()
    {
        if (otherCanvasTip != null)
            otherCanvasTip.SetActive(false);
        otherCanvas.gameObject.SetActive(true);
        otherCanvas.ResetMenu();
        gameObject.SetActive(false);
    }
}
