using System.Collections.Generic;
using UnityEngine;

public class DancingZombie : BaseZombie
{
    protected bool firstRotate;
    protected bool firstSpawn;
    protected bool spawning;
    protected float firstSpawnTime = 4.1f;
    protected float currentTime = 0;

    protected float spawnDuration = 6f;

    [SerializeField] protected GameObject backupDancer;
    [SerializeField] protected List<BackupDancer> existDancerList = new();
    [SerializeField] protected List<BackupDancer> deadDancerList = new();
    protected int spawnableDancerCount = 4;

    protected Vector3 currentPosition;
    [SerializeField] protected bool needStop;
    private int moveIndex = 0;

    [SerializeField] private GameObject cloud;

    private Tombstone[] tombstones;

    [SerializeField] private GameObject splotlight;
    [SerializeField] private GameObject splotlightObj;

    private bool poolMap;

    protected override void Initialized()
    {
        base.Initialized();
        firstRotate = false;
        firstSpawn = false;
        spawning = false;
        currentTime = 0;
        existDancerList.Clear();
        deadDancerList.Clear();
        for (int i = 0; i < spawnableDancerCount; i++)
        {
            BackupDancer dancer = new()
            {
                DancingZombie = this,
                DancerIndex = i
            };
            deadDancerList.Add(dancer);
        }
        animator.SetBool("Moving", true);
        OnBewitched += BewitchedEvent;
        poolMap = LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight;
    }

    protected override void Update()
    {
        needStop = CheckBackupAttacking();
        if (!needStop)
            currentPosition = transform.position;
        else
            transform.position = currentPosition;

        if (!firstRotate)
        {
            firstRotate = true;
            RotationMyself();
        }
        if (!firstSpawn)
        {
            FirstMoving();
            return;
        }

        base.Update();
    }

    protected override void OnDisable()
    {
        OnBewitched -= BewitchedEvent;
        base.OnDisable();
    }

    protected override void UpdateWalking()
    {
        base.UpdateWalking();

        if (deadDancerList.Count == 0)
            return;

        if (currentTime < spawnDuration)
        {
            currentTime += Time.deltaTime;
            return;
        }

        StartSpawn();
    }

    protected override void Dead(GameObject attacker)
    {
        foreach (var dancer in existDancerList)
        {
            dancer.DancingZombie = null;
        }
        if (splotlightObj != null)
        {
            splotlightObj.GetComponent<Splotlight>().follower = null;
            GameEvents.OnReturnToPool(splotlightObj.name, splotlightObj);
        }
        existDancerList = new();
        base.Dead(attacker);
    }

    private bool CheckBackupAttacking()
    {
        foreach (var dancer in existDancerList)
        {
            if (dancer != null && dancer.attacking)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 首次召唤
    /// </summary>
    private void FirstMoving()
    {
        if (transform.position.x > 2f)
        {
            // 检查前方是否有敌人
            RaycastHit2D hit = DetectedEnemy(currentDetectRange, enemyLayer, true);
            if (hit.collider != null)
            {
                FirstSpawn();
            }
            return;
        }

        currentTime = 0;
        FirstSpawn();
    }

    private void FirstSpawn()
    {
        splotlightObj = ObjectPool.Instance.GetFromPool(splotlight.name);
        splotlightObj.GetComponent<Splotlight>().follower = gameObject;
        firstSpawn = true;
        RotationMyself();
        AudioManager.Instance.sfxPool.PlaySFX("dancer");
        StartSpawn();
    }

    /// <summary>
    /// 舞王自身旋转
    /// </summary>
    public void RotationMyself()
    {
        Vector3 transformRotate = transform.eulerAngles;
        transformRotate.y = (transformRotate.y + 180) % 360;
        transform.eulerAngles = transformRotate;
        foreach (var dancer in existDancerList)
        {
            if (dancer.attacking)
                continue;
            dancer.transform.eulerAngles = transformRotate;
        }
    }

    public void StartSpawn()
    {
        if (!firstSpawn)
            firstSpawn = true;

        currentTime = 0;
        animator.SetBool("SpawnDancer", true);
    }

    /// <summary>
    /// 生成伴舞
    /// </summary>
    public void Spawn()
    {
        foreach (var dancer in deadDancerList)
        {
            GameObject backup = null;
            int backupRow = 0;
            switch (dancer.DancerIndex)
            {
                case 0:
                    backup = ObjectPool.Instance.GetFromPool(backupDancer.name);
                    backup.transform.position = transform.position + new Vector3(-0.8f, 0, 0);
                    backupRow = row;
                    break;
                case 1:
                    backup = ObjectPool.Instance.GetFromPool(backupDancer.name);
                    backup.transform.position = transform.position + new Vector3(0.8f, 0, 0);
                    backupRow = row;
                    break;
                case 2:
                    if (row == 0)
                        continue;
                    if (poolMap)
                        if (row == 4)
                            continue;
                    backup = ObjectPool.Instance.GetFromPool(backupDancer.name);
                    backup.transform.position = transform.position + new Vector3(0, 1f, 0);
                    backupRow = row - 1;
                    break;
                case 3:
                    if (row == LevelManager.Instance.totalRow - 1)
                        continue;
                    if (poolMap)
                        if (row == 1)
                            continue;
                    backup = ObjectPool.Instance.GetFromPool(backupDancer.name);
                    backup.transform.position = transform.position + new Vector3(0, -1f, 0);
                    backupRow = row + 1;
                    break;
            }
            GameObject boomParticle = ParticlePool.Instance.GetFromPool(cloud.name);
            boomParticle.transform.position = backup.transform.position;
            BackupDancer backupConfig = backup.GetComponent<BackupDancer>();
            backupConfig.UpdateSortingLayer();
            backupConfig.DancingZombie = dancer.DancingZombie;
            backupConfig.DancerIndex = dancer.DancerIndex;
            backupConfig.OriginRank = veterancySystem.Rank;
            backupConfig.Bewitched = Bewitched;
            backupConfig.row = backupRow;
            existDancerList.Add(backupConfig);
            spawner.OnSpawnNewZombie(backup);
        }
        deadDancerList.Clear();

        if (Elite)
        {
            tombstones = FindObjectsOfType<Tombstone>();
            foreach (var tombstone in tombstones)
            {
                tombstone.spawner = spawner;
                tombstone.OnSpawnZombie?.Invoke();
            }
        }

        spawning = true;
        animator.SetBool("SpawnDancer", false);
        animator.SetBool("Moving", true);
    }

    public void SpawnCompleted() => spawning = false;

    public void BackupDancerDead(int index)
    {
        BackupDancer targetDancer = existDancerList.Find(d => d != null && d.DancerIndex == index);
        if (targetDancer != null)
        {
            existDancerList.Remove(targetDancer);
        }

        bool alreadyExists = deadDancerList.Exists(d => d.DancerIndex == index);
        if (!alreadyExists)
        {
            BackupDancer dancer = new()
            {
                DancingZombie = this,
                DancerIndex = index
            };
            deadDancerList.Add(dancer);
        }
    }

    public void Dancing()
    {
        moveIndex++;
        if (moveIndex % 2 != 0 || moveIndex == 0)
            return;
        foreach (var dancer in existDancerList)
        {
            dancer.Dancing();
        }
        animator.SetBool("Dancing", true);
    }

    public void DancingCompleted()
    {
        foreach (var dancer in existDancerList)
        {
            dancer.DancingCompleted();
        }
        animator.SetBool("Dancing", false);
    }

    private void BewitchedEvent()
    {
        foreach (var dancer in existDancerList)
        {
            dancer.DancingZombie = null;
        }
        for (int i = 0; i < spawnableDancerCount; i++)
        {
            BackupDancer dancer = new()
            {
                DancingZombie = this,
                DancerIndex = i
            };
            deadDancerList.Add(dancer);
        }
        StartSpawn();
    }

    public override void InstantDead()
    {
        if (splotlightObj != null)
            GameEvents.OnReturnToPool(splotlightObj.name, splotlightObj);
        base.InstantDead();
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
