using UnityEngine;

public class TombstoneManager : MonoBehaviour
{
    public static TombstoneManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [SerializeField] private GameObject tombstone;

    [SerializeField] private Sprite[] tombstones;
    [SerializeField] private Sprite[] mounds;

    public void SpawnOriginTombstone(LevelConfig levelConfig)
    {
        // 遍历每张地图
        for (int map = 0; map < levelConfig.gridConfig.grids.Count; map++)
        {
            LevelRecorder.Instance.CurrentMap = map;
            // 遍历墓碑生成情况列表
            for (int i = 0; i < levelConfig.tombstoneSituation[map].tombstoneData.Count; i++)
            {
                // 跳过不生成墓碑的列
                if (levelConfig.tombstoneSituation[map].tombstoneData.Count != 0)
                {
                    for (int j = 0; j < levelConfig.tombstoneSituation[map].tombstoneData[i]; j++)
                    {
                        Vector3Int position = new(i, 0);
                        do
                        {
                            int random = Random.Range(levelConfig.gridConfig.grids[map].topLeftCorner.y,
                                levelConfig.gridConfig.grids[map].bottomRightCorner.y);
                            position.y = random;
                        } while (GridManager.Instance.HasTombstone(position));
                        CreateTombstone(position);
                    }
                }
            }
        }
    }

    private void CreateTombstone(Vector3Int position)
    {
        int randomStone = Random.Range(0, tombstones.Length);

        GameObject obj = ObjectPool.Instance.GetFromPool(tombstone.name);
        Tombstone stone = obj.GetComponent<Tombstone>();

        stone.stone.sprite = tombstones[randomStone];
        stone.mound.sprite = mounds[randomStone];
        stone.row = position.y;

        Vector3 target = GridManager.grid.GetCellCenterWorld(position);
        obj.transform.position = target;
        GridManager.Instance.AddTombstone(stone, position);
    }
}
