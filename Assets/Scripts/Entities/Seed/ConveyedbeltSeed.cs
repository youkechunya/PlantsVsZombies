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
                rectTransform.anchoredPosition += (45f - distanceToLeftSeed) * Time.deltaTime * Vector2.right;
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
