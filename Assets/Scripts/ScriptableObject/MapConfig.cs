using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMapConfig", menuName = "PVZ/MapConfig")]
public class MapConfig : ScriptableObject
{
    [Serializable]
    public class LineCell
    {
        public MapCellType[] cells;
    }

    [Header("地图尺寸")]
    [SerializeField] private int rows = 5;
    [SerializeField] private int cols = 9;

    public LineCell[] cells;

    public int Rows => rows;
    public int Cols => cols;

    public Vector2 XRange => new(-6, -6 + cols - 1);
    public Vector2 YRange => new(-3, -3 + rows - 1);

    [Header("地图行信息")]
    [SerializeField] private float topRowY = 1.4f;
    [SerializeField] private float eachRowOffset = 1f;

    public float TopRowY => topRowY;
    public float EachRowOffset => eachRowOffset;

    [Header("Grid 信息")]
    public Vector2 gridPosition = new(0.35f, 0.24f);
    public Vector2 gridCellSize = new(0.8f, 1f);
    public Vector2 gridCellGap = new(0, 0);

    private void OnValidate()
    {
        // 只在第一次创建或数组为空时初始化
        if (cells == null || cells.Length == 0)
        {
            InitializeMap();
            return;
        }

        // 如果行列数改变，只调整新增的部分，保留旧数据
        if (cells.Length != cols)
        {
            ResizeMap();
        }
    }

    private void InitializeMap()
    {
        cells = new LineCell[cols];
        for (int i = 0; i < cols; i++)
        {
            cells[i] = new LineCell
            {
                cells = new MapCellType[rows]
            };
            for (int j = 0; j < rows; j++)
            {
                cells[i].cells[j] = MapCellType.Ground;
            }
        }
    }

    private void ResizeMap()
    {
        var newCells = new LineCell[cols];
        int copyLen = Mathf.Min(cells.Length, newCells.Length);

        // 复制已有的列数据
        for (int i = 0; i < copyLen; i++)
        {
            newCells[i] = cells[i];
        }

        // 新增的列初始化
        for (int i = copyLen; i < newCells.Length; i++)
        {
            newCells[i] = new LineCell
            {
                cells = new MapCellType[rows]
            };
            for (int j = 0; j < rows; j++)
            {
                newCells[i].cells[j] = MapCellType.Ground;
            }
        }

        cells = newCells;
    }
}