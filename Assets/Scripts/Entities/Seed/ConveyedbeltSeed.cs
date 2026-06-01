using UnityEngine;
using UnityEngine.EventSystems;

public class ConveyedbeltSeed : Seed, IPointerEnterHandler, IPointerExitHandler
{
    private readonly float speed = 100f;

    private RectTransform rectTransform;

    protected override void Start()
    {
        base.Start();
        rectTransform = GetComponent<RectTransform>();
    }

    protected override void Update()
    {
        if (LevelManager.Instance == null)
            return;

        if (!LevelManager.Instance.IsStart)
            return;

        if (disable != null)
        {
            disable.SetActive(isSelected);
        }

        float distanceToLeftSeed = GetDistanceToLeftSeed();

        if (distanceToLeftSeed < 50f)
        {
            // 如果靠得太近，直接设置到正确位置（而不是累加位移）
            if (distanceToLeftSeed < 40f && distanceToLeftSeed > 0)
            {
                // 获取左边最近的种子的实际位置
                GameObject leftSeed = GetLeftNearestSeed();
                if (leftSeed != null)
                {
                    RectTransform leftRect = leftSeed.GetComponent<RectTransform>();
                    float targetX = leftRect.anchoredPosition.x + 45f;
                    rectTransform.anchoredPosition = new Vector2(targetX, rectTransform.anchoredPosition.y);
                }
            }
            return;
        }

        rectTransform.anchoredPosition += speed * Time.deltaTime * Vector2.left;
    }

    // 新增辅助方法：获取左边最近的种子
    private GameObject GetLeftNearestSeed()
    {
        GameObject[] allSeeds = GameObject.FindGameObjectsWithTag("Seed");
        Vector2 myPos = rectTransform.anchoredPosition;
        GameObject nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (GameObject seed in allSeeds)
        {
            if (seed == null || seed == gameObject) continue;

            RectTransform otherRect = seed.GetComponent<RectTransform>();
            if (otherRect == null) continue;

            Vector2 otherPos = otherRect.anchoredPosition;

            if (otherPos.x < myPos.x)
            {
                float distance = myPos.x - otherPos.x;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = seed;
                }
            }
        }
        return nearest;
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
