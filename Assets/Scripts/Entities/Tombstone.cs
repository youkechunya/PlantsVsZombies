using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Tombstone : MonoBehaviour
{
    public SpriteRenderer stone;
    public SpriteRenderer mound;

    [SerializeField] private ParticleSystem dirtRise;
    [SerializeField] private GameObject hand;

    [SerializeField] private GameObject[] zombies;

    public ZombieSpawner spawner;
    public int row;

    public Action OnSpawnZombie;

    private void OnEnable()
    {
        dirtRise.Stop();
        OnSpawnZombie += SpawnZombie;
    }

    private void OnDisable()
    {
        OnSpawnZombie -= SpawnZombie;
    }

    private void SpawnZombie()
    {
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
        // 随机从僵尸列表中挑选幸运儿
        int random = UnityEngine.Random.Range(0, zombies.Length);
        GameObject zombie = ObjectPool.Instance.GetFromPool(zombies[random].name);
        Vector3 spawnPoint = transform.position;
        spawnPoint += new Vector3(0.2f, -0.3f);
        spawner.OnSpawnNewZombie(zombie);
        // 随机等级
        int randomRank = UnityEngine.Random.Range(1, 4);
        BaseZombie zombieConfig = zombie.GetComponent<BaseZombie>();
        zombieConfig.UpdateSortingLayer();
        zombieConfig.row = row;
        zombieConfig.OriginRank = randomRank;
        zombieConfig.Bewitched = false;
        zombieConfig.WaitingStart = false;
        zombie.transform.SetPositionAndRotation(spawnPoint, rotation);
    }
}
