using UnityEngine;

[CreateAssetMenu(menuName = "PVZ/Level/FogShape")]
public class FogShape : ScriptableObject
{
    [Tooltip("字符串左上角对应的格子坐标")]
    public Vector2Int origin;

    [Tooltip("每行一列格子，#=有雾，.=没有。第一行对应屏幕上最上面那一行")]
    public string[] rows;

    public int Rows => rows?.Length ?? 0;

    public int Cols
    {
        get
        {
            if (rows == null) return 0;
            int max = 0;
            foreach (var row in rows)
                if (row != null && row.Length > max)
                    max = row.Length;
            return max;
        }
    }

    public bool Has(int x, int y)
    {
        if (rows == null || y < 0 || y >= rows.Length) return false;
        string row = rows[y];
        if (row == null || x < 0 || x >= row.Length) return false;
        return row[x] == '#';
    }

    /// <summary>
    /// 字符串坐标转网格格子坐标。
    /// 网格 j 越大越靠下，字符串第一行是最上面，所以直接加就行。
    /// </summary>
    public Vector2Int ToCell(int x, int y) => new(origin.x + x, origin.y + y);
}
