using UnityEngine;

public class DiggerZombie : BaseZombie
{
    protected bool digging = true;
    [SerializeField] protected bool spawnable = false;
    protected bool Spawnable
    {
        get => spawnable;
        set
        {
            spawnable = value;
        }
    }
    [SerializeField] protected GameObject[] spawnZombies;
    private int spawnIndex = 0;

    protected override void Initialized()
    {
        base.Initialized();
        animator.SetBool("Moving", true);
        digging = true;
        rotate = true;
        Spawnable = false;
        spawnIndex = 0;
        slowable = false;
        frozenable = false;
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > 12f)
            GameEvents.OnReturnToPool(gameObject.name, gameObject);

        if (digging)
        {
            if (Elite)
            {
                RaycastHit2D hit = DetectedEnemy(9f, enemyLayer, false);
                if (hit.collider != null)
                    return;
            }
            else
            {
                if (transform.position.x > -2.45f)
                    return;
            }

            if (transform.position.x > 4.88f)
                rotate = false;

            digging = false;
            animator.SetTrigger("Unearthed");
            slowable = true;
            frozenable = true;
            if (Spawnable)
            {
                GameObject zombie = ObjectPool.Instance.GetFromPool(spawnZombies[spawnIndex].name);
                Vector3 spawnPoint = transform.position;
                spawnPoint -= spawnOffset + new Vector3(0.3f, 0.1f, 0);
                BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
                zombieConfig.rotate = rotate;
                zombieConfig.WaitingStart = false;
                zombieConfig.OriginRank = veterancySystem.Rank;
                zombieConfig.row = row;
                zombie.transform.position = spawnPoint;
                if (rotate)
                    zombie.transform.rotation = Quaternion.Euler(0, 180, 0);
                else
                    zombie.transform.rotation = Quaternion.identity;
                zombieConfig.UpdateSortingLayer();
            }
        }
        else
        {
            // 检查前方是否有敌人
            RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
            if (detectedTarget)
            {
                if (hit.collider == null)
                    return;
                target = hit.collider.gameObject;
                ChangeState(ZombieState.Attacking);
            }
        }
    }

    public void RotationMyself()
    {
        if (!rotate)
            return;

        Vector3 transformRotate = transform.eulerAngles;
        transformRotate.y = (transformRotate.y + 180) % 360;
        transform.eulerAngles = transformRotate;
    }

    protected override void SpecialEffect()
    {
        if (Elite)
        {
            Spawnable = true;
            spawnIndex = 1;
            return;
        }
        if (upgradeCount == 0)
        {
            Spawnable = false;
        }
        else if (upgradeCount == 1)
        {
            spawnIndex = 0;
            Spawnable = true;
        }
    }
}
