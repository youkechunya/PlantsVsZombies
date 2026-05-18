using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DisposableSeed : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("对应植物")]
    public GameObject plant;

    public GameObject disable;
    public GameObject blackMask;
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

    public int originRank = 1;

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

    private readonly float disappearTime = 10f;
    private float currentTime = 0;
    private bool readyDisappear;
    public bool rainSeed;

    private void Start()
    {
        if (gameInput == null)
        {
            gameInput = new Game();
            gameInput.Enable();
        }
        gameInput.GamePlay.SelectingSeed.performed += Selected;
        if (rainSeed)
        {
            float randomSummonX = Random.Range(-2.3f, 3.7f);
            transform.position = new Vector3(randomSummonX, 4, 0);
            float randomSummonY = Random.Range(-2.25f, -1.35f);
            transform.DOMoveY(randomSummonY, 5f);
        }
        else
        {
            float randomSummonX = Random.Range(transform.position.x - 2.3f, transform.position.x + 3.7f);
            float randomSummonY = Random.Range(transform.position.y - 0.3f, transform.position.y + 0.2f);
            StartSpawn(transform.position, new Vector3(randomSummonX, randomSummonY));
        }
        readyDisappear = false;
    }


    /// <summary>
    /// 抛物线运动
    /// </summary>
    public void StartSpawn(Vector3 startPosition, Vector3 targetPosition)
    {
        transform.position = startPosition;

        // 计算抛物线中点（上方偏移）
        Vector3 midPoint = (startPosition + targetPosition) / 2;
        float yOffset = Random.Range(0.2f, 0.5f);
        midPoint.y += yOffset;

        // 创建曲线路径
        Vector3[] path = new Vector3[] { startPosition, midPoint, targetPosition };

        // 抛物线飞出
        transform.DOPath(path, 0.75f, PathType.CatmullRom)
            .SetEase(Ease.OutQuad);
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
        if (isSelected)
            return;

        currentTime += Time.deltaTime;
        if (currentTime > disappearTime && !readyDisappear)
        {
            readyDisappear = true;
            StartCoroutine(ReadyDissappear());
        }
    }

    private IEnumerator ReadyDissappear()
    {
        for (int i = 0; i < 6; i++)
        {
            blackMask.SetActive(true);
            yield return new WaitForSeconds(0.25f);
            blackMask.SetActive(false);
            yield return new WaitForSeconds(0.25f);
        }
        Destroy(gameObject);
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
        beforePlace.disposableSeed = this;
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
}
