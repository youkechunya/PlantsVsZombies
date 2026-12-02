using System.Collections;
using UnityEngine;

public class TombstoneAppear : LevelMechanism
{
    public int mapIndex;
    public int leftCol;
    public int rightCol;

    public float spawnZombieAfterAppear = 0f;

    protected Coroutine spawnZombieCoroutine;

    protected override void MechanismEvent()
    {
        var grid = LevelManager.Instance.levelConfig.gridConfig.grids[mapIndex];
        for (int i = leftCol; i <= rightCol; i++)
        {
            for (int j = grid.topLeftCorner.x; j <= grid.bottomRightCorner.x; j++)
            {
                TombstoneManager.Instance.CreateTombstone(new Vector3Int(i, j));
            }
        }
        if (spawnZombieAfterAppear > 0f)
        {
            if (spawnZombieCoroutine != null)
                StopCoroutine(spawnZombieCoroutine);
            spawnZombieCoroutine = StartCoroutine(SpawnZombie());
        }
    }

    protected IEnumerator SpawnZombie()
    {
        yield return new WaitForSeconds(spawnZombieAfterAppear);
        var tombstones = FindObjectsOfType<Tombstone>();
        foreach (var tombstone in tombstones)
        {
            tombstone.spawner = ZombieSpawner.Instance;
            tombstone.OnSpawnZombie?.Invoke(false);
        }
    }
}
