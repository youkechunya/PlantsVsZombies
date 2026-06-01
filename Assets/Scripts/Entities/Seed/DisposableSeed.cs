using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DisposableSeed : Seed, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject blackMask;

    private readonly float disappearTime = 10f;
    private float currentTime = 0;
    private bool readyDisappear;
    public bool rainSeed;

    protected override void Start()
    {
        base.Start();
        if (rainSeed)
        {
            float randomSummonX = Random.Range(-2.3f, 3.7f);
            transform.position = new Vector3(randomSummonX, 4, 0);
            float randomSummonY = Random.Range(-2.25f, -1.35f);
            transform.DOMoveY(randomSummonY, 5f);
        }
        else
        {
            float randomSummonX = Random.Range(transform.position.x - 1.3f, transform.position.x + 1.7f);
            float randomSummonY = Random.Range(transform.position.y - 0.3f, transform.position.y + 0.2f);
            Util.ParabolicMotion(transform, transform.position, new Vector3(randomSummonX, randomSummonY));
        }
        readyDisappear = false;
        isCoolingDown = false;
    }

    protected override void Update()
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

    public override void OnPointerEnter(PointerEventData eventData)
    {
        mouseFocus = true;
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        mouseFocus = false;
    }
}
