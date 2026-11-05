using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 鼠标管理器
/// </summary>
public class CursorManager : MonoBehaviour
{
    // 事件系统
    private EventSystem eventSystem;
    // 事件数据
    private PointerEventData pointerData;
    // 图片组件
    Image image;
    // 默认外观
    [SerializeField] private Sprite defaultSprite;
    // 悬浮外观
    [SerializeField] private Sprite hoverSprite;

    private readonly List<RaycastResult> results = new();

    private void Awake()
    {
        if (Application.isMobilePlatform)
        {
            gameObject.SetActive(false);
            return;
        }
        image = GetComponent<Image>();
        eventSystem = EventSystem.current;
        pointerData = new PointerEventData(eventSystem);
    }

    private void Update()
    {
        // 将系统鼠标隐藏
        Cursor.visible = false;
        // 鼠标偏移
        Vector3 mousePosition = PointerInput.Position + new Vector2(58.5f * transform.localScale.x, -95.5f * transform.localScale.x);
        transform.position = mousePosition;
        // 悬浮检测
        DetectHover();
    }

    private void DetectHover()
    {
        // 更新射线检测的起点位置
        pointerData.position = PointerInput.Position;

        results.Clear();
        // 射线检测（传入 pointerData 并将结果输出到 results）
        eventSystem.RaycastAll(pointerData, results);

        // 手写循环代替 RemoveAll，避免委托分配，因为 lambda 委托会额外分配内存
        for (int i = results.Count - 1; i >= 0; i--)
        {
            if (results[i].gameObject == gameObject)
                results.RemoveAt(i);
        }

        bool foundButton = results.Count > 0 && results[0].gameObject.CompareTag("Button");

        // 切换光标样式
        image.sprite = foundButton ? hoverSprite : defaultSprite;
    }
}
