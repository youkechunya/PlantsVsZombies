using DG.Tweening;
using UnityEngine;

public class PogoZombie : BaseZombie
{
    protected bool hasPogo = true;
    /// <summary>
    /// “∆∂Øæ‡¿Î
    /// </summary>
    protected float distancePerMove = 0.4f;
    /// <summary>
    /// Ã¯‘æ∏ﬂ∂»
    /// </summary>
    protected float heightOfEachTime = 0.5f;
    protected bool jumping;
    [SerializeField] protected AnimationClip jumpClip;
    protected float originY;

    [SerializeField] protected SpriteRenderer pogoSpriteRenderer;
    [SerializeField] protected Sprite pogo;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        hasPogo = true;
        pogoSpriteRenderer.sprite = pogo;
        OnIronItemLost += OnPogoLostByMagnet;
        originY = transform.position.y;
    }

    protected override void UpdateWalking()
    {
        animator.SetBool("HasPogo", hasPogo);
        if (!hasPogo)
        {
            base.UpdateWalking();
        }
    }

    protected void Jump()
    {
        if (jumping)
            return;

        jumping = true;
        float targetPos;
        RaycastHit2D hit = DetectedEnemy(0.1f, Util.PLANT_LAYER, false);
        if (hit.collider == null)
        {
            targetPos = (transform.position - transform.right * distancePerMove).x;
        }
        else
        {
            if (hit.collider.GetComponent<BasePlant>() is not TallNut)
            {
                float center = hit.transform.position.x;
                float size = hit.collider.GetComponent<BoxCollider2D>().size.x;
                targetPos = center - size / 2 - 0.1f;
            }
            else
            {
                targetPos = transform.position.x - 0.2f;
                OnPogoLostByTallNut();
            }
        }
        AudioManager.Instance.sfxPool.PlaySFX("pogo_zombie");
        transform.DOMoveX(targetPos, jumpClip.length - Time.deltaTime * 3)
                 .SetEase(Ease.OutQuad)
                 .OnComplete(() => jumping = false);
    }

    private void OnPogoLostByMagnet()
    {
        if (!hasPogo)
            return;

        hasPogo = false;
        animator.SetBool("HasPogo", hasPogo);
        pogoSpriteRenderer.sprite = null;
        Vector3 lostPos = transform.position;
        lostPos.y = originY;
        transform.DOKill();
        transform.DOMove(lostPos, 0.25f);
    }

    private void OnPogoLostByTallNut()
    {
        if (!hasPogo)
            return;

        hasPogo = false;
        animator.SetBool("HasPogo", hasPogo);
        pogoSpriteRenderer.sprite = null;
        Vector3 lostPos = transform.position;
        lostPos.x += 1f;
        lostPos.y = originY + 0.18f;
        transform.DOKill();
        transform.DOMove(lostPos, 0.25f);
    }
}
