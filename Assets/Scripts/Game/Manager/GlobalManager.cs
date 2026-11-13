using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager Instance { get; private set; }
    private void Awake()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();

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
        campaignCompleted = new bool[campaignCount];
        Physics2D.queriesHitTriggers = true;
        InTheGame = false;
        for (int i = 0; i < 5; i++) unlockPlant[i] = true;
        encounteredZombie[0] = true;
        BuffLibrary.Initialize(buffList);

        InputManager.Instance.gameInput.GamePlay.OptionMenu.performed += OpenOptionMenu;
        GameEvents.OnReturnToMenu += ReturnToMenu;
    }

    private Camera mainCamera;

    /// <summary>
    /// 存储当前选中的关卡数据
    /// </summary>
    public LevelPackage currentLevelPackage;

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

    private bool openMenu;
    public bool openAlmanac;

    public bool[] unlockPlant = new bool[54];
    public bool[] encounteredZombie = new bool[27];
    public bool unLockWheelBarrow;

    private readonly int advantureLevelCount = 43;
    public bool[] advantureCompleted;
    private readonly int miniGameCount = 17;
    public bool[] miniGameCompleted;
    private readonly int challengeCount = 14;
    public bool[] challengeCompleted;

    private readonly int campaignCount = 16;
    public bool[] campaignCompleted;

    public bool showHealthBar;

    public AlmanacBoard almanac;

    public int unlockAdvantageLevel = 1;

    public List<int> lastSeedChoosed = new();

    public bool fullScreen;

    public UIManager uiManager;

    [SerializeField] private List<BuffData> buffList;

    public FactionConfig defaultPlant;

    public BuffColorConfig buffColorConfig;

    public bool autoCollect;

    [SerializeField] private GameObject rainObj;
    private ParticleSystem[] rain;

    [Header("换关交接")]
    public bool pendingSwitch;
    public LevelConfig pendingLevelConfig;
    public int carriedSun;
    public List<SeedData> carriedSeeds;

    private void Start()
    {
        mainCamera = Camera.main;
        rain = rainObj.GetComponentsInChildren<ParticleSystem>();
    }

    private void Update()
    {
        var targetPos = mainCamera.transform.position;
        targetPos.z = 0;
        transform.position = targetPos;
    }

    void OpenOptionMenu(InputAction.CallbackContext ctx)
    {
        if (GameState.IsGameOver)
            return;

        if (InTheGame)
        {
            if (!openAlmanac)
            {
                if (openMenu && !GameState.IsGameOver)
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
        AudioManager.Instance.sfxPool.PlaySFX(SfxType.buttonClick);
        obj.SetActive(false);
        if (obj.name == "AlmanacBoard")
            openAlmanac = false;
    }

    private void OnDestroy()
    {
        InputManager.Instance.gameInput.GamePlay.OptionMenu.performed -= OpenOptionMenu;
        GameEvents.OnReturnToMenu -= ReturnToMenu;
    }

    private void ReturnToMenu()
    {
        InTheGame = false;
        transform.position = new Vector3(0, 0, 0);
        rainObj.SetActive(false);
        SceneManager.LoadSceneAsync(LoadingManager.START_MENU);
    }

    public void Rain()
    {
        foreach (var p in rain)
        {
            p.Play();
        }
        AudioManager.Instance.sfxPool.PlaySFX("endless-dank-autumn-rain", loop: true);
    }

    public void StopRain()
    {
        foreach (var p in rain)
        {
            p.Stop();
        }
        AudioManager.Instance.sfxPool.FadeOutAndStop("endless-dank-autumn-rain", 2f);
    }
}
