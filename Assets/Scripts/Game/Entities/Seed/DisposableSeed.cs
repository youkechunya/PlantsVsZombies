using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class DisposableSeed : Seed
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
            transform.DOMoveY(randomSummonY, 5f).SetLink(gameObject);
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

        if (LevelManager.Instance == null)
            return;

        if (LevelManager.Instance.selectedSeed && isSpawning)
        {
            LevelManager.Instance.selectedSeed = false;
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
