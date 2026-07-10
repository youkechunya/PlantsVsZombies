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
    }

    protected override void OnDisable()
    {
        OnArmorBreak -= BreakLadder;
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 10f)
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
            if (targetEnemy.TryGetComponent(out BasePlant plant) && plant is WallNut && plant is not Garlic)
            {
                BasePlant pumpkin = GridManager.Instance.GetStackablePlant(plant.cellPosition, typeof(Pumpkin));
                if (pumpkin != null)
                {
                    plant = pumpkin;
                }
                if (plant.bePlaceLadder)
                    return;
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
    }

    public void PlaceLadder()
    {
        if (targetEnemy == null) return;
        if (targetEnemy.TryGetComponent(out BasePlant plant))
        {
            if (plant.bePlaceLadder)
            {
                animator.SetBool("Place", false);
                return;
            }
            place = true;
            GameObject ladder = ObjectPool.Instance.GetFromPool(ladderPrefab.name);
            ladder.transform.position = plant.transform.position + new Vector3(0.2f, -0.1f);
            Ladder ladderAction = ladder.GetComponent<Ladder>();
            ladderAction.placePlant = plant;
            ladderAction.PlaceLadder();
            ladderSpriteRenderer.sprite = null;
        }
    }

    private void BreakLadder()
    {
        animator.SetBool("HasLadder", false);
        place = true;
    }
}
