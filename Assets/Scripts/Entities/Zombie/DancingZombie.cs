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
    [SerializeField] protected List<int> deadDancerList = new();
    [SerializeField] protected int spawnableDancerCount = 4;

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
            deadDancerList.Add(i);
        }
        animator.SetBool("Moving", true);
        if (OnBewitched == null)
            OnBewitched += BewitchedEvent;
        poolMap = LevelManager.Instance.levelConfig.mapType == MapType.BackyardDay || LevelManager.Instance.levelConfig.mapType == MapType.BackyardNight;
        transform.rotation = Quaternion.Euler(0, 0, 0);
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
        if (OnBewitched != null)
            OnBewitched -= BewitchedEvent;
        if (splotlightObj != null)
        {
            splotlightObj.GetComponent<Splotlight>().follower = null;
            GameEvents.OnReturnToPool(splotlightObj.name, splotlightObj);
        }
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

    protected override void UpdateAttacking()
    {
        if (transform.eulerAngles.y % 360 == 180)
            RotationMyself();
        base.UpdateAttacking();
    }

    protected override void Dead(GameObject attacker)
    {
        foreach (var dancer in existDancerList)
        {
            dancer.Pause = false;
        }
        foreach (var dancer in existDancerList)
        {
            dancer.DancingZombie = null;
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
            switch (dancer)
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
                    backup.transform.position = transform.position + new Vector3(0, 1.25f, 0);
                    backupRow = row - 1;
                    break;
                case 3:
                    if (row == LevelManager.Instance.totalRow - 1)
                        continue;
                    if (poolMap)
                        if (row == 1)
                            continue;
                    backup = ObjectPool.Instance.GetFromPool(backupDancer.name);
                    backup.transform.position = transform.position + new Vector3(0, -1.25f, 0);
                    backupRow = row + 1;
                    break;
            }
            GameObject boomParticle = ParticlePool.Instance.GetFromPool(cloud.name);
            boomParticle.transform.position = backup.transform.position;
            BackupDancer backupConfig = backup.GetComponent<BackupDancer>();
            backupConfig.DancerIndex = dancer;
            backupConfig.OriginRank = veterancySystem.Rank;
            backupConfig.Bewitched = Bewitched;
            backupConfig.DancingZombie = this;
            backupConfig.row = backupRow;
            backupConfig.masterSpeed = masterSpeed;
            backupConfig.Pause = true;
            backupConfig.UpdateSortingLayer();
            existDancerList.Add(backupConfig);
            if (!Bewitched)
                spawner.OnSpawnNewZombie(backup);
        }
        deadDancerList.Clear();

        if (Elite)
        {
            tombstones = FindObjectsOfType<Tombstone>();
            foreach (var tombstone in tombstones)
            {
                tombstone.spawner = spawner;
                tombstone.OnSpawnZombie?.Invoke(Bewitched);
            }
        }

        spawning = true;
        animator.SetBool("SpawnDancer", false);
        animator.SetBool("Moving", true);
    }

    public void SpawnCompleted()
    {
        spawning = false;
        foreach (var dancer in existDancerList)
        {
            dancer.Pause = false;
        }
    }

    public void BackupDancerDead(int index)
    {
        BackupDancer targetDancer = existDancerList.Find(d => d != null && d.DancerIndex == index);
        if (targetDancer != null)
        {
            existDancerList.Remove(targetDancer);
        }

        bool alreadyExists = deadDancerList.Exists(d => d == index);
        if (!alreadyExists)
        {
            deadDancerList.Add(index);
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
        existDancerList = new();
        for (int i = 0; i < spawnableDancerCount; i++)
        {
            deadDancerList.Add(i);
        }
        StartSpawn();
    }

    public override void InstantDead()
    {
        foreach (var dancer in existDancerList)
        {
            dancer.Pause = false;
        }
        if (splotlightObj != null)
            GameEvents.OnReturnToPool(splotlightObj.name, splotlightObj);
        base.InstantDead();
    }

    protected override void WaitingEvent() => animator.SetBool("Moving", false);
}
