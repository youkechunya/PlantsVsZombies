using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class AggressiveTombstone : RegularTombstone
{
    [SerializeField] private GameObject hand;

    private ZombieType nextZombie;

    /// <summary>
    /// 生成僵尸
    /// </summary>
    public Action OnSpawnZombie;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        OnSpawnZombie += SpawnZombie;
        nextZombie = ZombieType.None;
    }

    private void OnDisable()
    {
        OnSpawnZombie -= SpawnZombie;
    }

    public void NextZombie(ZombieType zombie)
    {
        nextZombie = zombie;
    }

    public bool HasNextZombie()
    {
        return nextZombie != ZombieType.None;
    }

    private void SpawnZombie()
    {
        if (nextZombie == ZombieType.None)
            return;
        StartCoroutine(SpawnAnimation());
    }

    private IEnumerator SpawnAnimation()
    {
        // 出土粒子
        dirtRise.Play();
        // 手臂选择
        Quaternion rotation = Quaternion.Euler(0, 0, -170f);
        hand.transform.rotation = rotation;
        yield return new WaitForSeconds(0.5f);
        rotation.z = -170f;
        dirtRise.Stop();
        hand.transform.rotation = Quaternion.Euler(90, 0, 0);
        rotation.z = 0f;
        GameObject zombie = ObjectPool.Instance.GetFromPool(nextZombie.ToString());
        zombie.transform.SetParent(gameObject.transform);
        Vector3 spawnPoint = transform.position;
        spawnPoint += new Vector3(0.2f, -0.3f);
        ZombieSpawner.Instance.OnSpawnNewZombie(zombie);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.Row = row;
        zombieConfig.OriginRank = 1;
        zombieConfig.WaitingStart = true;
        zombieConfig.UpdateSortingLayer();
        if (zombieConfig is RegularZombie regularZombie)
        {
            regularZombie.poolMask.SetActive(false);
        }
        else
        {
            zombieConfig.SetInsideMask();
        }
        zombie.transform.position = spawnPoint + new Vector3(0.1f, -1f);
        zombie.transform.DOMoveY(spawnPoint.y, 1f).OnComplete(() =>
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
        }).SetLink(zombie);
        if (LevelRecorder.Instance != null)
            LevelRecorder.Instance.AddZombie(row, zombieConfig);
        nextZombie = ZombieType.None;
    }

    protected override void DeadEvent(GameObject attacker)
    {
        base.DeadEvent(attacker);
        if (nextZombie != ZombieType.None)
        {
            ZombieSpawner.Instance.PlayerAddZombie(nextZombie, row);
        }
    }
}
