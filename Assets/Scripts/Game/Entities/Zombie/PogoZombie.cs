using DG.Tweening;
using UnityEngine;

public class PogoZombie : BaseZombie
{
    protected bool hasPogo = true;
    /// <summary>
    /// 移动距离
    /// </summary>
    protected float distancePerMove = 0.4f;
    /// <summary>
    /// 跳跃高度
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

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        hasPogo = true;
        pogoSpriteRenderer.sprite = pogo;
        OnIronItemLost += OnPogoLostByMagnet;
        originY = transform.position.y;
        jumping = false;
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
        RaycastHit2D hit = DetectedEnemy(0.1f, Util.plantLayer, false);

        if (hit.collider == null)
        {
            targetPos = (transform.position - transform.right * distancePerMove).x;
        }
        else
        {
            if (!hit.collider.TryGetComponent(out BasePlant plant))
                targetPos = (transform.position - transform.right * distancePerMove).x;
            else
            {
                if (plant.tallWall)
                {
                    targetPos = transform.position.x - 0.2f;
                    OnPogoLostByTallNut();
                }
                else
                {
                    float center = hit.transform.position.x;
                    float size = hit.collider.GetComponent<BoxCollider2D>().size.x;
                    float plantLeft = center - size / 2;
                    targetPos = plantLeft - 0.1f;
                }
            }
        }

        AudioManager.Instance.sfxPool.PlaySFX("pogo_zombie");
        transform.DOMoveX(targetPos, jumpClip.length * 0.5f)
                 .SetEase(Ease.OutQuad)
                 .OnComplete(() => jumping = false)
                 .SetLink(gameObject);
    }

    private void OnPogoLostByMagnet()
    {
        if (!hasPogo)
            return;

        Vector3 lostPos = transform.position;
        lostPos.y = originY;
        LostPogo(lostPos);
    }

    private void OnPogoLostByTallNut()
    {
        if (!hasPogo)
            return;

        Vector3 lostPos = transform.position;
        lostPos.x += 1f;
        lostPos.y = originY + 0.18f;
        LostPogo(lostPos);
    }

    private void LostPogo(Vector3 lostPos)
    {
        hasPogo = false;
        animator.SetBool("HasPogo", hasPogo);
        pogoSpriteRenderer.sprite = null;
        transform.DOKill();
        transform.DOMove(lostPos, 0.25f).SetLink(gameObject);
    }
}
