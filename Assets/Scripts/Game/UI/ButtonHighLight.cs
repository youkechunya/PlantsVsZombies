using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHighLight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Sprite origin;
    public Sprite highlight;
    public Image image;

    public bool needSound = true;
    private Vector3 pressOffset = new(1, -1);
    private readonly float animationDuration = 0.1f;

    private Vector3 originalAnchoredPosition;
    private Tweener currentTweener;

    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (image == null)
        {
            enabled = false;
            return;
        }

        if (image.TryGetComponent<RectTransform>(out var rectTransform))
        {
            originalAnchoredPosition = rectTransform.anchoredPosition;
        }
    }

    private void OnEnable()
    {
        if (image != null && origin != null)
            image.sprite = origin;

        // 恢复位置（如果还在按下状态）
        ResetPosition();
    }

    private void OnDestroy()
    {
        // 清理动画
        currentTweener?.Kill();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (image != null && highlight != null)
            image.sprite = highlight;

        if (needSound)
            AudioManager.Instance.sfxPool.PlaySFX("bleep");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (image != null && origin != null)
            image.sprite = origin;

        // 恢复位置（如果还在按下状态）
        ResetPosition();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (image == null) return;

        currentTweener?.Kill();

        if (image.TryGetComponent<RectTransform>(out var rectTransform))
        {
            Vector3 targetPos = originalAnchoredPosition + pressOffset;
            currentTweener = rectTransform.DOAnchorPos(targetPos, animationDuration);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetPosition();
    }

    private void ResetPosition()
    {
        if (image == null) return;

        currentTweener?.Kill();

        if (image.TryGetComponent<RectTransform>(out var rectTransform))
        {
            currentTweener = rectTransform.DOAnchorPos(originalAnchoredPosition, animationDuration);
        }
    }
}
