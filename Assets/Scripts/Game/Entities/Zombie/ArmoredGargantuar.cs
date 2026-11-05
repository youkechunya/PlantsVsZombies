using UnityEngine;

public class ArmoredGargantuar : GargantuarZombie
{
    [SerializeField] protected GameObject gargantuar;

    [SerializeField] protected float spawnTime = 3f;
    [SerializeField] protected float currentTime = 0;
    protected bool spawn;

    private LevelConfig levelConfig;

    protected override void ExtraInitialized()
    {
        base.ExtraInitialized();
        currentTime = spawnTime;
        levelConfig = LevelManager.Instance.levelConfig;
        explosionSound = "doomshroom";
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
        int topRow = levelConfig.gridConfig.grids[belongMap].topLeftCorner.x;
        int bottomRow = levelConfig.gridConfig.grids[belongMap].bottomRightCorner.x;
        for (int i = topRow; i <= bottomRow; i++)
        {
            if (levelConfig.gridConfig.grids[belongMap].poolRows != null && levelConfig.gridConfig.grids[belongMap].poolRows.Contains(i))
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
        int cols = levelConfig.gridConfig.grids[belongMap].Cols;
        Vector3 spawnPosition = new(0.7f * cols
            + levelConfig.gridConfig.zombieSpawnOffset
            + randomOffset,
            levelConfig.gridConfig.grids[belongMap].TopRowY
            - spawnRow * levelConfig.gridConfig.grids[belongMap].EachRowOffset);
        newZombie.transform.position = spawnPosition + zombie.spawnOffset;
        zombie.WaitingStart = false;
        zombie.spawner = spawner;
        newZombie.GetComponent<VeterancySystem>().OriginRank(OriginRank);
    }

    protected override void DeadEvent()
    {
        GameState.RemoveOnlyOneUnit(GetType());
        base.DeadEvent();
    }
}
