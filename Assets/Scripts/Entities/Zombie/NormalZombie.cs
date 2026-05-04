using DG.Tweening;
using System.Collections;
using UnityEngine;

public class NormalZombie : BaseZombie
{
    int randomMovingState;

    [SerializeField] protected Sprite outerUpperArmWithScreenDoorSprite;
    [SerializeField] protected Sprite innerHandWithScreenDoorSprite;
    [SerializeField] protected Sprite innerUpperArmWithScreenDoorSprite;

    [SerializeField] protected bool hasScreenDoor;
    [SerializeField] protected bool currentDoorExist;

    [SerializeField] protected LayerMask poolLayer;
    [SerializeField] protected GameObject duckytube;
    [SerializeField] protected GameObject poolMask;

    protected bool detecting = true;

    protected override void Initialized()
    {
        base.Initialized();
        do
        {
            randomMovingState = Random.Range(-1, 2);
        } while (randomMovingState == 0);
        animator.SetFloat("Moving", randomMovingState);
        if (currentDoorExist)
        {
            animator.SetFloat("LossDoor", -1);
        }
        currentDoorExist = hasScreenDoor;
        OnArmorBreak += BreakArmor;
        inPool = false;
        detecting = true;
        RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
        if (hit.collider != null)
            duckytube.SetActive(true);
        else
            duckytube.SetActive(false);
    }

    protected override void OnDisable()
    {
        OnArmorBreak -= BreakArmor;
    }

    protected override void UpdateWalking()
    {
        base.UpdateWalking();

        if (!detecting)
            return;

        RaycastHit2D checkPool = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, 9, poolLayer);
        if (checkPool.collider != null && (row == 2 || row == 3))
            duckytube.SetActive(true);
        else
            duckytube.SetActive(false);
        RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
        // 如果前方有水池
        if (hit.collider != null && (row == 2 || row == 3))
        {
            // 如果当前不在水池中
            if (!inPool)
            {
                detecting = false;
                StartCoroutine(ReDetected());
                inPool = true;
                transform.DOMoveY(transform.position.y - 0.45f, 0.5f).OnComplete(() =>
                {
                    GameObject splash = ObjectPool.Instance.GetFromPool("Splash");
                    splash.transform.position = transform.position + new Vector3(-0.35f, 0.1f);
                });
                AudioManager.Instance.sfxPool.PlaySFX("zombiesplash");
            }
            poolMask.transform.localPosition = new Vector2(-0.56f, 0.8f);
            poolMask.transform.localScale = new Vector3(2.16f, 1.18f);
            animator.SetBool("Swimming", true);
        }
        // 如果前方无水池
        else
        {
            // 如果此时在水池中
            if (inPool)
            {
                inPool = false;
                transform.DOMoveY(transform.position.y + 0.45f, 0.5f);
            }
            poolMask.transform.localPosition = new Vector2(-0.56f, 0.58f);
            poolMask.transform.localScale = new Vector3(2.16f, 1.67f);
            animator.SetBool("Swimming", false);
        }
    }

    private IEnumerator ReDetected()
    {
        yield return new WaitForSeconds(1f);
        detecting = true;
    }

    public void FallSound()
    {
        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX("zombie_falling_" + randomSound);
    }

    private void LossDoor() => animator.SetFloat("LossDoor", 1);

    private void BreakArmor()
    {
        if (!currentDoorExist)
            return;

        currentDoorExist = false;
        LossDoor();
    }

    protected override void AttackingLostArmAnimation()
    {
        // 如果当前持有铁门
        if (currentDoorExist)
            UpdateArmSprite(lossArmSprite, null, null, innerUpperArmSprite, innerLowerArmSprite, innerHandWithScreenDoorSprite);
        else
            base.AttackingLostArmAnimation();
    }

    protected override void AttackingAnimation()
    {
        // 正常动画
        if (currentDoorExist)
        {
            UpdateArmSprite(outerUpperArmWithScreenDoorSprite, null, null, innerUpperArmWithScreenDoorSprite, null, innerHandWithScreenDoorSprite);
            innerHand.sortingOrder = 13;
        }
        // 铁门动画
        else
            base.AttackingAnimation();
    }

    protected override void MovingAnimation()
    {
        if (currentDoorExist)
        {
            UpdateArmSprite(outerUpperArmWithScreenDoorSprite, null, null, innerUpperArmWithScreenDoorSprite, null, innerHandWithScreenDoorSprite);
            innerHand.sortingOrder = 13;
        }
        else
            base.MovingAnimation();
    }

    protected override void MovingLostArmAnimation()
    {
        if (currentDoorExist)
            UpdateArmSprite(lossArmSprite, null, null, innerUpperArmWithScreenDoorSprite, null, innerHandWithScreenDoorSprite);
        else
            base.MovingLostArmAnimation();
    }

    protected override void WaitingEvent()
    {
        animator.SetFloat("Moving", -3);
        int randomIdle = Random.Range(0, 2);
        animator.SetFloat("Idle", randomIdle);
    }
}
