using UnityEngine;

public class LadderZombie : BaseZombie
{
    private bool place;
    [SerializeField] private GameObject ladderPrefab;
    [SerializeField] private SpriteRenderer ladderSpriteRenderer;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }


    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        animator.SetBool("HasLadder", true);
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
                        animator.SetBool("Place", true);
                        animator.SetBool("HasLadder", false);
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
                    animator.SetBool("Place", true);
                    animator.SetBool("HasLadder", false);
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
            if (GridManager.Instance.GetLadder(plant.CellPosition) != null)
            {
                animator.SetBool("Place", false);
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
        animator.SetBool("HasLadder", false);
        place = true;
    }
}
