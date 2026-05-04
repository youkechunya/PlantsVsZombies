using UnityEngine;

public class PolevaulterZombie : BaseZombie
{
    [SerializeField] private Sprite beforeJumpInnerHand;
    [SerializeField] private Sprite afterJumpInnerHand;
    [SerializeField] private Sprite beforeJumpInnerLowerArm;

    Collider2D coll;

    int randomMovingState;

    public bool isJump = false;
    bool jumpSound = false;

    public string originTag = "Zombie";

    protected string jumpSoundName = "polevault";

    protected override void Initialized()
    {
        base.Initialized();
        coll = GetComponent<Collider2D>();
        isJump = false;
        do
        {
            randomMovingState = Random.Range(-1, 2);
        } while (randomMovingState == 0);
        jumpSound = false;
        animator.SetBool("Moving", true);
        jumpSoundName = "polevault";
        innerHandSprite = beforeJumpInnerHand;
        innerLowerArmSprite = beforeJumpInnerLowerArm;
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 12f)
            GameEvents.OnReturnToPool(transform.parent.name, transform.parent.gameObject);

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (hit.collider != null)
        {
            if (isJump)
            {
                target = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
            else if (hit.collider.GetComponent<BasePlant>() is not TallNut)
            {
                animator.SetBool("Jump", true);
                coll.enabled = false;
                if (!jumpSound)
                {
                    jumpSound = true;
                    AudioManager.Instance.sfxPool.PlaySFX(jumpSoundName);
                }
            }
            else
            {
                animator.SetBool("JumpBlock", true);
                coll.enabled = false;
                if (!jumpSound)
                {
                    jumpSound = true;
                    AudioManager.Instance.sfxPool.PlaySFX(jumpSoundName);
                }
            }
        }
    }

    public void BlockSound()
    {
        AudioManager.Instance.sfxPool.PlaySFX("bonk");
    }

    public void JumpIgnorePlant() => tag = "AbsoluteImmunity";

    public void ResetTag() => tag = originTag;

    public void JumpCompleted()
    {
        isJump = true;
        coll.enabled = true;
    }

    public void FallSound()
    {
        int randomSound = Random.Range(1, 3);
        AudioManager.Instance.sfxPool.PlaySFX("zombie_falling_" + randomSound);
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);

    public void JumpHandChange()
    {
        innerHandSprite = afterJumpInnerHand;
        innerLowerArmSprite = outerLowerArmSprite;
    }
}
