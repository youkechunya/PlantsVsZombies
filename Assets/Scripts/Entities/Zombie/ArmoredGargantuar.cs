using Unity.VisualScripting;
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
            
            SpawnZombie(gargantuar.name, 0f, i);
        }
        spawn = true;
    }

    public void SpawnZombie(string zombieName, float speedModifier, int spawnRow)
    {
        GameObject newZombie = ObjectPool.Instance.GetFromPool(zombieName);
        BaseZombie zombie = newZombie.GetComponent<BaseZombie>();
        zombie.Row = spawnRow;
        zombie.UpdateSortingLayer();
        float speedModifierPercent = speedModifier;
        zombie.masterSpeed.AddModifier(new AttributeModifier(speedModifierPercent, ModifierType.Percent, null));
        newZombie.GetComponent<Animator>().speed = zombie.masterSpeed.GetValue();
        float randomOffset = Random.Range(-0.5f, 0.5f);
        Vector3 spawnPosition = new(0.7f * LevelManager.Instance.levelConfig.gridConfig.Cols
            + LevelManager.Instance.levelConfig.gridConfig.zombieSpawnOffset
            + randomOffset,
            LevelManager.Instance.levelConfig.gridConfig.TopRowY
            - spawnRow * LevelManager.Instance.rowOffset);
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        zombie.spawner = spawner;
        newZombie.GetComponent<VeterancySystem>().OriginRank(OriginRank);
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
