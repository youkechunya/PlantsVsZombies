using UnityEngine;

public class LadderZombie : BaseZombie
{
    private bool place;
    [SerializeField] private GameObject ladderPrefab;
    [SerializeField] private SpriteRenderer ladderSpriteRenderer;

    private readonly int placeLadderHash = Animator.StringToHash("Place");
    private readonly int ladderHash = Animator.StringToHash("HasLadder");

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }


    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        animator.SetBool(ladderHash, true);
        OnArmorBreak += BreakLadder;
        place = false;
    }

    public override void ReturnToPool()
    {
        OnArmorBreak -= BreakLadder;
        base.ReturnToPool();
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > deadEdge)
        {
            Dead(null);
        }

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (detectedTarget)
        {
            if (hit.collider == null)
                return;
            targetEnemy = hit.collider.gameObject;
            if (targetEnemy.TryGetComponent(out BasePlant plant))
            {
                // 如果存在梯子就跳过
                if (GridManager.Instance.GetLadder(plant.CellPosition) != null)
                    return;

                if (plant is WallNut && plant is not Garlic)
                {
                    if (place)
                    {
                        ChangeState(ZombieState.Attacking);
                        return;
                    }
                    else
                    {
                        animator.SetBool(placeLadderHash, true);
                        animator.SetBool(ladderHash, false);
                    }
                }
                else
                    ChangeState(ZombieState.Attacking);
            }
            else
                ChangeState(ZombieState.Attacking);
        }
    }

    protected override void UpdateAttacking()
    {
        if (targetEnemy.TryGetComponent(out BasePlant plant))
        {
            if (!place)
            {
                // 如果存在梯子就跳过
                if (GridManager.Instance.GetLadder(plant.CellPosition) != null)
                {
                    ChangeState(ZombieState.Walking);
                    targetEnemy = null;
                    return;
                }

                if (plant is WallNut && plant is not Garlic)
                {
                    animator.SetBool(placeLadderHash, true);
                    animator.SetBool(ladderHash, false);
                }
            }
        }
        base.UpdateAttacking();
    }

    public void PlaceLadder()
    {
        if (targetEnemy == null) return;
        if (targetEnemy.TryGetComponent(out BasePlant plant))
        {
            if (plant.Pause || GridManager.Instance.GetLadder(plant.CellPosition) != null)
            {
                animator.SetBool(placeLadderHash, false);
                animator.SetBool(ladderHash, true);
                return;
            }
            place = true;
            GameObject ladder = ObjectPool.Instance.GetFromPool(ladderPrefab.name);
            ladder.transform.position = plant.transform.position + new Vector3(0.2f, -0.1f);
            Ladder ladderAction = ladder.GetComponent<Ladder>();
            ladderAction.PlaceLadder(plant.CellPosition);
            ladderSpriteRenderer.sprite = null;
        }
    }

    private void BreakLadder()
    {
        animator.SetBool(ladderHash, false);
        place = true;
    }
}
