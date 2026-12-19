using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class Tombstone : MonoBehaviour
{
    public SpriteRenderer stone;
    public SpriteRenderer mound;

    [SerializeField] private ParticleSystem dirtRise;
    [SerializeField] private GameObject hand;

    [SerializeField] private GameObject[] zombies;

    public ZombieSpawner spawner;
    public int row;

    [SerializeField] private Transform mask;

    private bool beChomping = false;

    /// <summary>
    /// 生成僵尸（是否为魅惑僵尸）
    /// </summary>
    public Action<bool> OnSpawnZombie;

    private void OnEnable()
    {
        OnSpawnZombie += SpawnZombie;
        ResetMask();
    }

    private void OnDisable()
    {
        OnSpawnZombie -= SpawnZombie;
    }

    public void StopParticle() => dirtRise.Stop();

    private void SpawnZombie(bool bewitched)
    {
        if (beChomping)
            return;
        StartCoroutine(SpawnAnimation(bewitched));
    }

    private IEnumerator SpawnAnimation(bool bewitched)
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
        // 随机从僵尸列表中挑选幸运儿
        int random = UnityEngine.Random.Range(0, zombies.Length);
        GameObject zombie = ObjectPool.Instance.GetFromPool(zombies[random].name);
        zombie.transform.SetParent(gameObject.transform);
        Vector3 spawnPoint = transform.position;
        spawnPoint += new Vector3(0.2f, -0.3f);
        spawner.OnSpawnNewZombie(zombie);
        // 随机等级
        int randomRank = UnityEngine.Random.Range(1, 4);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.Row = row;
        zombieConfig.UpdateSortingLayer();
        zombieConfig.OriginRank = randomRank;
        zombieConfig.WaitingStart = true;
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
            if (bewitched)
                zombieConfig.buffManager.AddBuff(BuffType.Bewitched, null);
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
    }

    public void Chomp(float duration)
    {
        beChomping = true;
        mask.DOLocalMoveY(-0.325f, duration);
        mask.DOScaleY(0f, duration);
    }

    public void ResetMask()
    {
        beChomping = false;
        mask.DOKill();
        mask.localPosition = new Vector3(0f, 0.18f, 0f);
        mask.localScale = Vector3.one;
    }
}
