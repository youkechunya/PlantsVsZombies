using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDriver : BaseZombie
{
    /// <summary>
    /// 执行事件的时间间隔
    /// </summary>
    [SerializeField] protected float currentTime = 0f;
    protected float minActionDuration = 6f;
    protected float maxActionDuration = 8.5f;

    /// <summary>
    /// 下次低头所需事件数
    /// </summary>
    protected int nextMoveDownActions;
    [SerializeField] protected int currentActionIndex;
    protected int minActions = 6;
    protected int maxActions = 12;
    protected bool actionCompleted = true;

    [SerializeField] protected int unlockActions = 0;

    [SerializeField] protected GameObject[] spawnableZombie;
    [SerializeField] protected List<GameObject> eliteSpawnableZombie;
    protected int spawnZombieLeftIndex = 0;
    protected int spawnZombieRightIndex = 1;
    [SerializeField] protected Transform spawnPosition;
    protected int effectRow;

    protected int moveDownCount = 0;
    protected bool moveDown;
    protected bool fireBall;
    protected int spawnBallIndex;
    [SerializeField] protected GameObject[] ball;
    [SerializeField] protected Transform mousePosition;

    protected int stage = 1;
    protected Coroutine shiningCoroutine;

    [SerializeField] protected GameObject trophySpawnPoint;

    [SerializeField] protected Animator driver;

    [SerializeField] protected GameObject bungiZombie;
    protected List<PickedBungiZombie> bungis = new();

    [SerializeField] protected Collider2D rv;
    [SerializeField] protected Collider2D leftFoot;
    [SerializeField] protected Collider2D rightFoot;

    [SerializeField] protected GameObject explosionTrigger;

    private readonly List<Vector3> throwCarPosition = new()
    {
        new(7f,3.61f),new(7f,4.61f),new(7f,2.8f),new(7f,2f),
        new(7.8f,2.11f),new(7.8f,3f),new(7.8f,3.9f),new(7.8f,4.7f),
        new(8.54f,4.9f),new(8.54f,4f),new(8.54f,3.18f),new(8.54f,2.3f)
    };

    [SerializeField] protected GameObject deadExplosion;
    protected string explosionSound = "bossexplosion";

    protected bool invincible;

    /// <summary>
    /// 最大植物容忍数：超过这个值僵王将有概率触发蹦极和砸车
    /// </summary>
    [SerializeField] protected int maximumPlantTolerance;
    protected bool eliteReduceTolerance;
    protected int eliteReduceToleranceCount;

    protected override void WaitingEvent()
    {

    }

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        nextMoveDownActions = Random.Range(minActions, maxActions);
        currentTime = Random.Range(minActionDuration, maxActionDuration);
        currentActionIndex = 0;
        stage = 1;
        Row = -1;

        eliteReduceTolerance = false;
        switch (DifficultManager.currentDifficult)
        {
            case 1:
                maximumPlantTolerance = 80;
                eliteReduceToleranceCount = 40;
                break;
            case 2:
                maximumPlantTolerance = 70;
                eliteReduceToleranceCount = 30;
                break;
            case 3:
                maximumPlantTolerance = 60;
                eliteReduceToleranceCount = 20;
                break;
            case 4:
                maximumPlantTolerance = 50;
                eliteReduceToleranceCount = 15;
                break;
            case 5:
                maximumPlantTolerance = 40;
                eliteReduceToleranceCount = 10;
                break;
        }
    }

    protected override void UpdateEvent()
    {
        if (WaitingStart || IsDead)
            return;

        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }

        if (buffManager.ExistBuff(BuffType.Frozen))
            return;

        // 如果俯下身了
        if (moveDown)
            FireBall();
        else
            Action();
    }

    /// <summary>
    /// 发射火球
    /// </summary>
    protected void FireBall()
    {
        // 如果已经发射了火球
        if (fireBall)
        {
            Controllable = false;
            fireBall = false;
            moveDown = false;
            animator.SetBool("MoveDown", moveDown);
            nextMoveDownActions = Random.Range(minActions, maxActions);
            currentActionIndex = 0;
            switch (moveDownCount)
            {
                case 1:
                    spawnZombieLeftIndex = 0;
                    spawnZombieRightIndex = 2;
                    break;
                case 2:
                    spawnZombieLeftIndex = 0;
                    spawnZombieRightIndex = 3;
                    break;
                case 3:
                    spawnZombieLeftIndex = 0;
                    spawnZombieRightIndex = 5;
                    break;
                case 4:
                    spawnZombieLeftIndex = 0;
                    spawnZombieRightIndex = 7;
                    break;
            }
            invincible = false;
        }
        else
        {
            driver.SetBool("Action", true);
            fireBall = true;
            effectRow = Random.Range(1, 6);
            animator.SetBool("FireBall", fireBall);
            animator.SetInteger("EffectRow", effectRow);
            currentTime = 10f;
        }
    }

    protected void SpawnBungi()
    {
        bungis.Clear();
        for (int i = 0; i < 3; i++)
        {
            spawner.SpawnZombie(bungiZombie.name, 0f, 0);

            // 获取刚生成的蹦极僵尸并添加到列表
            foreach (var kvp in spawner.zombieList)
            {
                BaseZombie zombie = kvp.Value.GetComponent<BaseZombie>();
                if (zombie is PickedBungiZombie && !bungis.Contains(zombie as PickedBungiZombie))
                {
                    bungis.Add(zombie as PickedBungiZombie);
                    break;
                }
            }
        }
    }

    protected void RVTrample()
    {
        AudioManager.Instance.sfxPool.PlaySFX("RVthrow");
        rv.enabled = true;
    }

    protected void LeftFootTrample()
    {
        leftFoot.enabled = true;
    }

    protected void RightFootTrample()
    {
        rightFoot.enabled = true;
    }

    protected void BungiMoveUp()
    {
        foreach (var bungi in bungis)
        {
            bungi.Grab();
        }
    }

    protected void ChangeColor()
    {
        spawnBallIndex = Random.Range(1, 3);
        animator.SetInteger("Ball", spawnBallIndex);
    }

    protected void SpawnBall()
    {
        GameObject ball = ObjectPool.Instance.GetFromPool(this.ball[spawnBallIndex - 1].name);
        ball.transform.position = mousePosition.position;
        ball.GetComponent<BossBall>().Initialized(effectRow - 1);
    }

    protected void Action()
    {
        if (!actionCompleted)
            return;

        Vector3Int cell;
        for (int i = 5; i <= 8; i++)
        {
            for (int j = 0; j <= 4; j++)
            {
                cell = new Vector3Int(i, j);
                if (GridManager.Instance.ExistAnyPlant(cell))
                {
                    animator.SetBool("Trample", false);
                    animator.SetBool("Trample", true);

                    int row = j == 0 ? 2 : j + 1;
                    animator.SetInteger("EffectRow", row);

                    actionCompleted = false;
                    currentTime = Random.Range(minActionDuration, maxActionDuration);
                    AudioManager.Instance.sfxPool.PlaySFX("hydraulic_short");
                    return;
                }
            }
        }

        // 第一个事件优先蹦极或砸车
        if (currentActionIndex == 0 && unlockActions != 0)
        {
            animator.SetBool("SpawnZombie", false);
            animator.SetBool("Trample", false);
            animator.SetBool("Bungi", false);
            animator.SetBool("ThrowCar", false);
            ExtraEvent();
        }
        else if (currentActionIndex == nextMoveDownActions)
        {
            moveDown = true;
            moveDownCount++;
            Controllable = true;
            animator.SetBool("MoveDown", moveDown);
            AudioManager.Instance.sfxPool.PlaySFX("hydraulic_short");
        }
        else
        {
            float random = Random.Range(0.0f, 100.0f);
            if (LevelRecorder.Instance.PlantCount > maximumPlantTolerance && random <= 30f)
            {
                ExtraEvent();
            }
            else if (ZombieSpawner.Instance.zombieList.Count >= 5 && random <= 30f)
            {
                animator.SetBool("Trample", false);
                animator.SetBool("Trample", true);

                animator.SetInteger("EffectRow", 2);

                BaseZombie[] zombies = FindObjectsOfType<BaseZombie>();
                foreach (var zombie in zombies)
                {
                    zombie.buffManager.RemoveAllBuff();
                    zombie.buffManager.AddBuff(BuffType.DrZombossCheer, this);
                }
            }
            else
            {
                // 随机行生成僵尸
                effectRow = Random.Range(1, 6);
                animator.SetBool("SpawnZombie", true);
                animator.SetInteger("EffectRow", effectRow);
                if (effectRow == 1 || effectRow == 2 || effectRow == 3)
                {
                    AudioManager.Instance.sfxPool.PlaySFX("hydraulic_short");
                }
                else
                {
                    AudioManager.Instance.sfxPool.PlaySFX("hydraulic");
                }
            }
        }
        actionCompleted = false;
        currentActionIndex++;
        if (moveDown)
        {
            if (elite)
                currentTime = Random.Range(2f, 4f);
            else
                currentTime = Random.Range(6f, 9f);
        }
        else
            currentTime = Random.Range(minActionDuration, maxActionDuration);
    }

    protected void ExtraEvent()
    {
        int action;
        if (unlockActions == 1)
            action = 0;
        else
        {
            float random = Random.Range(0.0f, 100.0f);
            if (random <= 30.0f)
                action = 0;
            else
                action = 1;
        }
        switch (action)
        {
            // 蹦极
            case 0:
                animator.SetBool("Bungi", true);
                AudioManager.Instance.sfxPool.PlaySFX("hydraulic_short");
                break;
            // 砸车
            case 1:
                int randomPositionIndex = Random.Range(0, throwCarPosition.Count);
                transform.DOMove(throwCarPosition[randomPositionIndex], 2f);
                animator.SetBool("ThrowCar", true);
                AudioManager.Instance.sfxPool.PlaySFX("hydraulic");
                break;
        }
    }

    protected void ResetState()
    {
        animator.SetBool("SpawnZombie", false);
        animator.SetBool("Trample", false);
        animator.SetBool("Bungi", false);
        animator.SetBool("FireBall", false);
        animator.SetBool("ThrowCar", false);
        animator.SetInteger("Ball", 0);
        driver.SetBool("Action", false);
        actionCompleted = true;
    }

    protected void ResetPosition()
    {
        transform.DOMove(new Vector3(7f, 3.61f), 2f);
    }

    protected Coroutine brokenCoroutine;

    protected override void OnHealthChanged()
    {
        switch (stage)
        {
            case 1:
                if (health <= maxHealth.GetValue() * 0.8f)
                {
                    stage = 2;
                    unlockActions = 1;
                    animator.SetTrigger("FirstBroken");
                    spawnZombieLeftIndex = 1;
                    spawnZombieRightIndex = 9;
                    minActionDuration = 5f;
                    maxActionDuration = 7.5f;
                    minActions = 8;
                    maxActions = 14;
                    ChangeStateEvent();
                }
                break;
            case 2:
                if (health <= maxHealth.GetValue() * 0.5f)
                {
                    stage = 3;
                    unlockActions = 2;
                    animator.SetTrigger("SecondBroken");
                    spawnZombieLeftIndex = 4;
                    spawnZombieRightIndex = 11;
                    minActionDuration = 4f;
                    maxActionDuration = 6.5f;
                    minActions = 10;
                    maxActions = 16;
                    ChangeStateEvent();
                }
                break;
            case 3:
                if (health <= maxHealth.GetValue() * 0.1f)
                {
                    stage = 4;
                    unlockActions = 2;
                    shiningCoroutine = StartCoroutine(DeadLighting());
                    spawnZombieLeftIndex = 7;
                    spawnZombieRightIndex = spawnableZombie.Length;
                    if (elite)
                    {
                        minActionDuration = 1.5f;
                        maxActionDuration = 3.5f;
                        minActions = 24;
                        maxActions = 35;
                    }
                    else
                    {
                        minActionDuration = 3.5f;
                        maxActionDuration = 5.5f;
                        minActions = 12;
                        maxActions = 20;
                    }
                    ChangeStateEvent();
                }
                break;
        }
    }

    protected void ChangeStateEvent()
    {
        moveDownCount = 99;
        invincible = true;
        if (brokenCoroutine != null)
            StopCoroutine(brokenCoroutine);
        brokenCoroutine = StartCoroutine(BrokenExplosion());
    }

    protected override int DamageCalculate(int damage)
    {
        if (invincible)
            return 0;
        else
            return base.DamageCalculate(damage);
    }

    protected IEnumerator DeadLighting()
    {
        float light;
        while (true)
        {
            light = Mathf.Cos(Time.time * 4) * 0.4f + 0.6f;
            UpdateColor(new Color(light, light, light, 1));
            yield return null;
        }
    }

    protected void SpawnZombie()
    {
        int zombie = Random.Range(spawnZombieLeftIndex, spawnZombieRightIndex);
        if (elite)
        {
            spawner.SpawnZombie(eliteSpawnableZombie[zombie].name, effectRow - 1, spawnPosition.position, 3);
        }
        else
        {
            spawner.SpawnZombie(spawnableZombie[zombie].name, effectRow - 1, spawnPosition.position);
        }
    }

    protected override void Dead(GameObject attacker)
    {
        if (isDead)
            return;

        IsDead = true;
        DeadEvent();

        if (attacker == null)
            return;
        if (!attacker.TryGetComponent<VeterancySystem>(out var veterancySystem))
            return;
        veterancySystem.Experiment += (int)(cost * this.veterancySystem.Rank);
        if (!attacker.TryGetComponent<BasePlant>(out var plant))
            return;
        if (plant.baseGroundPlant == null)
            return;
        if (plant.baseGroundPlant is Pot && plant.baseGroundPlant.Elite)
        {
            veterancySystem.Experiment += (int)(cost * this.veterancySystem.Rank * 2f);
            return;
        }
    }

    protected override void DeadEvent()
    {
        StartCoroutine(DeadExplosion());
        animator.SetTrigger("Dead");
        if (shiningCoroutine != null)
            StopCoroutine(shiningCoroutine);
        UpdateColor(new Color(1, 1, 1, 1));
    }

    IEnumerator DeadExplosion()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject deadExplosion = ObjectPool.Instance.GetFromPool(this.deadExplosion.name);
            float xOffset = Random.Range(-1f, 1.25f);
            float yOffset = Random.Range(-1.5f, 3.5f);
            deadExplosion.transform.position = trophySpawnPoint.transform.position + new Vector3(xOffset, yOffset);
            AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator BrokenExplosion()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject deadExplosion = ObjectPool.Instance.GetFromPool(this.deadExplosion.name);
            float xOffset = Random.Range(-1f, 1.25f);
            float yOffset = Random.Range(-1.5f, 3.5f);
            deadExplosion.transform.position = trophySpawnPoint.transform.position + new Vector3(xOffset, yOffset);
            yield return new WaitForSeconds(0.2f);
        }
        AudioManager.Instance.sfxPool.PlaySFX(explosionSound);
    }

    protected void DriverAnimation()
    {
        if (driver != null)
            driver.SetTrigger("Dead");
    }

    protected void EndGame()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.CompletedGameDirect(trophySpawnPoint);
    }

    protected void FootStandSound()
    {
        AudioManager.Instance.sfxPool.PlaySFX("gargantuar_thump");
    }

    protected override void SpecialEffect()
    {
        if (elite && !eliteReduceTolerance)
        {
            eliteReduceTolerance = true;
            maximumPlantTolerance -= eliteReduceToleranceCount;
        }
    }
}
