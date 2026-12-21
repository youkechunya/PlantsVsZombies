using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHighLight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform moveRectTransform;
    private bool animating;

    public Sprite origin;
    public Sprite highlight;
    public Image image;

    public bool needSound = true;
    private Vector3 pressOffset = new(2, -2);
    private readonly float animationDuration = 0.1f;

    private Vector3 originalAnchoredPosition;
    private Tweener currentTweener;

    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (moveRectTransform == null)
            moveRectTransform = GetComponent<RectTransform>();

        if (image == null && moveRectTransform == null)
        {
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (image != null && origin != null)
            image.sprite = origin;

        // 恢复位置（如果还在按下状态）
        if (animating)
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
        if (animating || moveRectTransform == null)
            return;

        currentTweener?.Kill();

        animating = true;
        originalAnchoredPosition = moveRectTransform.anchoredPosition;
        Vector3 targetPos = originalAnchoredPosition + pressOffset;
        currentTweener = moveRectTransform.DOAnchorPos(targetPos, animationDuration).SetLink(gameObject);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetPosition();
    }

    private void ResetPosition()
    {
        if (!animating)
            return;

        currentTweener?.Kill();

        if (moveRectTransform != null)
        {
            currentTweener = moveRectTransform.DOAnchorPos(originalAnchoredPosition, animationDuration)
                .OnComplete(() => animating = false)
                .SetLink(gameObject);
        }
        else
        {
            animating = false;
        }
    }

    private void OnDisable()
    {
        currentTweener?.Kill();

        if (animating && moveRectTransform != null)
            moveRectTransform.anchoredPosition = originalAnchoredPosition;

        animating = false;
    }
}
