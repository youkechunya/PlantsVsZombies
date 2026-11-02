using UnityEngine;

/// <summary>
/// 种植时的聚焦线：横线标出所在行，竖线标出所在列。
/// </summary>
public class FocusLines
{
    // 线条粗细
    private const float LineThickness = 0.72f;
    // 线条颜色
    private static readonly Color LineColor = new(1f, 1f, 1f, 0.3f);

    // 根
    private readonly GameObject root;
    // 竖线
    private readonly SpriteRenderer horizontal;
    // 横线
    private readonly SpriteRenderer vertical;
    // 1 倍缩放时 sprite 的世界尺寸
    private readonly Vector2 spriteSize;

    public FocusLines()
    {
        Sprite sprite = Resources.Load<Sprite>("Sprites/Square");
        spriteSize = sprite.bounds.size;

        root = new GameObject("FocusLines");

        horizontal = CreateLine(sprite, "Horizontal");
        vertical = CreateLine(sprite, "Vertical");

        root.SetActive(false);
    }

    private SpriteRenderer CreateLine(Sprite sprite, string name)
    {
        GameObject obj = new(name);
        obj.transform.SetParent(root.transform, false);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = LineColor;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 1;
        return sr;
    }

    public void Show(Vector3Int cell)
    {
        if (!root.activeSelf)
            root.SetActive(true);

        int cols = GridManager.Instance.Cols;
        int rows = GridManager.Instance.Rows;
        if (cols == 0 || rows == 0)
            return;

        Vector3 cellSize = GridManager.grid.cellSize;

        // 横线：从本行第一格中心到最后一格中心
        Vector3 left = GridManager.grid.GetCellCenterWorld(new Vector3Int(0, cell.y, 0));
        Vector3 right = GridManager.grid.GetCellCenterWorld(new Vector3Int(cols - 1, cell.y, 0));
        Vector3 hDir = (right - left).normalized;
        Place(horizontal, left - hDir * (cellSize.x * 0.5f),
                         right + hDir * (cellSize.x * 0.5f));

        // 竖线：从本列第一格中心到最后一格中心
        Vector3 bottom = GridManager.grid.GetCellCenterWorld(new Vector3Int(cell.x, 0, 0));
        Vector3 top = GridManager.grid.GetCellCenterWorld(new Vector3Int(cell.x, rows - 1, 0));
        Vector3 vDir = (top - bottom).normalized;
        Place(vertical, bottom - vDir * (cellSize.y * 0.5f),
                         top + vDir * (cellSize.y * 0.5f));
    }

    private void Place(SpriteRenderer line, Vector3 from, Vector3 to)
    {
        Vector3 delta = to - from;
        float length = delta.magnitude;
        if (length <= 0.0001f)
            return;

        line.transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.right, delta.normalized));

        // 用 sprite 自身尺寸反算缩放，跟导入的 PPU 无关
        line.transform.localScale = new Vector3(
            length / spriteSize.x,
            LineThickness / spriteSize.y,
            1f);
    }

    public void Hide()
    {
        if (root != null && root.activeSelf)
            root.SetActive(false);
    }

    public void Dispose()
    {
        if (root != null)
            Object.Destroy(root);
    }
}
