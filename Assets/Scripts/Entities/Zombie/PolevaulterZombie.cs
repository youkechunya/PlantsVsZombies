using UnityEngine;

public class PolevaulterZombie : BaseZombie
{
    Collider2D coll;

    int randomMovingState;

    public bool isJump = false;
    bool jumpSound = false;

    public string originTag = "Zombie";

    protected string jumpSoundName = "polevault";

    protected override void Awake()
    {
        base.Awake();
        coll = GetComponent<Collider2D>();
    }

    protected override void Initialized()
    {
        base.Initialized();
        isJump = false;
        do
        {
            randomMovingState = Random.Range(-1, 2);
        } while (randomMovingState == 0);
        jumpSound = false;
        animator.SetBool("Moving", true);
        jumpSoundName = "polevault";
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
                targetEnemy = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
            else
            {
                if (!hit.collider.TryGetComponent(out BaseCharacter character))
                    return;
                bool jumpable = true;
                if (character is BasePlant plant)
                {
                    if (plant != null)
                        jumpable = !GridManager.Instance.GetCellAnyPlant(plant.cellPosition).tallWall;
                }
                else if (character is BaseZombie zombie)
                {
                    if (zombie != null)
                        jumpable = !zombie.tallWall;
                }
                else
                {
                    jumpable = false;
                }
                if (jumpable)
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
}
