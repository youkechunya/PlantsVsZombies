using UnityEngine;

public class ChangeMap : MonoBehaviour
{
    [SerializeField] private GameObject dangerous;

    [Tooltip("僵尸走到这个 X 以下就算逼近家门口")]
    [SerializeField] private float dangerLineX = 0.4f;

    [Tooltip("多久检测一次（秒），不用每帧扫")]
    [SerializeField] private float checkInterval = 0.25f;

    private float timer;

    private void Update()
    {
        if (dangerous == null)
            return;

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;

        timer = checkInterval;
        dangerous.SetActive(AnyOtherMapThreatened());
    }

    /// <summary>
    /// 除当前视角的地图外，还有没有别的地图的僵尸逼近家门口
    /// </summary>
    private bool AnyOtherMapThreatened()
    {
        if (LevelRecorder.Instance == null || LevelManager.Instance == null)
            return false;
        if (ZombieSpawner.Instance == null)
            return false;

        GridConfig gridConfig = LevelManager.Instance.levelConfig.gridConfig;
        int currentMap = LevelRecorder.Instance.CurrentMap;

        foreach (var pair in ZombieSpawner.Instance.zombieList)
        {
            GameObject obj = pair.Value;
            if (obj == null)
                continue;

            if (!obj.TryGetComponent(out BaseZombie zombie))
                continue;

            if (zombie.IsDead)
                continue;

            // 这只僵尸属于哪张地图
            int map = Util.GetRowInMapIndex(zombie.Row, gridConfig);
            if (map < 0 || map == currentMap)
                continue;

            // 还在右边，没走到家门口
            if (zombie.transform.position.x > dangerLineX)
                continue;

            return true;
        }

        return false;
    }

    public void Change()
    {
        if (!LevelManager.Instance.IsStart)
            return;

        if (LevelRecorder.Instance.CurrentMap < LevelManager.Instance.levelConfig.mapConfig.maps.Count - 1)
        {
            LevelRecorder.Instance.CurrentMap++;
        }
        else
        {
            LevelRecorder.Instance.CurrentMap = 0;
        }

        timer = 0f;
    }
}
