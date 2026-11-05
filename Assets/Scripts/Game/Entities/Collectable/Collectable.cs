using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Collectable : MonoBehaviour
{
    [Header("生命周期")]
    [Tooltip("存活多少秒后消失")]
    [SerializeField] protected float lifeTime = 10f;

    [Tooltip("存活到第几秒开始闪烁")]
    [SerializeField] protected float blinkStart = 7f;

    [Tooltip("闪烁频率，越大越快")]
    [SerializeField] protected float blinkSpeed = 6f;

    [Tooltip("闪烁时最暗的透明度")]
    [Range(0f, 1f)]
    [SerializeField] protected float blinkMinAlpha = 0.2f;

    protected bool cursorFocus;

    /// <summary>已经收走/过期，不再参与任何判定</summary>
    protected bool collected;

    protected float aliveTime;

    protected SpriteRenderer[] renderers;
    protected Color[] originColors;

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        originColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originColors[i] = renderers[i].color;
    }

    private void OnEnable()
    {
        // 对象池复用，全部重置
        aliveTime = 0f;
        collected = false;
        cursorFocus = false;
        SetAlpha(1f);
    }

    private void Update()
    {
        if (collected)
            return;

        aliveTime += Time.deltaTime;

        // 到时间没被收走，直接消失
        if (aliveTime >= lifeTime)
        {
            Expire();
            return;
        }

        // 进入闪烁阶段
        if (aliveTime >= blinkStart)
            Blink();

        if (!PointerInput.Pressed)
            return;

        if (cursorFocus || PointerInput.IsPointerOver(transform))
            Collect();
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(Util.cursorTag))
            cursorFocus = true;
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(Util.cursorTag))
            cursorFocus = false;
    }

    /// <summary>
    /// 透明度在 1 和 blinkMinAlpha 之间来回
    /// </summary>
    private void Blink()
    {
        float phase = (aliveTime - blinkStart) * blinkSpeed;
        float t = Mathf.Abs(Mathf.Sin(phase));       // 0 → 1 → 0 循环
        SetAlpha(Mathf.Lerp(1f, blinkMinAlpha, t));
    }

    protected void SetAlpha(float alpha)
    {
        if (renderers == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = originColors[i];
            color.a = originColors[i].a * alpha;
            renderers[i].color = color;
        }
    }

    /// <summary>
    /// 超时消失
    /// </summary>
    private void Expire()
    {
        if (collected)
            return;

        collected = true;
        SetAlpha(1f);

        transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(() => GameEvents.OnReturnToPool(gameObject.name, gameObject))
            .SetLink(gameObject);
    }

    protected virtual bool Collect()
    {
        if (collected)
            return false;

        collected = true;
        SetAlpha(1f);
        return true;
    }
}
