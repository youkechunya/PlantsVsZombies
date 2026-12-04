using System.Collections.Generic;
using UnityEngine;

public class Ice : MonoBehaviour
{
    public LineRenderer line;

    [SerializeField] private float returnDuration;
    public float ReturnDuration
    {
        get => returnDuration;
        set
        {
            returnDuration = value;
        }
    }
    private int row;
    public int Row
    {
        get => row;
        set
        {
            row = value;

            belongMapIndex = Util.GetRowInMapIndex(row, LevelManager.Instance.levelConfig.gridConfig);
        }
    }

    private int belongMapIndex;

    public GameObject iceCap;

    private void Update()
    {
        if (returnDuration > 0)
        {
            returnDuration -= Time.deltaTime;
            return;
        }

        List<GridConfig.Grid> grids = LevelManager.Instance.levelConfig.gridConfig.grids;
        for (int i = grids[belongMapIndex].topLeftCorner.y; i <= grids[belongMapIndex].bottomRightCorner.y; i++)
        {
            GridManager.Instance.RemoveIce(new Vector3Int(i, Row));
        }
        Destroy(gameObject);
    }
}
