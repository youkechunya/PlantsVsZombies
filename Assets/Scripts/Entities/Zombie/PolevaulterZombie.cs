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
        // 边界检测
        if (transform.position.x > deadEdge)
        {
            Dead(null);
            return;
        }

        // 检测前方敌人
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (hit.collider == null || hit.collider.gameObject == null)
            return;

        // 获取角色组件
        if (!hit.collider.TryGetComponent(out BaseCharacter character))
            return;

        BasePlant plant = character as BasePlant;
        if (isJump)
        {
            if (plant != null && GridManager.Instance.GetLadder(plant.cellPosition) != null)
                return;

            targetEnemy = hit.collider.gameObject;
            ChangeState(ZombieState.Attacking);
            return;
        }

        // 判断是否可跳越
        bool jumpable;

        if (plant != null)
        {
            if (GridManager.Instance.GetLadder(plant.cellPosition) != null)
                return;

            var cell = GridManager.Instance.GetAnyPlant(plant.cellPosition);
            jumpable = cell != null && !cell.tallWall;
        }
        else if (character is BaseZombie zombie && zombie != null)
        {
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
