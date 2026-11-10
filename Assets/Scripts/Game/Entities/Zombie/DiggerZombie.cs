using DG.Tweening;
using UnityEngine;

public class DiggerZombie : BaseZombie
{
    public bool digging = true;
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

    public bool hasPickaxe;

    [SerializeField] private ParticleSystem dirtParticle;

    public override void ReturnToPool()
    {
        OnIronItemLost -= OnPickaxeLost;
        base.ReturnToPool();
    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        animator.SetBool("Moving", true);
        digging = true;
        rotate = true;
        Spawnable = false;
        spawnIndex = 0;
        hasPickaxe = true;
        // 先隐藏这俩层级，不然地下的矿工会出现地上的手臂和镐子浮空的情况
        int lostPickaxeLayer = animator.GetLayerIndex("LostPickaxe");
        animator.SetLayerWeight(lostPickaxeLayer, 0);
        int lostArmLayer = animator.GetLayerIndex(armLayerName);
        animator.SetLayerWeight(lostArmLayer, 0);
        OnIronItemLost += OnPickaxeLost;
        slowable = false;
        frozenable = false;
        dirtParticle.Stop();
        AudioManager.Instance.sfxPool.PlaySFX("digger_zombie");
    }

    protected override void WaitingEvent()
    {
        animator.SetBool("Moving", false);
    }

    /// <summary>
    /// 显示手臂层级
    /// </summary>
    protected void ShowArmAnimator()
    {
        int armLayer = animator.GetLayerIndex(armLayerName);
        animator.SetLayerWeight(armLayer, 1);
    }

    protected override void UpdateWalking()
    {
        if (transform.position.x > deadEdge)
        {
            Dead(null);
        }

        if (digging)
        {
            if (hasPickaxe)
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
            }

            rotate = hasPickaxe;
            if (transform.position.x > 4.88f)
                rotate = false;

            digging = false;
            slowable = true;
            frozenable = true;

            animator.SetTrigger("Unearthed");
            if (Spawnable)
            {
                GameObject zombie = ObjectPool.Instance.GetFromPool(spawnZombies[spawnIndex].name);
                zombie.transform.SetParent(gameObject.transform);
                spawner.OnSpawnNewZombie(zombie);
                Vector3 spawnPoint = transform.position;
                if (rotate)
                    spawnPoint += new Vector3(0.4f, -1f);
                else
                    spawnPoint += new Vector3(0.4f, -1f);
                BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
                zombieConfig.rotate = rotate;
                zombieConfig.WaitingStart = false;
                zombieConfig.OriginRank = veterancySystem.Rank;
                zombieConfig.spawner = spawner;
                zombieConfig.Row = Row;
                zombieConfig.UpdateSortingLayer();
                zombieConfig.WaitingStart = true;
                if (zombieConfig is RegularZombie regularZombie)
                {
                    regularZombie.poolMask.SetActive(false);
                }
                else
                {
                    zombieConfig.SetInsideMask();
                }
                zombie.transform.position = spawnPoint + new Vector3(0f, -1f);
                zombie.transform.DOMoveY(spawnPoint.y + 0.5f, 1f).OnComplete(() =>
                {
                    zombie.transform.SetParent(ObjectPool.Instance.transform);
                    zombieConfig.WaitingStart = false;
                    if (zombieConfig is RegularZombie regularZombie)
                    {
                        regularZombie.poolMask.SetActive(true);
                    }
                    else
                    {
                        zombieConfig.SetNoneMask();
                    }
                    if (rotate)
                        zombie.transform.Rotate(0, 180, 0);
                }).SetLink(zombie);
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
                targetEnemy = hit.collider.gameObject;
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

    protected override void DeadEvent()
    {
        if (digging)
        {
            LastZombieDieEvent?.Invoke(gameObject);
            GameEvents.OnReturnToPool(gameObject.name, gameObject);
        }
        else
            base.DeadEvent();
    }

    private void OnPickaxeLost()
    {
        hasPickaxe = false;
        int lostPickaxeLayer = animator.GetLayerIndex("LostPickaxe");
        animator.SetLayerWeight(lostPickaxeLayer, 1);
    }

    public void ShowDirtParticle() => dirtParticle.Play();
    public void HideDirtParticle() => dirtParticle.Stop();
}
