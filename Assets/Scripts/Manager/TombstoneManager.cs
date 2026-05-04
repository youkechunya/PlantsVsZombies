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

    public LevelManager levelManager;

    public void SpawnTombstone()
    {
        for (int i = 0; i < levelManager.levelConfig.tombstoneData.Length; i++)
        {
            if (levelManager.levelConfig.tombstoneData[i] != 0)
            {
                for (int j = 0; j < levelManager.levelConfig.tombstoneData[i]; j++)
                {
                    Vector3Int position = new(i - 6, 0);
                    do
                    {
                        int random = Random.Range(-3, 2);
                        position.y = random;
                    } while (GridManager.Instance.ExistTombstone(position));
                    int randomStone = Random.Range(0, tombstones.Length);
                    GameObject obj = ObjectPool.Instance.GetFromPool(tombstone.name);
                    Tombstone stone = obj.GetComponent<Tombstone>();
                    stone.stone.sprite = tombstones[randomStone];
                    stone.mound.sprite = mounds[randomStone];
                    stone.row = levelManager.totalRow - position.y - 4;
                    obj.transform.position = GridManager.grid.GetCellCenterWorld(position);
                    GridManager.Instance.UpdateTombstoneGrid(position, obj);
                }
            }
        }
    }
}
