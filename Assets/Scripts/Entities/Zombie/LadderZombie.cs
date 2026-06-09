using UnityEngine;

public class LadderZombie : BaseZombie
{
    private bool place;
    [SerializeField] private GameObject ladder;

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }


    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 12f)
        {
            DeadInWaveInfluence();
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }

        // 检查前方是否有敌人
        RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
        if (detectedTarget)
        {
            if (hit.collider == null)
                return;
            targetEnemy = hit.collider.gameObject;
            if (targetEnemy.TryGetComponent(out BasePlant plant) && plant is WallNut)
            {
                if (plant.bePlaceLadder)
                    return;
                if (place)
                {
                    ChangeState(ZombieState.Attacking);
                    return;
                }
                else
                {
                    animator.SetTrigger("Place");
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
            place = true;
            plant.bePlaceLadder = true;
            GameObject ladder = ObjectPool.Instance.GetFromPool(this.ladder.name);
            ladder.transform.position = plant.transform.position + new Vector3(0.2f, -0.1f);
            ladder.GetComponent<Ladder>().PlaceLadder();
        }
    }
}
