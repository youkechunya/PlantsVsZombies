using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager Instance { get; private set; }
    private void Awake()
    {
        if (ui == null)
        {
            Debug.Log("注意！你没挂 ui 脚本！");
        }

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        advantureCompleted = new bool[advantureLevelCount];
        miniGameCompleted = new bool[miniGameCount];
        challengeCompleted = new bool[challengeCount];
        Physics2D.queriesHitTriggers = true;
        gameInput = new Game();
        gameInput.Enable();
        InTheGame = false;
        for (int i = 0; i < 5; i++) unlockPlant[i] = true;
        encounteredZombie[0] = true;
        BuffLibrary.Initialize(buffList);
    }

    /// <summary>
    /// 存储当前选中的关卡数据
    /// </summary>
    public LevelConfig currentLevel;

    [SerializeField] private bool inTheGame;
    /// <summary>
    /// 是否在进行游戏
    /// </summary>
    public bool InTheGame
    {
        get { return inTheGame; }
        set
        {
            inTheGame = value;
        }
    }

    public UIManager ui;

    private Game gameInput;

    private bool openMenu;
    public bool openAlmanac;

    public bool[] unlockPlant = new bool[54];
    public bool[] encounteredZombie = new bool[27];
    public bool unLockWheelBarrow;

    private readonly int advantureLevelCount = 43;
    public bool[] advantureCompleted;
    private readonly int miniGameCount = 14;
    public bool[] miniGameCompleted;
    private readonly int challengeCount = 14;
    public bool[] challengeCompleted;

    public bool showHealthBar;

    public AlmanacBoard almanac;

    public int unlockAdvantageLevel = 1;

    public List<int> lastSeedChoosed = new();

    public bool fullScreen;

    public UIManager uiManager;

    [SerializeField] private List<BuffData> buffList;

    private void OnEnable()
    {
        gameInput.UI.OptionMenu.performed += OpenOptionMenu;
        GameEvents.OnReturnToMenu += ReturnToMenu;
    }

    private void Update()
    {
        var targetPos = Camera.main.transform.position;
        targetPos.z = 0;
        transform.position = targetPos;
    }

    void OpenOptionMenu(InputAction.CallbackContext ctx)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.gameover)
            return;

        if (InTheGame)
        {
            if (!openAlmanac)
            {
                if (openMenu && !LevelManager.Instance.gameover)
                {
                    GameEvents.OnGameUnPause?.Invoke();
                }
                else
                {
                    uiManager.Pause();
                    GameEvents.OnGamePause?.Invoke();
                }
            }
            openMenu = !openMenu;
        }
    }

    public void CloseBoard(GameObject obj)
    {
        AudioManager.Instance.sfxPool.PlaySFX("buttonclick");
        obj.SetActive(false);
        if (obj.name == "AlmanacBoard")
            openAlmanac = false;
    }

    private void OnDisable()
    {
        if (gameInput != null)
        {
            gameInput.UI.OptionMenu.performed -= OpenOptionMenu;
            gameInput.Disable();
        }
        GameEvents.OnReturnToMenu -= ReturnToMenu;
    }

    private void ReturnToMenu()
    {
        InTheGame = false;
        transform.position = new Vector3(0, 0, 0);
        SceneManager.LoadSceneAsync(LoadingManager.START_MENU);
    }
}
