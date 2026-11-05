using System.Collections.Generic;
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
        if (levelConfig.tombstoneSituation == null || levelConfig.tombstoneSituation.Count == 0)
            return;

        for (int map = 0; map < levelConfig.tombstoneSituation.Count; map++)
        {
            if (map >= levelConfig.gridConfig.grids.Count)
                break;

            List<int> data = levelConfig.tombstoneSituation[map].tombstoneData;
            if (data == null || data.Count == 0)
                continue;

            GridConfig.Grid mapGrid = levelConfig.gridConfig.grids[map];

            // data[col] = 这张地图的第 col 列生成几座
            for (int col = 0; col < data.Count; col++)
            {
                for (int j = 0; j < data[col]; j++)
                {
                    Vector3Int position = FindFreeCell(mapGrid, col);
                    if (position.x == int.MinValue)
                        break;

                    CreateTombstone(position);
                }
            }
        }
    }

    /// <summary>
    /// 在地图的某一列里找一个没有墓碑的格子。
    /// 返回的已经是全局格子坐标（列 = 地图起始列 + 本地列，行 = 地图起始行 + 本地行）。
    /// 找不到返回 int.MinValue。
    /// </summary>
    private Vector3Int FindFreeCell(GridConfig.Grid mapGrid, int localCol)
    {
        int cellX = mapGrid.topLeftCorner.y + localCol;

        for (int i = 0; i < mapGrid.Rows; i++)
        {
            int localRow = Random.Range(0, mapGrid.Rows);
            Vector3Int cell = new(cellX, mapGrid.topLeftCorner.x + localRow);

            if (!GridManager.Instance.HasTombstone(cell))
                return cell;
        }

        return new Vector3Int(int.MinValue, int.MinValue);
    }

    public void CreateTombstone(Vector3Int position)
    {
        int randomStone = Random.Range(0, tombstones.Length);

        GameObject obj = ObjectPool.Instance.GetFromPool(tombstone.name);
        Tombstone stone = obj.GetComponent<Tombstone>();

        stone.stone.sprite = tombstones[randomStone];
        stone.mound.sprite = mounds[randomStone];
        stone.row = position.y;

        Vector3 target = GridManager.GetCellCenterWorld(position);
        GridManager.Instance.AddTombstone(stone, position);
        obj.transform.position = target + new Vector3(-0.05f, 0.1f);
    }

    /// <summary>
    /// 在指定范围内随机找空格生成墓碑。参数都是全局格子坐标，含边界。
    /// 返回 false 表示这个范围里没位置了。
    /// </summary>
    public bool SpawnInRange(int colMin, int colMax, int rowMin, int rowMax)
    {
        for (int tries = 0; tries < 30; tries++)
        {
            Vector3Int cell = new(
                Random.Range(colMin, colMax + 1),
                Random.Range(rowMin, rowMax + 1));

            if (GridManager.Instance.HasTombstone(cell) || GridManager.Instance.GetMapCellType(cell) == MapCellType.Pool)
                continue;

            BasePlant mainPlant = GridManager.Instance.GetMainPlant(cell);
            if (mainPlant != null)
                mainPlant.InstantDead(null);

            BasePlant groundPlant = GridManager.Instance.GetGroundPlant(cell);
            if (groundPlant != null)
                groundPlant.InstantDead(null);

            List<BasePlant> stackablePlants = GridManager.Instance.GetAllStackablePlant(cell);
            foreach (var plant in stackablePlants)
            {
                if (plant != null)
                    plant.InstantDead(null);
            }

            CreateTombstone(cell);
            return true;
        }

        return false;
    }
}
