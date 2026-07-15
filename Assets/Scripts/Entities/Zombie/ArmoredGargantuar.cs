using UnityEngine;

public class ArmoredGargantuar : GargantuarZombie
{
    [SerializeField] protected GameObject gargantuar;

    [SerializeField] protected float spawnTime = 3f;
    [SerializeField] protected float currentTime = 0;
    protected bool spawn;

    private int totalRow;

    protected override void Initialized()
    {
        base.Initialized();
        currentTime = spawnTime;
        totalRow = LevelManager.Instance.totalRow;
    }

    protected override void Update()
    {
        base.Update();
        if (WaitingStart || spawn)
            return;
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            return;
        }
        for (int i = 0; i < totalRow; i++)
        {
            if (totalRow == 6 && (i == 2 || i == 3))
                continue;
            spawner.SpawnZombie(gargantuar.name, 0f, i);
        }
        spawn = true;
    }

    public override void SpawnImp()
    {
        base.SpawnImp();
        for (int i = 0; i < LevelManager.Instance.totalRow; i++)
        {
            if (totalRow == 6 && (i == 2 || i == 3))
                continue;
            spawner.SpawnZombie(gargantuar.name, 0f, i);
        }
    }

    protected override void DeadEvent()
    {
        spawner.RemoveExistEpicZombie(zombieData);
        base.DeadEvent();
    }
}
