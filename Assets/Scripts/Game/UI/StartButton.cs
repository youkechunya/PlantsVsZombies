using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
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
    public GameObject remainText;

    public LevelConfig levelConfig;

    private bool spawnLawnMover;

    private void Awake()
    {
        GameEvents.OnReselectCard += HideUI;
    }

    private void OnEnable()
    {
        buttons.SetActive(false);
        remainText.SetActive(false);
        spawnLawnMover = false;
    }

    private void OnDestroy()
    {
        GameEvents.OnReselectCard -= HideUI;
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
        LevelManager.Instance.inStartAnimating = true;

        seedChooseBoard.DOAnchorPos(new Vector2(seedChooseBoard.anchoredPosition.x, -9130), 3.3f).SetLink(gameObject);
        yield return new WaitForSeconds(0.5f);

        CameraEvents.OnReturnToOriginPosition?.Invoke();
        yield return new WaitForSeconds(1.5f);

        if (levelConfig.hasLawnMover && !spawnLawnMover)
            SpawnCleaner();

        yield return new WaitForSeconds(0.5f);

        startText.SetActive(true);
        yield return new WaitForSeconds(2f);

        BeginBattle();
    }

    public void BeginBattle()
    {
        if (levelConfig.type == LevelType.Endless)
            GameEvents.OnRestartGame?.Invoke();
        SeedManager.Instance.StoreSelectedCardList();
        LevelManager.Instance.IsStart = true;
        LevelManager.Instance.inStartAnimating = false;

        if (levelConfig.hasLawnMover && !spawnLawnMover)
            SpawnCleaner();

        GameEvents.OnGameStart?.Invoke();

        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.startGame = true;

        if (levelConfig.conveyorBeltPlants.Count > 0)
            StartCoroutine(EnableConveyorBelt());

        buttons.SetActive(true);
        remainText.SetActive(true);

        ObjectPool.Instance.ReturnAllPreviewObject();
        GlobalManager.Instance.InTheGame = true;

        GameEvents.OnBGMPlay(levelConfig.bgm);
        GameEvents.OnSunManagerInitial?.Invoke();

        if (levelConfig.generateFog)
            FogManager.Instance.GenerateFog(levelConfig.fogSprites, levelConfig);
    }

    private IEnumerator EnableConveyorBelt()
    {
        conveyorBelt.DOAnchorPosY(-70, 0.4f).SetLink(gameObject);
        yield return new WaitForSeconds(0.5f);
        conveyorBelt.GetComponent<ConveyorBelt>().enabled = true;
        conveyorBelt.GetComponent<ConveyorBelt>().LevelConfig = levelConfig;
    }

    /// <summary>
    /// 生成小推车
    /// </summary>
    private void SpawnCleaner()
    {
        spawnLawnMover = true;
        List<GridConfig.Grid> grids = levelConfig.gridConfig.grids;
        for (int i = 0; i < grids.Count; i++)
        {
            for (int j = grids[i].topLeftCorner.x; j <= grids[i].bottomRightCorner.x; j++)
                Util.SpawnCleaner(j, levelConfig, GlobalManager.Instance.pendingSurvivalData == null);
        }
    }

    private void HideUI()
    {
        buttons.SetActive(false);
        remainText.SetActive(false);
    }
}
