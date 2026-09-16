using System.Collections.Generic;
using UnityEngine;

public class FogMeshSystem : MonoBehaviour
{
    [Header("地图设置")]
    public Vector2Int gridSize = new(50, 50);             // 50x50个格子
    public float tileSize = 1f;                           // 每个格子1米
    public Vector3 origin = Vector3.zero;                 // 地图起始坐标

    [Header("颜色设置")]
    public Color unexploredColor = Color.black;
    public Color exploredColor = new(0.2f, 0.2f, 0.2f);
    public Color visibleColor = Color.white; 

    private FogState[,] fogGrid;          // 逻辑数据
    private Mesh fogMesh;                 // 渲染网格
    private Color[] vertexColors;         // 顶点颜色数组

    void Start()
    {
        InitializeGrid();
        CreateFogMesh();
    }

    void InitializeGrid()
    {
        fogGrid = new FogState[gridSize.x, gridSize.y];

        // 全部设为未探索
        for (int x = 0; x < gridSize.x; x++)
            for (int y = 0; y < gridSize.y; y++)
                fogGrid[x, y] = FogState.Unexplored;
    }

    void CreateFogMesh()
    {
        // 创建Mesh对象
        fogMesh = new Mesh
        {
            name = "FogOfWarMesh"
        };

        // 准备数据容器
        int vertexCount = gridSize.x * gridSize.y * 4;  // 每个格子4个顶点
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[gridSize.x * gridSize.y * 6];  // 每个格子2个三角形 = 6个索引
        Vector2[] uv = new Vector2[vertexCount];
        vertexColors = new Color[vertexCount];

        // 生成所有顶点和三角形
        int vertIndex = 0;
        int triIndex = 0;

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                // 计算当前格子的中心位置
                Vector3 center = GetTileCenter(x, y);
                float half = tileSize / 2f;

                // 顶点0: 左上
                vertices[vertIndex + 0] = center + new Vector3(-half, 0, -half);
                // 顶点1: 右上
                vertices[vertIndex + 1] = center + new Vector3(half, 0, -half);
                // 顶点2: 右下
                vertices[vertIndex + 2] = center + new Vector3(half, 0, half);
                // 顶点3: 左下
                vertices[vertIndex + 3] = center + new Vector3(-half, 0, half);

                // ---- UV（如果不使用纹理，这里不重要，但必须赋值） ----
                uv[vertIndex + 0] = new Vector2(0, 0);
                uv[vertIndex + 1] = new Vector2(1, 0);
                uv[vertIndex + 2] = new Vector2(1, 1);
                uv[vertIndex + 3] = new Vector2(0, 1);

                // ---- 顶点颜色（初始全黑） ----
                vertexColors[vertIndex + 0] = unexploredColor;
                vertexColors[vertIndex + 1] = unexploredColor;
                vertexColors[vertIndex + 2] = unexploredColor;
                vertexColors[vertIndex + 3] = unexploredColor;

                // 三角形1: 顶点0, 1, 2
                triangles[triIndex + 0] = vertIndex + 0;
                triangles[triIndex + 1] = vertIndex + 1;
                triangles[triIndex + 2] = vertIndex + 2;
                // 三角形2: 顶点0, 2, 3
                triangles[triIndex + 3] = vertIndex + 0;
                triangles[triIndex + 4] = vertIndex + 2;
                triangles[triIndex + 5] = vertIndex + 3;

                // 索引后移
                vertIndex += 4;
                triIndex += 6;
            }
        }

        // 把数据赋值给Mesh
        fogMesh.vertices = vertices;
        fogMesh.triangles = triangles;
        fogMesh.uv = uv;
        fogMesh.colors = vertexColors;

        // 计算法线（让光照正确）
        fogMesh.RecalculateNormals();

        // 创建 GameObject 显示 Mesh
        GameObject meshObject = new("FogMesh");
        meshObject.transform.parent = this.transform;

        MeshFilter mf = meshObject.AddComponent<MeshFilter>();
        mf.mesh = fogMesh;

        MeshRenderer mr = meshObject.AddComponent<MeshRenderer>();
        // 使用Unlit/Color材质，不受光照影响
        Material mat = new(Shader.Find("Unlit/Color"))
        {
            color = Color.white  // 颜色完全由顶点颜色控制
        };
        mr.material = mat;
    }

    Vector3 GetTileCenter(int x, int y)
    {
        float worldX = origin.x + x * tileSize + tileSize / 2f;
        float worldZ = origin.z + y * tileSize + tileSize / 2f;
        return new Vector3(worldX, origin.y, worldZ);
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt((worldPos.x - origin.x) / tileSize);
        int y = Mathf.FloorToInt((worldPos.z - origin.z) / tileSize);
        return new Vector2Int(x, y);
    }

    // 重置所有可见格子为已探索
    public void ResetVisibleToExplored()
    {
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int y = 0; y < gridSize.y; y++)
            {
                if (fogGrid[x, y] == FogState.Visible)
                {
                    fogGrid[x, y] = FogState.Explored;
                    MarkTileDirty(new Vector2Int(x, y));
                }
            }
        }
    }

    // 设置某个格子的状态
    public void SetTileState(Vector2Int pos, FogState state)
    {
        if (!IsValidTile(pos)) return;

        // 只有新状态"优先级"更高时才更新（Visible > Explored > Unexplored）
        if ((int)state > (int)fogGrid[pos.x, pos.y])
        {
            fogGrid[pos.x, pos.y] = state;
            MarkTileDirty(pos);  // 标记需要更新
        }
    }

    // 检查格子是否在地图内
    public bool IsValidTile(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < gridSize.x &&
               pos.y >= 0 && pos.y < gridSize.y;
    }

    private readonly List<Vector2Int> dirtyTiles = new();

    void MarkTileDirty(Vector2Int pos)
    {
        dirtyTiles.Add(pos);
    }

    // 更新 Mesh 颜色（每帧调用）
    public void UpdateFogVisuals()
    {
        if (dirtyTiles.Count == 0) return;

        // 只更新变化的格子
        foreach (Vector2Int pos in dirtyTiles)
        {
            int vertIndex = (pos.x * gridSize.y + pos.y) * 4;
            Color color = GetColorForState(fogGrid[pos.x, pos.y]);

            // 4个顶点设成相同颜色
            vertexColors[vertIndex + 0] = color;
            vertexColors[vertIndex + 1] = color;
            vertexColors[vertIndex + 2] = color;
            vertexColors[vertIndex + 3] = color;
        }

        // 把颜色数组赋给 Mesh
        fogMesh.colors = vertexColors;

        // 清空脏列表
        dirtyTiles.Clear();
    }

    // 状态转颜色
    Color GetColorForState(FogState state)
    {
        return state switch
        {
            FogState.Unexplored => unexploredColor,
            FogState.Explored => exploredColor,
            FogState.Visible => visibleColor,
            _ => Color.magenta,
        };
    }
}