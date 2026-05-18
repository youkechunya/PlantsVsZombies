using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ConveyedbeltSeed : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private readonly float speed = 100f;

    [Header("对应植物")]
    public GameObject plant;

    public GameObject disable;
    private bool isSelected;
    public bool isSpawning;

    [SerializeField] private string seedChooseName;
    public string SeedChooseName
    {
        get { return seedChooseName; }
        set { seedChooseName = value; }
    }

    [SerializeField] private bool mouseFocus;

    private Game gameInput;

    private RectTransform rectTransform;

    [SerializeField] private int originRank = 1;

    private LevelConfig levelConfig;
    public LevelConfig LevelConfig
    {
        get { return levelConfig; }
        set
        {
            levelConfig = value;

            switch (levelConfig.mapType)
            {
                case MapType.FrontyardDay:
                case MapType.FrontyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 1);
                    break;
                case MapType.BackyardDay:
                case MapType.BackyardNight:
                    xRange = new Vector2(-6, 2);
                    yRange = new Vector2(-3, 2);
                    break;
                case MapType.Roof:
                    break;
            }
        }
    }

    private Vector2 xRange;
    private Vector2 yRange;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        if (gameInput == null)
        {
            gameInput = new Game();
            gameInput.Enable();
        }
        gameInput.GamePlay.SelectingSeed.performed += Selected;
    }

    private void Update()
    {
        if (LevelManager.Instance == null)
            return;

        if (!LevelManager.Instance.IsStart)
            return;

        if (disable != null)
        {
            // 植物不可点击的遮罩
            disable.SetActive(isSelected);
        }

        // 获取左边最近的种子
        float distanceToLeftSeed = GetDistanceToLeftSeed();

        // 如果距离小于设定值，停止移动
        if (distanceToLeftSeed < 50f)
        {
            // 如果靠得太近，稍微推回去
            if (distanceToLeftSeed < 40f && distanceToLeftSeed > 0)
            {
                rectTransform.anchoredPosition += Vector2.right * (45f - distanceToLeftSeed) * Time.deltaTime;
            }
            return;
        }

        // 正常向左移动
        rectTransform.anchoredPosition += speed * Time.deltaTime * Vector2.left;
    }

    private void OnDisable()
    {
        isSelected = false;
        isSpawning = false;
        mouseFocus = false;

        if (gameInput != null)
        {
            gameInput.GamePlay.SelectingSeed.performed -= Selected;
        }

        if (LevelManager.Instance == null)
            return;

        if (LevelManager.Instance.selectedSeed && isSpawning)
        {
            LevelManager.Instance.selectedSeed = false;
        }
    }

    private void OnDestroy()
    {
        if (gameInput != null)
        {
            gameInput.GamePlay.SelectingSeed.performed -= Selected;
            gameInput.Disable();
            gameInput.Dispose();
        }
    }

    public void Selected(InputAction.CallbackContext ctx)
    {
        if (!mouseFocus || isSpawning || LevelManager.Instance.selectedSeed || LevelManager.Instance.selectedProp)
            return;

        LevelManager.Instance.selectedSeed = true;
        // 生成植物
        GameObject spawnedPlant = ObjectPool.Instance.GetFromPool(seedChooseName);
        if (spawnedPlant == null)
        {
            Debug.LogError($"生成植物失败: {seedChooseName}");
            return;
        }

        if (!spawnedPlant.TryGetComponent<BeforePlace>(out var beforePlace))
        {
            Debug.LogError($"生成的植物缺少 BeforePlace 脚本！猪笔: {seedChooseName}");
            GameEvents.OnReturnToPool(seedChooseName, spawnedPlant);
            return;
        }

        isSelected = true;
        beforePlace.NeedTipObj = true;
        beforePlace.conveyedbeltSeed = this;
        beforePlace.originRank = originRank;
        beforePlace.xRange = xRange;
        beforePlace.yRange = yRange;

        AudioManager.Instance.sfxPool.PlaySFX("seedlift");
        isSpawning = true;
    }

    public void FinishSelected()
    {
        isSelected = false;
        isSpawning = false;
        LevelManager.Instance.selectedSeed = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseFocus = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseFocus = false;
    }

    /// <summary>
    /// 获取与左边最近种子的距离
    /// </summary>
    private float GetDistanceToLeftSeed()
    {
        GameObject[] allSeeds = GameObject.FindGameObjectsWithTag("Seed");
        Vector2 myPos = rectTransform.anchoredPosition;
        float minDistance = float.MaxValue;

        foreach (GameObject seed in allSeeds)
        {
            if (seed == null || seed == gameObject) continue;

            RectTransform otherRect = seed.GetComponent<RectTransform>();
            if (otherRect == null) continue;

            Vector2 otherPos = otherRect.anchoredPosition;

            // 检查是否在左边
            if (otherPos.x < myPos.x)
            {
                float distance = myPos.x - otherPos.x;
                if (distance < minDistance)
                {
                    minDistance = distance;
                }
            }
        }

        return minDistance == float.MaxValue ? float.MaxValue : minDistance;
    }
}
