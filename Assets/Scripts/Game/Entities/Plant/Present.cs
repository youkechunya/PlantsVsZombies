using System.Collections.Generic;
using UnityEngine;

public class Present : BasePlant
{
    [SerializeField] private List<GameObject> plants;
    [SerializeField] private List<GameObject> zombies;
    [SerializeField] private List<ZombieData> boss;

    protected override void UpdateAction()
    {

    }

    protected override void UpdateIdle()
    {

    }

    protected void GetPresent()
    {
        GridManager.Instance.UpdateGridAfterRemovePlant(this, CellPosition);
        float random = Random.Range(0.0f, 100.0f);
        if (random <= 70.0f)
        {
            int randomPlant = Random.Range(0, plants.Count);
            int randomRank = Random.Range(1, 4);
            GameObject plant = ObjectPool.Instance.GetFromPool(plants[randomPlant].name);
            Util.DirectPlacement(plant, LevelManager.Instance.levelConfig, CellPosition, randomRank);
        }
        else if (random <= 99.5f)
        {
            int randomZombie = Random.Range(0, zombies.Count);
            int randomRank = Random.Range(1, 4);
            ZombieSpawner.Instance.SpawnZombie(zombies[randomZombie].name, row, transform.position, randomRank);
        }
        else
        {
            int randomBoss = Random.Range(0, boss.Count);
            ZombieSpawner.Instance.SpawnBoss(boss[randomBoss]);
        }
        GameEvents.OnReturnToPool(gameObject.name, gameObject);
    }
}
