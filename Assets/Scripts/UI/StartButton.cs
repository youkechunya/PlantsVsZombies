using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class StartButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public RectTransform conveyorBelt;
    public RectTransform seedChooseBoard;

    public GameObject startLight;

    public GameObject startText;

    public GameObject lawnMower;
    public GameObject poolCleaner;
    public GameObject roofCleaner;

    public GameObject buttons;
    public GameObject zombieRemainText;

    public LevelConfig levelConfig;
    private Vector2Int mapSize;

    private void OnEnable()
    {
        buttons.SetActive(false);
        zombieRemainText.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
            SpawnCleaner();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        startLight.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        startLight.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 将所有选中植物的不可选中遮罩启用
        for (int i = 0; i < SeedManager.Instance.selectedSeedList.Count; i++)
        {
            SeedManager.Instance.selectedSeedList[i].GetComponent<Seed>().disable.SetActive(true);
        }
        StartCoroutine(StartGameIEnumerator());
    }

    public IEnumerator StartGameIEnumerator()
    {
        SeedManager.Instance.StoreSelectedCardList();
        // 记录游戏状态
        LevelManager.Instance.IsStart = true;
        seedChooseBoard.DOAnchorPos(new Vector2(-304, -9130), 3.3f);
        yield return new WaitForSeconds(0.5f);
        // 移动相机
        CameraEvents.OnReturnToOriginPosition?.Invoke();
        yield return new WaitForSeconds(1.5f);
        if (levelConfig.hasLawnMover)
            // 生成小推车
            SpawnCleaner();

        yield return new WaitForSeconds(0.5f);
        startText.SetActive(true);
        yield return new WaitForSeconds(2f);
        if (LevelManager.Instance.levelConfig.conveyorBeltPlants.Count > 0)
        {
            StartCoroutine(EnableConveyorBelt());
        }
        buttons.SetActive(true);
        zombieRemainText.SetActive(true);
        // 将所有物体返回对象池
        ObjectPool.Instance.ReturnAllWaitingZombie();
        GlobalManager.Instance.InTheGame = true;
        // 播放BGM
        GameEvents.OnBGMPlay(LevelManager.Instance.levelConfig.bgm);

        // 初始化阳光
        GameEvents.OnSunManagerInitial?.Invoke();

        LevelManager.Instance.GameStart();

        if (levelConfig.generateFog)
            FogManager.Instance.GenerateFog(levelConfig.fogSprites, mapSize.x, mapSize.y, levelConfig.fogXRange, levelConfig.fogYRange);

        LevelManager.Instance.ZombieSpawner();
    }

    private IEnumerator EnableConveyorBelt()
    {
        conveyorBelt.DOAnchorPosY(-70, 0.4f);
        yield return new WaitForSeconds(0.5f);
        conveyorBelt.GetComponent<ConveyorBelt>().enabled = true;
        conveyorBelt.GetComponent<ConveyorBelt>().LevelConfig = levelConfig;
    }

    /// <summary>
    /// 生成小推车
    /// </summary>
    private void SpawnCleaner()
    {
        float y = 1.6f, eachCarInterval = 1f;
        int lines = 5;
        switch (levelConfig.mapType)
        {
            case MapType.FrontyardDay:
            case MapType.FrontyardNight:
                lines = 5;
                eachCarInterval = 1f;
                // 地图外还得再算两圈
                mapSize = new Vector2Int(13, 9);
                break;
            case MapType.BackyardDay:
            case MapType.BackyardNight:
                lines = 6;
                eachCarInterval = 0.85f;
                mapSize = new Vector2Int(13, 10);
                break;
            case MapType.RoofDay:
            case MapType.RoofNight:
                lines = 5;
                eachCarInterval = 0.85f;
                // 地图外还得再算两圈
                mapSize = new Vector2Int(13, 9);
                break;
        }
        for (int i = 0; i < lines; i++)
        {
            GameObject cleaner;
            if (levelConfig.mapType == MapType.RoofDay || levelConfig.mapType == MapType.RoofNight)
            {
                cleaner = Instantiate(roofCleaner, new Vector2(-3.7f, y), Quaternion.identity);
            }
            else
            {
                if (lines == 6 && (i == 2 || i == 3))
                    cleaner = Instantiate(poolCleaner, new Vector2(-3.7f, y), Quaternion.identity);
                else
                    cleaner = Instantiate(lawnMower, new Vector2(-3.7f, y), Quaternion.identity);
            }
            y -= eachCarInterval;
            cleaner.GetComponent<LawnMover>().belongRow = i;
            cleaner.transform.DOMoveX(-3.18f, 0.5f);
        }
    }
}
