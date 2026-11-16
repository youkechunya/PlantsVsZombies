using DG.Tweening;
using System.Collections;
using UnityEngine;

public class RegularZombie : BaseZombie
{
    int randomMovingState;

    [SerializeField] protected bool hasScreenDoor;
    [SerializeField] protected bool currentDoorExist;

    [SerializeField] protected LayerMask poolLayer;
    [SerializeField] protected GameObject duckytube;
    public GameObject poolMask;

    protected bool detecting = true;

    protected float inPoolYOffset = -0.52f;

    protected Coroutine redetectedCoroutine;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        randomMovingState = Random.Range(0, 2);
        animator.SetFloat("Moving", randomMovingState);
        currentDoorExist = hasScreenDoor;
        if (currentDoorExist)
            animator.SetBool("LostDoor", false);
        OnArmorBreak += BreakArmor;
        inPool = false;
        detecting = true;
        RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
        if (duckytube == null)
            return;
        if (hit.collider != null)
            duckytube.SetActive(true);
        else
            duckytube.SetActive(false);
    }

    public override void ReturnToPool()
    {
        OnArmorBreak -= BreakArmor;
        base.ReturnToPool();
    }

    protected override void UpdateWalking()
    {
        base.UpdateWalking();

        if (!detecting)
            return;

        if (duckytube == null)
            return;

        RaycastHit2D checkPool = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, 9, poolLayer);
        if (checkPool.collider != null && (LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].poolRows.Contains(row)))
            duckytube.SetActive(true);
        else
            duckytube.SetActive(false);
        RaycastHit2D hit = Physics2D.BoxCast(detectedPoint.position, detectedBoxSize, 0, -transform.right, currentDetectRange, poolLayer);
        // 如果前方有水池
        if (hit.collider != null && (LevelManager.Instance.levelConfig.gridConfig.grids[belongMap].poolRows.Contains(row)))
        {
            // 如果当前不在水池中
            if (!inPool)
            {
                detecting = false;
                if (redetectedCoroutine != null)
                    StopCoroutine(redetectedCoroutine);
                redetectedCoroutine = StartCoroutine(ReDetected());
                inPool = true;
                GameObject splash = ObjectPool.Instance.GetFromPool("Splash");
                splash.transform.position = groundDetectedPosition.position + new Vector3(-0.1f, 0.15f, 0);
                AudioManager.Instance.sfxPool.PlaySFX("zombie_entering_water");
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
            }
            poolMask.transform.localPosition = new Vector2(-0.56f, 0.58f);
            poolMask.transform.localScale = new Vector3(2.16f, 1.67f);
            animator.SetBool("Swimming", false);
        }
    }

    protected override void DeadEvent()
    {
        if (armor != null)
        {
            OnArmorBreak?.Invoke();
            armor.BreakAllArmor();
        }
        base.DeadEvent();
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

    private void BreakArmor()
    {
        if (!currentDoorExist)
            return;

        currentDoorExist = false;
        animator.SetBool("LostDoor", true);
    }

    protected override void WaitingEvent()
    {
        animator.SetFloat("Moving", -3);
        if (Util.HasParameter(animator, "IdleState"))
        {
            int randomIdle = Random.Range(0, 2);
            animator.SetFloat("IdleState", randomIdle);
        }
    }
}
