using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/GridConfig")]
public class GridConfig : ScriptableObject
{
    [Serializable]
    public class LineCell
    {
        public MapCellType[] cells;
    }

    [Serializable]
    public class Grid
    {
        [Header("左上角坐标（行，列）")]
        public Vector2Int topLeftCorner;
        [Header("右下角坐标（行，列）")]
        public Vector2Int bottomRightCorner;

        [Header("泳池行")]
        public List<int> poolRows;

        public LineCell[] cells;

        [Header("Grid 坐标信息")]
        public Vector2 gridPosition = new(0.35f, 0.24f);
        public Vector2 gridCellSize = new(0.8f, 1f);
        public Vector2 gridCellGap = new(0, 0);

        [Header("地图行信息")]
        [SerializeField] private float topRowY = 1.4f;
        [SerializeField] private float eachRowOffset = 1f;

        public float TopRowY => topRowY;
        public float EachRowOffset => eachRowOffset;
        public int Rows => bottomRightCorner.x - topLeftCorner.x + 1;
        public int Cols => bottomRightCorner.y - topLeftCorner.y + 1;

        [Header("迷雾形状（为空 = 这张地图没有雾）")]
        public FogShape fogShape;
    }

    public List<Grid> grids;

    public float zombieSpawnOffset;
}
