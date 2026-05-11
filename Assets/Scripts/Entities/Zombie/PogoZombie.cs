using DG.Tweening;
using UnityEngine;

public class PogoZombie : BaseZombie
{
    protected bool hasPogo = true;
    /// <summary>
    /// “∆∂Øæ‡¿Î
    /// </summary>
    protected float distancePerMove = 0.3f;
    /// <summary>
    /// Ã¯‘æ∏ﬂ∂»
    /// </summary>
    protected float heightOfEachTime = 0.5f;
    protected bool jumping;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        hasPogo = true;
    }

    protected override void UpdateWalking()
    {
        animator.SetBool("HasPogo", hasPogo);
        if (hasPogo)
        {
            if (jumping)
                return;

            jumping = true;
            float targetPos;
            RaycastHit2D hit = DetectedEnemy(0.1f, plantLayer, false);
            if (hit.collider == null)
            {
                targetPos = (transform.position - transform.right * distancePerMove).x;
            }
            else
            {
                float center = hit.transform.position.x;
                float size = hit.collider.GetComponent<BoxCollider2D>().size.x;
                targetPos = center - size / 2;
            }
            //Jump(targetPos);
        }
        else
            base.UpdateWalking();
    }

    protected void Jump(float targetPos)
    {
        transform.DOMoveX(targetPos, 0.8f)
                 .SetEase(Ease.OutQuad)
                 .OnComplete(() => jumping = false);
    }

    public void JumpHeight(float height)
    {
        transform.DOKill();
        float targetPos = transform.position.y + height;
        transform.DOMoveY(targetPos, Time.deltaTime);
    }
}
